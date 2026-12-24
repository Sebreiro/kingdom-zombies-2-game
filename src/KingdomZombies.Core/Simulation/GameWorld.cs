using System;
using System.Collections.Generic;
using System.Linq;
using KingdomZombies.Core.Camp;
using KingdomZombies.Core.Changes;
using KingdomZombies.Core.Daylight;
using KingdomZombies.Core.Forest;
using KingdomZombies.Core.Geometry;
using KingdomZombies.Core.Horde;
using KingdomZombies.Core.Inventory;
using KingdomZombies.Core.Items;
using KingdomZombies.Core.Items.Catalog;
using KingdomZombies.Core.Loot;
using KingdomZombies.Core.Players;
using KingdomZombies.Core.Randomness;
using KingdomZombies.Core.Survivors;
using KingdomZombies.Core.Terrain;

namespace KingdomZombies.Core.Simulation;

/// <summary>
/// Everything that exists in one game: the map, the camp, the trees, the survivors, the zombies, the loot, the time
/// and the players. The rules that change it live in the classes that own each part.
/// </summary>
public sealed class GameWorld
{
    private readonly Dictionary<int, PlayerSeat> _players = [];
    private readonly HashSet<int> _kitted = [];
    private readonly List<RockSpot> _rocks = [];

    public GameWorld(ulong seed)
    {
        Random = new SeededRandom(seed);
        Items = new ItemFactory(GameItems.Catalog, Ids);
        Camp = new Settlement(Map, Ids, Changes, MainOrigin);
        Woods = new Woodland(Map, Ids, Changes);
        Survivors = new Roster(Ids, Random);
        Loot = new LootField(Ids, Changes);
    }

    /// <summary>The cell the main building starts on: it covers the middle of the map.</summary>
    public static GridCell MainOrigin => new((WorldMap.Size / 2) - 1, (WorldMap.Size / 2) - 1);

    public SeededRandom Random { get; }

    public IdSource Ids { get; } = new();

    public ChangeLog Changes { get; } = new();

    public WorldMap Map { get; } = new();

    public ItemFactory Items { get; }

    public DayClock Clock { get; } = new();

    public Settlement Camp { get; }

    public Woodland Woods { get; }

    public Roster Survivors { get; }

    public ZombieHorde Horde { get; } = new();

    public LootField Loot { get; }

    public IReadOnlyDictionary<int, PlayerSeat> Players => _players;

    public CampTally Tally { get; } = new();

    /// <summary>Whether the last survivor is dead. A lost camp stays lost: the game is over.</summary>
    public bool IsLost { get; private set; }

    public IReadOnlyList<RockSpot> Rocks => _rocks;

    /// <summary>Where a worker stands to put things into the stash: in front of the main building.</summary>
    public MapPoint StashPoint => Camp.Main.FrontCell().Center;

    /// <summary>Puts a number of one item into the stash, in as many stacks as it takes.</summary>
    public void Store(string itemId, int count)
    {
        int most = Items.Catalog[itemId].MaxStack;
        while (count > 0)
        {
            int part = Math.Min(most, count);
            Camp.Stash.Add(Items.Create(itemId, part));
            count -= part;
        }
    }

    public void AddRock(RockSpot rock)
    {
        _rocks.Add(rock);
    }

    /// <summary>Returns the survivor a player is, or null while they wait for one.</summary>
    public Survivor? BodyOf(int playerId)
    {
        return _players.TryGetValue(playerId, out PlayerSeat? seat) ? Survivors.Find(seat.SurvivorId) : null;
    }

    /// <summary>Lets a player into the game as one of the survivors no player is yet.</summary>
    public PlayerSeat Join(int playerId, string name)
    {
        PlayerSeat seat = new(playerId, name);
        _players[playerId] = seat;
        Seat(seat, pouch: null);
        Equip(seat);
        return seat;
    }

    /// <summary>Takes a player out of the game. Their survivor goes on by itself.</summary>
    public void Leave(int playerId)
    {
        if (_players.Remove(playerId, out PlayerSeat? seat) && Survivors.Find(seat.SurvivorId) is Survivor body)
        {
            body.PlayerId = 0;
            Duty.End(this, body);
        }
    }

