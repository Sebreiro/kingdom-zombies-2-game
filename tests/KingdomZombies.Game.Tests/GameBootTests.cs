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
        GodotRun run = await GodotRunner.RunAsync(["--quit-after", "10"], TestContext.Current.CancellationToken);

        run.ErrorLines.ShouldBeEmpty(run.Transcript);
        run.ExitCode.ShouldBe(0, run.Transcript);
        run.Output.ShouldContain("KingdomZombies started");
    }
}
