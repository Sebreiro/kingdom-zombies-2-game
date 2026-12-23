using System.Threading;
using System.Threading.Tasks;
using Shouldly;
using Xunit;

namespace KingdomZombies.Game.Tests.Engine;

/// <summary>
/// Prepares the game project once before the engine tests. It checks that the Godot it found is the build the game
/// needs, then imports the project's resources as opening the editor would: a fresh checkout has no import cache,
/// and Godot cannot run a project without one.
/// </summary>
public sealed class GameProjectImport : IAsyncLifetime
{
    public async ValueTask InitializeAsync()
    {
        if (GodotExecutable.Path is null)
        {
            return;
        }

        CancellationToken cancellationToken = TestContext.Current.CancellationToken;
        GodotRun version = await GodotRunner.RunAsync(["--version"], cancellationToken);
        string printedVersion = version.Output.Trim();

        GodotVersion.IsRequiredBuild(printedVersion).ShouldBeTrue(
            $"The engine tests need the .NET build of Godot {GodotVersion.Required}, "
            + $"but {GodotExecutable.Path} is \"{printedVersion}\". See docs/workflow/setup.md#godot.");

        GodotRun import = await GodotRunner.RunAsync(["--import"], cancellationToken);

        import.ExitCode.ShouldBe(0, import.Transcript);
    }

    public ValueTask DisposeAsync()
    {
        return ValueTask.CompletedTask;
    }
}
