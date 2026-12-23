# Engine tests

An engine test starts the Godot editor binary without a window on the real game project, waits for it to exit and checks what it printed. The tests live in [KingdomZombies.Game.Tests](../../tests/KingdomZombies.Game.Tests) and run with every `dotnet test`.

## When to write one

Write an engine test for what only the engine can prove:

- the project imports and the main scene starts without an error
- a scene loads with its scripts and resources attached

Everything else is cheaper as a unit test in Core or Application. An engine test starts a process and takes seconds, so keep them few.

## How Godot is found

[GodotExecutable](../../tests/KingdomZombies.Game.Tests/Engine/GodotExecutable.cs) uses one of two sources:

1. The `GODOT` environment variable, when it is set: the full path of the Godot .NET executable. `PATH` is then not searched, and a path that does not exist fails the tests.
2. Otherwise `PATH`: the first file with one of the names the [setup page](../workflow/setup.md#godot) lists.

When neither gives an executable, a plain `dotnet test` skips the engine tests, and the skip message says how to set it up. The [gate](../workflow/checks.md#the-gate) does not skip: there they fail with that message. [Setup](../workflow/setup.md#godot) says which Godot to install.

The Godot that was found must be the .NET build of the version the game project names. [GodotVersion](../../tests/KingdomZombies.Game.Tests/Engine/GodotVersion.cs) compares the two before the first test. Another version fails every engine test with a message that names both.

## Write one

```csharp
public sealed class GameBootTests
{
    [EngineFact]
    public async Task MainScene_RunHeadless_StartsWithoutErrors()
    {
        GodotRun run = await GodotRunner.RunAsync(
            ["--fixed-fps", "60", "--quit-after", "10"],
            TestContext.Current.CancellationToken);

        run.ErrorLines.ShouldBeEmpty(run.Transcript);
        run.WarningLines.ShouldBeEmpty(run.Transcript);
        run.ExitCode.ShouldBe(0, run.Transcript);
        run.Output.ShouldContain("KingdomZombies started");
    }
}
```

- Mark the test with `[EngineFact]` instead of `[Fact]`. In a plain run it skips the test on a machine without Godot, the one skip this repository allows.
- [GodotRunner](../../tests/KingdomZombies.Game.Tests/Engine/GodotRunner.cs) runs `godot --headless --path <game project>` with your arguments. The first argument can also be a scene path.
- `--fixed-fps 60 --quit-after 10` ends the game after ten frames of exactly 1/60 second each, with one physics tick per frame and no waiting. Without `--fixed-fps` a frame follows the real clock, so the number of physics ticks in a run differs from machine to machine.
- [GodotRun](../../tests/KingdomZombies.Game.Tests/Engine/GodotRun.cs) holds the exit code, the output, `ErrorLines` and `WarningLines`. An exception in a script is an error line. Godot warns where it repairs something by itself, such as a scene that names a resource id that no longer exists.
- A test sees only what Godot prints. To check what a node shows, print the value in the node with `GD.Print` and look for the line, as this test looks for the start message of `Main`. [Decision 0003](../architecture/decisions/0003-one-test-command.md) names the alternative for the day that is not enough.
- Pass `run.Transcript` as the message, so a failure shows everything Godot printed.

## What happens around the test

- The game project is built first. The test project references it for build order only. Godot always loads the Debug build, so the game is built as Debug even for `dotnet test -c Release`.
- [GameProjectImport](../../tests/KingdomZombies.Game.Tests/Engine/GameProjectImport.cs) checks the Godot version and runs `godot --headless --import` once before the first test, as opening the editor would. A fresh checkout has no import cache.
- Engine tests run one at a time, because they share the project folder. [AssemblySetup.cs](../../tests/KingdomZombies.Game.Tests/AssemblySetup.cs) sets the single import and the one-at-a-time run.
- A Godot process that runs past the time limit in `GodotRunner` is stopped. The test fails with everything Godot printed until then.
