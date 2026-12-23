using System.Threading.Tasks;
using KingdomZombies.Game.Tests.Engine;
using Shouldly;
using Xunit;

namespace KingdomZombies.Game.Tests.Camp;

public sealed class BarricadeViewTests
{
    [EngineFact]
    public async Task MainScene_RunUntilTheFirstHit_RocksTheBarricadeOnce()
    {
        // Nine seconds of game time: the first strike of the zombie lands, the second one does not yet.
        GodotRun run = await GodotRunner.RunAsync(
            ["--fixed-fps", "60", "--quit-after", "540"],
            TestContext.Current.CancellationToken);

        run.ErrorLines.ShouldBeEmpty(run.Transcript);
        run.WarningLines.ShouldBeEmpty(run.Transcript);
        run.ExitCode.ShouldBe(0, run.Transcript);
        run.Output.ShouldContain("Barricade rocks after hit 1");
        run.Output.ShouldNotContain("Barricade rocks after hit 2");
    }
}
