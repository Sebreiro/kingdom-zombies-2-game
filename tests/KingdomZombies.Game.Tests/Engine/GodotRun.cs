using System;
using System.Collections.Generic;
using System.Linq;

namespace KingdomZombies.Game.Tests.Engine;

/// <summary>What one finished Godot process returned and printed.</summary>
internal sealed record GodotRun(int ExitCode, string Output, string Errors)
{
    private static readonly string[] _errorPrefixes = ["ERROR:", "SCRIPT ERROR:", "USER ERROR:", "USER SCRIPT ERROR:"];

    /// <summary>The lines Godot printed as errors, from both streams.</summary>
    public IReadOnlyList<string> ErrorLines =>
    [
        .. (Output + Environment.NewLine + Errors)
            .Split('\n')
            .Select(line => line.Trim())
            .Where(line => _errorPrefixes.Any(prefix => line.StartsWith(prefix, StringComparison.Ordinal))),
    ];

    /// <summary>Everything the process printed, for a failed assertion's message.</summary>
    public string Transcript => $"exit code {ExitCode}\n--- output ---\n{Output}\n--- errors ---\n{Errors}";
}