    /// <summary>Gives every waiting player a survivor, when there is one.</summary>
    public void SeatWaiting()
    {
        foreach (PlayerSeat seat in _players.Values)
        {
            if (seat.SurvivorId == 0)
            {
                Seat(seat, pouch: null);
                Equip(seat);
            }
        }
    }

    /// <summary>
    /// Takes a dead survivor out of the camp. What they carried stays in a bag where they fell. A player who was
    /// that survivor becomes another one and keeps their pouch.
    /// </summary>
    public void Bury(Survivor survivor)
    {
        if (Survivors.Find(survivor.Id) is null)
        {
            return;
        }

        Changes.Happened(GameEventKind.SurvivorDied, survivor.Position, survivor.Id);
        Tally.SurvivorsLost++;
        Duty.PutDownLog(this, survivor);
        LeaveWork(survivor);
        Item? pouch = survivor.IsNpc ? null : survivor.Equipment.Unequip(EquipmentSlot.Pouch);
        LeaveBag(survivor);
        Survivors.Remove(survivor);
        if (_players.TryGetValue(survivor.PlayerId, out PlayerSeat? seat))
        {
            seat.SurvivorId = 0;
            if (!Seat(seat, pouch) && pouch is not null)
            {
                // Nobody is left to carry it on: it stays where its owner fell.
                PutOnTheGround(pouch, survivor.Position);
            }
        }

        if (Survivors.Count == 0)
        {
            IsLost = true;
            Changes.Happened(GameEventKind.CampLost, survivor.Position);
        }
    }

    // Gives a player the starter kit once, with their first survivor. A survivor who had one gets no second.
    private void Equip(PlayerSeat seat)
    {
        if (!seat.HasKit && Survivors.Find(seat.SurvivorId) is Survivor body)
        {
            seat.HasKit = true;
            if (_kitted.Add(body.Id))
            {
                CampStart.GiveStarterKit(this, body);
            }
        }
    }

    // Takes a survivor off the building they work in, and tells the players that its workers changed.
    private void LeaveWork(Survivor survivor)
    {
        if (Camp.Find(survivor.WorkplaceId) is Building workplace && workplace.RemoveWorker(survivor.Id))
        {
            Camp.Touch(workplace);
        }

        survivor.WorkplaceId = 0;
    }

    private void PutOnTheGround(Item item, MapPoint place)
    {
        LootBox pile = Loot.PileAt(place);
        pile.Grid.TryAdd(item);
        Loot.Touch(pile);
    }

    private void LeaveBag(Survivor survivor)
    {
        Item[] worn = [.. survivor.Equipment.Slots.Values];
        Item[] pocketed = [.. survivor.Equipment.Pockets.Placements.Select(placement => placement.Item)];
        if (worn.Length + pocketed.Length == 0)
        {
            return;
        }

        LootBox bag = Loot.Add(LootField.GroundBag, survivor.Position, survivor.Facing, 10, 12, isTemporary: true);
        foreach (Item item in worn.Concat(pocketed))
        {
            bag.Grid.TryAdd(item);
        }
    }

    // Gives a player a survivor nobody plays. False when there is none.
    private bool Seat(PlayerSeat seat, Item? pouch)
    {
        if (Survivors.FreeBody() is not Survivor body)
        {
            return false;
        }

        body.PlayerId = seat.Id;
        if (body.IsElevated && Camp.Find(body.WorkplaceId) is Building tower)
        {
            // A guard who stood on a tower starts on the ground beside it, not inside it.
            body.Position = Travel.Beside(this, tower, body.Position);
        }

        body.IsElevated = false;
        LeaveWork(body);
        Duty.End(this, body);

        seat.SurvivorId = body.Id;
        seat.OpenBoxId = 0;
        seat.OpenSurvivorId = 0;
        if (pouch is not null && !body.Equipment.TryEquip(pouch, EquipmentSlot.Pouch))
        {
            PutOnTheGround(pouch, body.Position);
        }

        body.TouchGear();
        Changes.Happened(GameEventKind.PlayerTookOver, body.Position, body.Id, seat.Id);
        return true;
    }
}
