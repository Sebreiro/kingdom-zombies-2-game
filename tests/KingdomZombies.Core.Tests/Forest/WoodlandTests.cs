using System;
using System.Linq;
using KingdomZombies.Core.Changes;
using KingdomZombies.Core.Forest;
using KingdomZombies.Core.Geometry;
using KingdomZombies.Core.Simulation;
using KingdomZombies.Core.Terrain;
using Shouldly;
using Xunit;

namespace KingdomZombies.Core.Tests.Forest;

public sealed class WoodlandTests
{
    private static readonly GridCell _cell = new(120, 100);

    [Fact]
    public void Strike_OnAStandingTree_LeavesACutOnTheSideOfTheStriker()
    {
        GameWorld world = TestWorlds.Empty();
        WoodTree tree = world.Woods.Plant(_cell, _cell.Center, 0, 1f)!;

        world.Woods.Strike(tree, tree.Position + new MapPoint(1.5f, 0f), 0.9f, 12f).ShouldBeTrue();

        tree.Cuts.Count.ShouldBe(1);
        tree.Cuts[0].Angle.ShouldBe(MathF.PI / 2f, 0.001f);
        tree.Cuts[0].Height.ShouldBe(0.9f);
        tree.Stage.ShouldBe(TreeStage.Standing);
    }

    [Fact]
    public void Strike_ThroughTheTrunk_FellsTheTreeAwayFromTheLastBlow()
    {
        GameWorld world = TestWorlds.Empty();
        WoodTree tree = world.Woods.Plant(_cell, _cell.Center, 0, 1f)!;

        world.Woods.Strike(tree, tree.Position + new MapPoint(1.5f, 0f), 0.9f, WoodTree.FullWood);

        tree.Stage.ShouldBe(TreeStage.Falling);
        MapPoint.FromAngle(tree.FallAngle).X.ShouldBe(-1f, 0.001f);
        world.Map.UseAt(_cell).ShouldBe(CellUse.Stump);
        world.Changes.Events.Select(gameEvent => gameEvent.Kind).ShouldContain(GameEventKind.TreeFell);
    }

    [Fact]
    public void Pass_AfterTheFall_LeavesThreeLogsAlongTheFallAndAStump()
    {
        GameWorld world = TestWorlds.Empty();
        WoodTree tree = world.Woods.Plant(_cell, _cell.Center, 0, 1f)!;
        world.Woods.Strike(tree, tree.Position + new MapPoint(1.5f, 0f), 0.9f, WoodTree.FullWood);

        world.Woods.Pass(Woodland.FallSeconds + 0.1f);

        tree.Stage.ShouldBe(TreeStage.Stump);
        world.Woods.Logs.Count.ShouldBe(Woodland.LogsPerTree);
        world.Woods.Logs.ShouldAllBe(log => log.Position.X < tree.Position.X && MathF.Abs(log.Position.Z - tree.Position.Z) < 0.01f);
    }

    [Fact]
    public void Pass_AfterTheRegrowTime_MakesTheStumpATreeAgain()
    {
        GameWorld world = TestWorlds.Empty();
        WoodTree tree = world.Woods.Plant(_cell, _cell.Center, 0, 1f)!;
        world.Woods.Strike(tree, tree.Position + new MapPoint(1.5f, 0f), 0.9f, WoodTree.FullWood);
        world.Woods.Pass(Woodland.FallSeconds + 0.1f);

        world.Woods.Pass(Woodland.RegrowSeconds + 1f);

        tree.Stage.ShouldBe(TreeStage.Standing);
        tree.Wood.ShouldBe(WoodTree.FullWood);
        tree.Cuts.ShouldBeEmpty();
        world.Map.UseAt(_cell).ShouldBe(CellUse.Tree);
    }

    [Fact]
    public void PickUp_LogSomeoneCarries_IsRefused()
    {
        GameWorld world = TestWorlds.Empty();
        WoodTree tree = world.Woods.Plant(_cell, _cell.Center, 0, 1f)!;
        world.Woods.Strike(tree, tree.Position + new MapPoint(1.5f, 0f), 0.9f, WoodTree.FullWood);
        world.Woods.Pass(Woodland.FallSeconds + 0.1f);
        Log log = world.Woods.Logs.First();

        world.Woods.PickUp(log, 7).ShouldBeTrue();

        world.Woods.PickUp(log, 8).ShouldBeFalse();
        world.Woods.CarriedBy(7).ShouldBe(log);
    }
}
