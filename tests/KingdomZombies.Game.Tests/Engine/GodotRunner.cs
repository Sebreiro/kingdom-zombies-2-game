using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using KingdomZombies.Testing;

namespace KingdomZombies.Game.Tests.Engine;

/// <summary>Starts Godot without a window on the game project and collects what it prints.</summary>
internal static class GodotRunner
{
    private static readonly TimeSpan _timeout = TimeSpan.FromMinutes(5);

    /// <summary>Runs <c>godot --headless --path [game project] [arguments]</c> until it exits.</summary>
    public static async Task<GodotRun> RunAsync(IReadOnlyList<string> arguments, CancellationToken cancellationToken)
    {
        string executable = GodotExecutable.Path ?? throw new InvalidOperationException(GodotExecutable.MissingMessage);
        if (!File.Exists(executable))
        {
            throw new FileNotFoundException(
                $"The {GodotExecutable.EnvironmentVariable} environment variable names a file that does not exist.",
                executable);
        }

        ProcessStartInfo startInfo = new(executable)
        {
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true,
        };
        startInfo.ArgumentList.Add("--headless");
        startInfo.ArgumentList.Add("--path");
        startInfo.ArgumentList.Add(RepositoryPaths.GameProject);
        foreach (string argument in arguments)
        {
            startInfo.ArgumentList.Add(argument);
        }

        using Process process = Process.Start(startInfo)
            ?? throw new InvalidOperationException($"{executable} did not start.");
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(_timeout);
        try
        {
            Task<string> output = process.StandardOutput.ReadToEndAsync(timeout.Token);
            Task<string> errors = process.StandardError.ReadToEndAsync(timeout.Token);
            await process.WaitForExitAsync(timeout.Token);
            return new GodotRun(ExitCode: process.ExitCode, Output: await output, Errors: await errors);
        }
        catch (OperationCanceledException)
        {
            process.Kill(entireProcessTree: true);
            throw;
        }
    }
}
