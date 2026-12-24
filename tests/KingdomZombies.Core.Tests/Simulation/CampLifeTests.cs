using KingdomZombies.Core.Camp;
using KingdomZombies.Core.Daylight;
using KingdomZombies.Core.Health;
using KingdomZombies.Core.Simulation;
using KingdomZombies.Core.Survivors;
using Shouldly;
using Xunit;

namespace KingdomZombies.Core.Tests.Simulation;

public sealed class CampLifeTests
{
    [Fact]
    public void Step_SurvivorStarvedAtDawnWhileAMedicWorks_IsBuriedAndTheDayGoesOn()
    {
        GameWorld world = TestWorlds.Empty();
        Survivor medic = TestWorlds.AddSurvivor(world, 0f, 8f);
        TestWorlds.AddWorkplace(world, BuildingKind.Infirmary, 5, 4, medic);
        Survivor weak = TestWorlds.AddSurvivor(world, 3f, 8f);
        weak.Health.Damage(BodyPart.Head, weak.Health.Maximum(BodyPart.Head) - 1f);
        world.Clock.Pass(DayClock.DayLength, world.Changes);
        CampLife life = new();

        life.Step(world, 1f);
        life.Step(world, 1f);

        world.Survivors.Find(weak.Id).ShouldBeNull();
        medic.IsAlive.ShouldBeTrue();
        world.Tally.SurvivorsLost.ShouldBe(1);
    }
}
