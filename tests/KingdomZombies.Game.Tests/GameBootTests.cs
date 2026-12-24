using System.Threading.Tasks;
using KingdomZombies.Game.Tests.Engine;
using Shouldly;
using Xunit;

namespace KingdomZombies.Game.Tests;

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

    [EngineFact]
    public async Task MainScene_HostAGame_ShowsTheWorldWithoutErrors()
    {
        // Three seconds of the game: the world is built, the survivors start their day and the host's news is shown.
        GodotRun run = await GodotRunner.RunAsync(
            ["--fixed-fps", "60", "--quit-after", "180", "--", "--host", "--port=47950"],
            TestContext.Current.CancellationToken);

        run.ErrorLines.ShouldBeEmpty(run.Transcript);
        run.WarningLines.ShouldBeEmpty(run.Transcript);
        run.ExitCode.ShouldBe(0, run.Transcript);
        run.Output.ShouldContain("KingdomZombies world shown");
    }

    [EngineFact]
    public async Task MainScene_HostASecondNight_ShowsTheWaveWithoutErrors()
    {
        // The host runs the world ahead into the second night, where zombies walk in, before it shows anything.
        GodotRun run = await GodotRunner.RunAsync(
            ["--fixed-fps", "60", "--quit-after", "240", "--", "--host", "--port=47952", "--skip=2060"],
            TestContext.Current.CancellationToken);

        run.ErrorLines.ShouldBeEmpty(run.Transcript);
        run.WarningLines.ShouldBeEmpty(run.Transcript);
        run.ExitCode.ShouldBe(0, run.Transcript);
        run.Output.ShouldContain("KingdomZombies world shown");
    }

    [EngineFact]
    public async Task MainScene_UseAScopedRifle_PlaysEveryMotionWithoutErrors()
    {
        // The jam is cleared, a round fired, the magazine changed, a round fired through the scope, and the axe drawn and
        // swung. Then it is quiet for a while, because Godot warns about a sound that still plays when the run ends.
        const string Presses = "clear_jam@0.5,fire@2.6,reload@3.2,aim@6.5+1.5,fire@7.4,weapon_4@8.2,fire@9.8";
        GodotRun run = await GodotRunner.RunAsync(
            ["--fixed-fps", "60", "--quit-after", "1200", "--", "--host", "--port=47953", "--warp=100,112,180,0", "--weapon=m110,jammed", $"--press={Presses}"],
            TestContext.Current.CancellationToken);

        run.ErrorLines.ShouldBeEmpty(run.Transcript);
        run.WarningLines.ShouldBeEmpty(run.Transcript);
        run.ExitCode.ShouldBe(0, run.Transcript);
        run.Output.ShouldContain("The check hands out m110,jammed.");
    }
}
