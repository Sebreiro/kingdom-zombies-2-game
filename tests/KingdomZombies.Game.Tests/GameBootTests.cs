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
}
