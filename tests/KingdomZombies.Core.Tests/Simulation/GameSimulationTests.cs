using KingdomZombies.Core.Simulation;
using KingdomZombies.Core.Zombies;
using Shouldly;
using Xunit;

namespace KingdomZombies.Core.Tests.Simulation;

public sealed class GameSimulationTests
{
    [Fact]
    public void Tick_NewSimulation_IsZero()
    {
        GameSimulation simulation = new();

        simulation.Tick.ShouldBe(0);
    }

    [Fact]
    public void Step_CalledThreeTimes_AdvancesTickToThree()
    {
        GameSimulation simulation = new();

        simulation.Step();
        simulation.Step();
        simulation.Step();

        simulation.Tick.ShouldBe(3);
    }

    [Fact]
    public void Step_PastTheStandingTimeOfTheZombie_ZombieWalks()
    {
        GameSimulation simulation = new();

        for (int tick = 0; tick < 3 * SimulationTick.PerSecond; tick++)
        {
            simulation.Step();
        }

        simulation.Zombie.Activity.ShouldBe(ZombieActivity.Walking);
    }
}
