using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using KingdomZombies.Testing;

namespace KingdomZombies.Game.Tests.Engine;

/// <summary>Starts Godot without a window on the game project and collects what it prints.</summary>
internal static partial class GodotRunner
{
    private static readonly TimeSpan _timeout = TimeSpan.FromMinutes(5);

    /// <summary>Runs <c>godot --headless --path [game project] [arguments]</c> until it exits.</summary>
    /// <exception cref="TimeoutException">Godot was still running after five minutes and was stopped.</exception>
    public static async Task<GodotRun> RunAsync(IReadOnlyList<string> arguments, CancellationToken cancellationToken)
    {
        using Process process = new() { StartInfo = StartInfo(arguments) };
        StringBuilder output = new();
        StringBuilder errors = new();
        process.OutputDataReceived += (_, line) => Append(output, line.Data);
        process.ErrorDataReceived += (_, line) => Append(errors, line.Data);
        process.Start();
        process.BeginOutputReadLine();
        process.BeginErrorReadLine();

        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(_timeout);
        try
        {
            await process.WaitForExitAsync(timeout.Token);
        }
        catch (OperationCanceledException canceled)
        {
            process.Kill(entireProcessTree: true);
            if (cancellationToken.IsCancellationRequested)
            {
                throw;
            }

            GodotRun stopped = new(ExitCode: -1, Output: Text(output), Errors: Text(errors));
            throw new TimeoutException(
                $"Godot was still running after {_timeout.TotalMinutes:0} minutes and was stopped. "
                + $"Arguments: {string.Join(' ', process.StartInfo.ArgumentList)}\n{stopped.Transcript}",
                canceled);
        }

        return new GodotRun(ExitCode: process.ExitCode, Output: Text(output), Errors: Text(errors));
    }

    private static ProcessStartInfo StartInfo(IReadOnlyList<string> arguments)
    {
        string executable = GodotExecutable.Path ?? throw new InvalidOperationException(GodotExecutable.MissingMessage);
        if (!File.Exists(executable))
        {
            throw new FileNotFoundException(
                $"The {GodotExecutable.EnvironmentVariable} environment variable names a file that does not exist: "
                + executable,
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

        return startInfo;
    }

    // Lines arrive on other threads while the process runs, and a timeout reads them before the process has ended.
    private static void Append(StringBuilder text, string? line)
    {
        if (line is not null)
        {
            lock (text)
            {
                text.AppendLine(ColorCodePattern().Replace(line, string.Empty));
            }
        }
    }

    private static string Text(StringBuilder text)
    {
        lock (text)
        {
            return text.ToString();
        }
    }

    // Godot colors some lines with terminal codes even when its output is not a terminal.
    [GeneratedRegex(@"\x1b\[[0-9;]*[A-Za-z]", RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex ColorCodePattern();
}
