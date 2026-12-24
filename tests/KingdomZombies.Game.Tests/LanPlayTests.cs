using System.Threading;
using System.Threading.Tasks;
using KingdomZombies.Game.Tests.Engine;
using Shouldly;
using Xunit;

namespace KingdomZombies.Game.Tests;

public sealed class LanPlayTests
{
    [EngineFact]
    public async Task Guest_JoinsAHostOnThisMachine_IsShownTheWorld()
    {
        CancellationToken cancellationToken = TestContext.Current.CancellationToken;

        // The host ends when the guest has come and gone, the guest when it was shown the world. The frame limit
        // ends a run where that never happens: at 60 frames a second it is two minutes for the host.
        Task<GodotRun> hosting = GodotRunner.RunAsync(
            ["--max-fps", "60", "--quit-after", "7200", "--", "--host", "--port=47951", "--quit-when-left"],
            cancellationToken);
        GodotRun guest = await GodotRunner.RunAsync(
            ["--max-fps", "60", "--quit-after", "3600", "--", "--join=127.0.0.1", "--port=47951", "--quit-on-world"],
            cancellationToken);
        GodotRun host = await hosting;

        guest.Output.ShouldContain("KingdomZombies world shown", customMessage: guest.Transcript);
        guest.ErrorLines.ShouldBeEmpty(guest.Transcript);
        guest.WarningLines.ShouldBeEmpty(guest.Transcript);
        host.ErrorLines.ShouldBeEmpty(host.Transcript);
        host.WarningLines.ShouldBeEmpty(host.Transcript);
        host.ExitCode.ShouldBe(0, host.Transcript);
    }
}
