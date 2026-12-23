using System.Threading.Tasks;
using Shouldly;
using Xunit;

namespace KingdomZombies.Game.Tests.Engine;

/// <summary>
/// Imports the game project's resources once before the engine tests, as opening the editor would. A fresh checkout
/// has no import cache, and Godot cannot run a project without one.
/// </summary>
public sealed class GameProjectImport : IAsyncLifetime
{
    public async ValueTask InitializeAsync()
    {
        if (GodotExecutable.Path is null)
        {
            return;
        }

        GodotRun import = await GodotRunner.RunAsync(["--import"], TestContext.Current.CancellationToken);

        import.ExitCode.ShouldBe(0, import.Transcript);
    }

    public ValueTask DisposeAsync()
    {
        return ValueTask.CompletedTask;
    }
}
