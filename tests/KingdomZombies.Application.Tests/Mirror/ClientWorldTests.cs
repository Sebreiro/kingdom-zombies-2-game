using System.Linq;
using KingdomZombies.Application.Codec;
using KingdomZombies.Application.Commands;
using KingdomZombies.Application.Messages;
using KingdomZombies.Application.Mirror;
using KingdomZombies.Application.Sessions;
using KingdomZombies.Core.Camp;
using KingdomZombies.Core.Geometry;
using KingdomZombies.Core.Inventory;
using KingdomZombies.Core.Items;
using KingdomZombies.Core.Items.Catalog;
using KingdomZombies.Core.Simulation;
using KingdomZombies.Core.Weapons;
using Shouldly;
using Xunit;

namespace KingdomZombies.Application.Tests.Mirror;

public sealed class ClientWorldTests
{
    private const int Player = 1;

    [Fact]
    public void Apply_TheWorldAndWhatFollows_MirrorsTheHost()
    {
        (GameSession session, ClientWorld client) = Start();

        client.PlayerId.ShouldBe(Player);
        client.Buildings.Count.ShouldBe(session.World.Camp.Buildings.Count);
        client.Trees.Count.ShouldBe(session.World.Woods.Trees.Count);
        client.StashCount(ItemIds.Wood).ShouldBe(session.World.Camp.Stash.Count(ItemIds.Wood));
        client.Me!.Id.ShouldBe(session.World.BodyOf(Player)!.Id);
        client.Gear.In(EquipmentSlot.Sidearm)!.Template.Id.ShouldBe("p9");
    }

    [Fact]
    public void Apply_ABuildingPlacedAndTakenDown_AppearsAndGoesAway()
    {
        (GameSession session, ClientWorld client) = Start();
        GridCell origin = GameWorld.MainOrigin.Offset(4, 4);

        session.Apply(Player, new PlaceCommand(BuildingKind.Wall, origin.X, origin.Z, 0));
        Pump(session, client, 2);
        BuildingData wall = client.Buildings.Values.Single(building => building.Kind == BuildingKind.Wall);
        session.Apply(Player, new DemolishCommand(wall.Id));
        Pump(session, client, 2);

        wall.IsBuilt.ShouldBeFalse();
        client.Buildings.Values.ShouldNotContain(building => building.Kind == BuildingKind.Wall);
    }

    [Fact]
    public void CheckPlace_OnATentOrWithoutTheMeans_SaysWhy()
    {
        (GameSession session, ClientWorld client) = Start();
        BuildingData tent = client.Buildings.Values.First(building => building.Kind == BuildingKind.Tent);

        client.CheckPlace(BuildingKind.Wall, new GridCell(tent.X, tent.Z), 0).ShouldBe(PlacementProblem.GroundTaken);
        client.CheckPlace(BuildingKind.Wall, GameWorld.MainOrigin.Offset(4, 4), 0).ShouldBe(PlacementProblem.None);
        client.CheckPlace(BuildingKind.Workshop, GameWorld.MainOrigin.Offset(4, 4), 0).ShouldBe(PlacementProblem.MainLevelTooLow);
        session.World.Camp.Stash.Take(ItemIds.Wood, 1000);
        Pump(session, client, 10);
        client.CheckPlace(BuildingKind.Wall, GameWorld.MainOrigin.Offset(4, 4), 0).ShouldBe(PlacementProblem.CannotAfford);
    }

    [Fact]
    public void PredictTrigger_WithThePistolInHand_SpendsARoundOfTheCopyOnly()
    {
        (GameSession session, ClientWorld client) = Start();
        session.Apply(Player, new HoldCommand(EquipmentSlot.Sidearm));
        Pump(session, client, 2);
        int before = WeaponAssembly.MagazineOf(client.Held!)!.Rounds.Count;

        client.PredictTrigger(out AmmoSpec? round).ShouldBe(TriggerResult.Fired);

        round!.Caliber.ShouldBe(client.Held!.Template.Weapon!.Caliber);

        WeaponAssembly.MagazineOf(client.Held!)!.Rounds.Count.ShouldBe(before - 1);
        WeaponAssembly.MagazineOf(session.World.BodyOf(Player)!.InHands!)!.Rounds.Count.ShouldBe(before);
    }

    [Fact]
    public void BuildOptions_AtTheStart_OffersWhatACampfireAllows()
    {
        (_, ClientWorld client) = Start();

        BuildOption[] options = [.. client.BuildOptions()];

        options.Single(option => option.Definition.Kind == BuildingKind.LumberCamp).IsUnlocked.ShouldBeTrue();
        options.Single(option => option.Definition.Kind == BuildingKind.Armory).IsUnlocked.ShouldBeFalse();
        options.ShouldNotContain(option => option.Definition.Kind == BuildingKind.CampCenter);
    }

    private static (GameSession Session, ClientWorld Client) Start()
    {
        GameSession session = new(seed: 5);
        ClientWorld client = new();
        client.Apply(MessageCodec.DecodeHost(MessageCodec.Encode(session.Join(Player, "Ann"))));
        Pump(session, client, 2);
        return (session, client);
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
