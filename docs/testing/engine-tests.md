# Engine tests

An engine test starts the Godot editor binary without a window on the real game project, waits for it to exit and checks what it printed. The tests live in [KingdomZombies.Game.Tests](../../tests/KingdomZombies.Game.Tests) and run with every `dotnet test`.

## When to write one

Write an engine test for what only the engine can prove:

- the project imports and the main scene starts without an error
- a scene loads with its scripts and resources attached
- a hosted game shows its world, and a second process joins it over the network
- the motions of the hands play on the real models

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

## Run the game for a check

The game takes arguments after `--`. A person starts it without any. [RunOptions](../../src/KingdomZombies.Game/Play/RunOptions.cs) and [SmokeRun](../../src/KingdomZombies.Game/Play/SmokeRun.cs) read them.

| Argument | What it does |
| --- | --- |
| `--host` | Hosts a game at once with seed 1, so every run has the same world |
| `--join=127.0.0.1` | Joins the game hosted at that address at once |
| `--port=47950` | The port to host on or join at. Give each test its own, so a game that is running does not get in the way |
| `--skip=2060` | The hosted world runs that many seconds ahead before it is shown. A day is 1,200 seconds and the second night starts at 2,000 |
| `--quit-on-world` | Ends the run half a second after the world is shown |
| `--quit-when-left` | Ends a hosted run once a guest has come and gone |

Two processes that talk to each other need real time: pass `--max-fps 60` instead of `--fixed-fps 60`, as [LanPlayTests](../../tests/KingdomZombies.Game.Tests/LanPlayTests.cs) does.

To look at the game without playing it, start it with a window and ask for a picture. These arguments need `--snap` or `--warp`:

| Argument | What it does |
| --- | --- |
| `--snap=C:/shots/a.png` | Saves a picture of the screen and ends the run |
| `--snap-after=6` | The seconds until the picture. Three without it |
| `--menu` | The picture is one of the main menu |
| `--warp=203,216,8,-4` | Puts the player at x and z, turned and tilted by degrees. The camp center is at 201, 201 |
| `--visit=zombie` | Puts the player in front of the nearest `zombie`, `tree`, `box` or `ruin`. `--tilt=-35` makes them look down by that many degrees there |
| `--press=fire@1.5,aim@2+3` | Presses an input action at a second of the run, held for 0.1 seconds or for the seconds after `+` |
| `--weapon=akm,ak_scope_side` | On the host, puts a loaded firearm of that name into the hands, with two more magazines. Each word after it fits a part, and `jammed` jams it |
| `--open=build` | Opens a screen two seconds before the picture: `inventory`, `build`, `building`, `survivor`, `pause`, `ghost` |
| `--lose=camp` | On the host, buries every survivor after `--lose-after=2` seconds, so the end of the game shows. `--lose=body` spares the bodies of the other players |
| `--inventory-demo=ctrl=store.m4,wait` | Opens the inventory and plays the mouse on it step by step. [ScreenDemo](../../src/KingdomZombies.Game/Bags/ScreenDemo.cs) lists the steps. It needs none of the other arguments |

```sh
godot-4 --path src/KingdomZombies.Game -- --host --visit=tree --press=weapon_4@0.5,fire@1.6 --snap=C:/shots/chop.png --snap-after=4
```
