# Writing tests

## Which project

A type is tested in the test project of its own project: a type in `KingdomZombies.Core` in `KingdomZombies.Core.Tests`, a type in `KingdomZombies.Application` in `KingdomZombies.Application.Tests`. The test file mirrors the path of the type and adds `Tests` to the name.

A test file has the same line limit as every other file. When it is reached, split the tests by the behavior they cover into classes named after it: `GameSimulationWaveTests` beside `GameSimulationTests`.

A test project sees the project it references and the projects that one references. A test in `KingdomZombies.Application.Tests` can therefore create Core types without a change to its project file.

Most behavior belongs in those two projects, where a test needs no engine. Write an [engine test](engine-tests.md) only for what Godot itself must prove, such as a scene that loads.

## Shape of a test

```csharp
using KingdomZombies.Core.Simulation;
using Shouldly;
using Xunit;

namespace KingdomZombies.Core.Tests.Simulation;

public sealed class GameSimulationTests
{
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
```

- **Name:** `Method_Scenario_Outcome`. The name alone tells a reader what broke.
- **Body:** arrange, act, assert, with a blank line between the parts.
- **Assertions:** [Shouldly](https://docs.shouldly.org): `value.ShouldBe(expected)`, `list.ShouldBeEmpty()`, `Should.Throw<T>(() => ...)`. `Xunit.Assert` is banned so that every test reads the same way.
- **One behavior per test.** Use `[Theory]` with `[InlineData]` for the same behavior over several inputs.

## Keep tests reliable

- A test owns its data. It creates what it needs and shares no state with another test.
- No waiting for time to pass and no real clock. Core takes time as ticks, so a test steps the simulation as far as it needs.
- No random values without a fixed seed.
- A test reads only files that are in the repository. Use [RepositoryPaths](../../tests/KingdomZombies.Testing/RepositoryPaths.cs) to find them.
- A test runs or is deleted. A skipped test would pass the gate without running.

The build enforces the waiting and the skipping rule: `Thread.Sleep`, `Task.Delay`, `Skip` and `Explicit` are on the [banned API list](../../build/README.md) for test projects.

## Run tests

Run from the repository root.

| Goal | Command |
| --- | --- |
| Everything | `dotnet test` |
| Everything, as CI does | `dotnet test -p:Strict=true` |
| One project | `dotnet test --project tests/KingdomZombies.Core.Tests` |
| One class | `dotnet test --project tests/KingdomZombies.Core.Tests --filter-class "*GameSimulationTests"` |
| One test | `dotnet test --project tests/KingdomZombies.Core.Tests --filter-method "*Step_CalledThreeTimes*"` |

Give `--project` whenever you filter: a project in which the filter matches no test reports a failure.

In the IDE, open `KingdomZombies.slnx` and use the test window to run or debug any test.
