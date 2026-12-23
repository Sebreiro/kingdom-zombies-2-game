using System;
using System.Collections.Generic;
using System.Linq;

namespace KingdomZombies.Game.Tests.Engine;

/// <summary>What one finished Godot process returned and printed.</summary>
internal sealed record GodotRun(int ExitCode, string Output, string Errors)
{
    private static readonly string[] _errorPrefixes = ["ERROR:", "SCRIPT ERROR:", "USER ERROR:", "USER SCRIPT ERROR:"];
    private static readonly string[] _warningPrefixes = ["WARNING:", "USER WARNING:"];

    /// <summary>The lines Godot printed as errors, from both streams.</summary>
    public IReadOnlyList<string> ErrorLines => LinesStartingWith(_errorPrefixes);

    /// <summary>
    /// The lines Godot printed as warnings, from both streams. Godot warns where it repairs something by itself,
    /// for example a scene that names a resource id that no longer exists.
    /// </summary>
    public IReadOnlyList<string> WarningLines => LinesStartingWith(_warningPrefixes);

    /// <summary>Everything the process printed, for a failed assertion's message.</summary>
    public string Transcript => $"exit code {ExitCode}\n--- output ---\n{Output}\n--- errors ---\n{Errors}";

    private IReadOnlyList<string> LinesStartingWith(string[] prefixes)
    {
        return
        [
            .. (Output + Environment.NewLine + Errors)
                .Split('\n')
                .Select(line => line.Trim())
                .Where(line => prefixes.Any(prefix => line.StartsWith(prefix, StringComparison.Ordinal))),
        ];
    }
}
