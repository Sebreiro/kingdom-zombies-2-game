using System.Linq;
using KingdomZombies.Application.Codec;
using KingdomZombies.Application.Commands;
using KingdomZombies.Application.Mirror;
using KingdomZombies.Application.Sessions;
using KingdomZombies.Core.Geometry;
using KingdomZombies.Core.Inventory;
using KingdomZombies.Core.Items;
using KingdomZombies.Core.Survivors;
using KingdomZombies.Core.Weapons;
using Shouldly;
using Xunit;

namespace KingdomZombies.Application.Tests.Mirror;

public sealed class ReachMapTests
{
    private const int Player = 1;

    [Fact]
    public void Kind_FarFromTheCamp_IsNothing()
    {
        (GameSession session, ClientWorld client) = Start();
        Stand(session, client, session.World.StashPoint + new MapPoint(40f, 0f));

        ReachMap map = new(client);

        map.Kind.ShouldBe(ReachKind.Nothing);
        map.StoreGrids.ShouldBeEmpty();
        map.OwnGrids[0].Address.ShouldBe(new StoreAddress(StoreKind.Pockets, map.OwnId));
    }

    [Fact]
    public void Kind_AtTheStash_ShowsEveryTabInOrder()
    {
        (GameSession session, ClientWorld client) = Start();
        Stand(session, client, session.World.StashPoint);

        ReachMap map = new(client);

        map.Kind.ShouldBe(ReachKind.Stash);
        map.StoreGrids.Count.ShouldBe(client.Stash.Count);
        map.StoreGrids[0].Address.ShouldBe(new StoreAddress(StoreKind.StashTab, 0, 0));
        map.StoreGrids[0].IsOwn.ShouldBeFalse();
    }

    [Fact]
    public void Kind_WithAnotherSurvivorsGearOpen_ShowsThatSurvivor()
    {
        (GameSession session, ClientWorld client) = Start();
        Survivor other = session.World.Survivors.All.First(survivor => survivor.Id != session.World.BodyOf(Player)!.Id);
        Stand(session, client, other.Position);
        session.Apply(Player, new OpenCommand(0, other.Id));
        Pump(session, client, 2);

        ReachMap map = new(client);

        map.Kind.ShouldBe(ReachKind.Survivor);
        map.OtherId.ShouldBe(other.Id);
        map.StoreGrids[0].Address.ShouldBe(new StoreAddress(StoreKind.Pockets, other.Id));
    }

    [Fact]
    public void Find_TheMagazineInThePistol_GivesItsSlotOnThePistol()
    {
        (_, ClientWorld client) = Start();
        Item pistol = client.Gear.In(EquipmentSlot.Sidearm)!;
        Item magazine = WeaponAssembly.MagazineOf(pistol)!;

        ItemPlace place = new ReachMap(client).Find(magazine.Id)!;

        place.Address.Kind.ShouldBe(StoreKind.PartSlot);
        place.Address.Owner.ShouldBe(pistol.Id);
        place.IsOwn.ShouldBeTrue();
    }

    [Fact]
    public void Find_ANumberNothingHas_GivesNull()
    {
        (_, ClientWorld client) = Start();

        new ReachMap(client).Find(987654).ShouldBeNull();
    }

    [Fact]
    public void RoomFor_ARifleTooLongForThePockets_OffersAWeaponSlot()
    {
        (GameSession session, ClientWorld client) = Start();
        Stand(session, client, session.World.StashPoint);
        ReachMap map = new(client);
        Item rifle = map.Items().First(place => !place.IsOwn && place.Item.Template.Id == "akm").Item;

        StoreAddress room = map.RoomFor(rifle, isOwnSide: true)!.Value;

        room.ShouldBe(new StoreAddress(StoreKind.EquipmentSlot, map.OwnId, (int)EquipmentSlot.FirstWeapon));
    }

    [Fact]
    public void RoomFor_TheStashWithNoTabShown_LeavesTheTabToTheHost()
    {
        (GameSession session, ClientWorld client) = Start();
        Stand(session, client, session.World.StashPoint);
        ReachMap map = new(client);
        Item pistol = client.Gear.In(EquipmentSlot.Sidearm)!;

        map.RoomFor(pistol, isOwnSide: false).ShouldBe(new StoreAddress(StoreKind.StashTab, 0, -1));
        map.RoomFor(pistol, isOwnSide: false, stashTab: 0).ShouldBe(new StoreAddress(StoreKind.StashTab, 0, 0));
    }

    [Fact]
    public void HasRoom_ForARigInItsOwnCells_IsFalse()
    {
        (_, ClientWorld client) = Start();
        Item rig = client.Gear.In(EquipmentSlot.Rig)!;

        ReachMap.HasRoom(rig.Grids[0], rig).ShouldBeFalse();
    }

    [Fact]
    public void IsCurrent_AfterTheGearChanged_IsFalse()
    {
        (GameSession session, ClientWorld client) = Start();
        ReachMap map = new(client);
        map.IsCurrent(client).ShouldBeTrue();

        session.Apply(Player, new HoldCommand(EquipmentSlot.Melee));
        Pump(session, client, 2);

        map.IsCurrent(client).ShouldBeFalse();
    }

    private static (GameSession Session, ClientWorld Client) Start()
    {
        GameSession session = new(seed: 5);
        ClientWorld client = new();
        client.Apply(MessageCodec.DecodeHost(MessageCodec.Encode(session.Join(Player, "Ann"))));
        Pump(session, client, 2);
        return (session, client);
    }

    private static void Stand(GameSession session, ClientWorld client, MapPoint place)
    {
        int body = session.World.BodyOf(Player)!.Id;
        session.Apply(Player, new PoseCommand(body, place.X, place.Z, 0f, 0f, SurvivorAct.Idle));
        Pump(session, client, 2);
    }

    // Steps the host and hands the player every message, through the bytes as the network would.
    private static void Pump(GameSession session, ClientWorld client, int ticks)
    {
        for (int tick = 0; tick < ticks; tick++)
        {
            session.Step();
            foreach (Outgoing outgoing in session.TakeOutgoing())
            {
                client.Apply(MessageCodec.DecodeHost(MessageCodec.Encode(outgoing.Message)));
            }
        }
    }
}
