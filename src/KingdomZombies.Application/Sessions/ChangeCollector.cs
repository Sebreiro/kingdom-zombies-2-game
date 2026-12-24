using System.Collections.Generic;
using System.Linq;
using System.Text;
using KingdomZombies.Application.Codec;
using KingdomZombies.Application.Messages;
using KingdomZombies.Core.Camp;
using KingdomZombies.Core.Changes;
using KingdomZombies.Core.Forest;
using KingdomZombies.Core.Inventory;
using KingdomZombies.Core.Items;
using KingdomZombies.Core.Loot;
using KingdomZombies.Core.Simulation;
using KingdomZombies.Core.Survivors;
using KingdomZombies.Core.Weapons;

namespace KingdomZombies.Application.Sessions;

/// <summary>
/// Works out what the players have to be told after a tick. The world says which buildings, trees, logs and boxes
/// changed; the stash, the looks of the survivors, the camp and the list of players are compared with what was sent
/// last.
/// </summary>
internal sealed class ChangeCollector
{
    private readonly Dictionary<int, string> _looks = [];
    private readonly List<string> _tabs = [];
    private int _stashVersion = -1;
    private CampData? _camp;
    private string _players = "";

    /// <summary>Returns everything that can change, as it is now, for a player who joins.</summary>
    public static ChangesMessage Everything(GameSimulation simulation)
    {
        GameWorld world = simulation.World;
        return new ChangesMessage
        {
            Buildings = [.. world.Camp.Buildings.Select(WorldCodec.ToData)],
            Trees = [.. world.Woods.Trees.Select(WorldCodec.ToData)],
            Logs = [.. world.Woods.Logs.Select(WorldCodec.ToData)],
            Boxes = [.. world.Loot.Boxes.Select(WorldCodec.ToData)],
            StashTabs = [.. world.Camp.Stash.Tabs.Select((tab, index) => new StashTabData(index, ItemCodec.ToData(tab)))],
            Survivors = [.. world.Survivors.All.Select(WorldCodec.ToLook)],
            Players = PlayersOf(world),
            Camp = WorldCodec.ToCamp(simulation),
        };
    }

    /// <summary>
    /// Has every stash tab sent again when the stash is next due. A player who joins gets the stash as it is at
    /// that moment, which can differ from what was sent last, and a change that is undone would then go unseen.
    /// </summary>
    public void SendStashAgain()
    {
        _stashVersion = -1;
        _tabs.Clear();
    }

    /// <summary>Returns what changed since the last call and forgets the world's own list of changes.</summary>
    public ChangesMessage Collect(GameSimulation simulation, bool isStashDue)
    {
        GameWorld world = simulation.World;
        ChangeLog changes = world.Changes;
        CampData camp = WorldCodec.ToCamp(simulation);
        List<PlayerData> players = PlayersOf(world);
        string playersText = MessageCodec.ToText(players);
        ChangesMessage message = new()
        {
            Buildings = [.. changes.Buildings.Select(world.Camp.Find).OfType<Building>().Select(WorldCodec.ToData)],
            RemovedBuildings = [.. changes.Buildings.Where(id => world.Camp.Find(id) is null)],
            Trees = [.. changes.Trees.Select(world.Woods.FindTree).OfType<WoodTree>().Select(WorldCodec.ToData)],
            RemovedTrees = [.. changes.Trees.Where(id => world.Woods.FindTree(id) is null)],
            Logs = [.. changes.Logs.Select(world.Woods.FindLog).OfType<Log>().Select(WorldCodec.ToData)],
            RemovedLogs = [.. changes.Logs.Where(id => world.Woods.FindLog(id) is null)],
            Boxes = [.. changes.LootBoxes.Select(world.Loot.Find).OfType<LootBox>().Select(WorldCodec.ToData)],
            RemovedBoxes = [.. changes.LootBoxes.Where(id => world.Loot.Find(id) is null)],
            Events = [.. changes.Events.Select(WorldCodec.ToData)],
            StashTabs = isStashDue ? ChangedTabs(world.Camp.Stash) : [],
            Survivors = ChangedLooks(world, out List<int> gone),
            RemovedSurvivors = gone,
            Camp = camp == _camp ? null : camp,
            Players = playersText == _players ? null : players,
        };
        _camp = camp;
        _players = playersText;
        changes.Clear();
        return message;
    }

    private static List<PlayerData> PlayersOf(GameWorld world)
    {
        return [.. world.Players.Values.Select(seat => new PlayerData(seat.Id, seat.Name, seat.SurvivorId, seat.Kills))];
    }

    private List<StashTabData> ChangedTabs(Stash stash)
    {
        List<StashTabData> changed = [];
        if (stash.Version == _stashVersion)
        {
            return changed;
        }

        _stashVersion = stash.Version;
        for (int index = 0; index < stash.Tabs.Count; index++)
        {
            GridData data = ItemCodec.ToData(stash.Tabs[index]);
            string text = MessageCodec.ToText(data);
            if (index >= _tabs.Count)
            {
                _tabs.Add("");
            }

            if (_tabs[index] != text)
            {
                _tabs[index] = text;
                changed.Add(new StashTabData(index, data));
            }
        }

        return changed;
    }

    private List<SurvivorData> ChangedLooks(GameWorld world, out List<int> gone)
    {
        List<SurvivorData> changed = [];
        foreach (Survivor survivor in world.Survivors.All)
        {
            string key = LookKey(survivor);
            if (!_looks.TryGetValue(survivor.Id, out string? sent) || sent != key)
            {
                _looks[survivor.Id] = key;
                changed.Add(WorldCodec.ToLook(survivor));
            }
        }

        gone = [.. _looks.Keys.Where(id => world.Survivors.Find(id) is null)];
        foreach (int id in gone)
        {
            _looks.Remove(id);
        }

        return changed;
    }

    // A short text that changes whenever what the others see of a survivor changes.
    private static string LookKey(Survivor survivor)
    {
        StringBuilder key = new();
        key.Append(survivor.PlayerId).Append('|').Append(survivor.WorkplaceId).Append('|').Append((int)survivor.Holding);
        foreach (KeyValuePair<EquipmentSlot, Item> worn in survivor.Equipment.Slots)
        {
            key.Append('|').Append((int)worn.Key).Append(':').Append(worn.Value.Id);
        }

        if (survivor.InHands is Item held)
        {
            foreach (Item part in WeaponAssembly.PartsOf(held))
            {
                key.Append('+').Append(part.Id).Append(part.IsSwitchedOn ? '!' : '.');
            }
        }

        return key.ToString();
    }
}
