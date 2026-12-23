using System.Threading.Tasks;
using KingdomZombies.Game.Tests.Engine;
using Shouldly;
using Xunit;

namespace KingdomZombies.Game.Tests.Zombies;

public sealed class ZombieViewTests
{
    [EngineFact]
    public async Task MainScene_RunUntilTheZombieAttacks_PlaysTheClipOfEachActivity()
    {
        // Nine seconds of game time: the zombie stands, walks to the barricade and starts to strike it.
        GodotRun run = await GodotRunner.RunAsync(
            ["--fixed-fps", "60", "--quit-after", "540"],
            TestContext.Current.CancellationToken);

        run.ErrorLines.ShouldBeEmpty(run.Transcript);
        run.WarningLines.ShouldBeEmpty(run.Transcript);
        run.ExitCode.ShouldBe(0, run.Transcript);
        run.Output.ShouldContain("Zombie plays idle");
        run.Output.ShouldContain("Zombie plays walk");
        run.Output.ShouldContain("Zombie plays attack");
    }
}
