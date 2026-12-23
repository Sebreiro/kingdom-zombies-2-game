using KingdomZombies.Core.Simulation;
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
}
