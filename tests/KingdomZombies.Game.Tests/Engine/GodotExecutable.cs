using System;
using System.IO;
using System.Linq;
using System.Reflection;

namespace KingdomZombies.Game.Tests.Engine;

/// <summary>Finds the Godot .NET editor executable that the engine tests start.</summary>
internal static class GodotExecutable
{
    /// <summary>Holds the full path of the executable. When it is set, <c>PATH</c> is not searched.</summary>
    public const string EnvironmentVariable = "GODOT";

    public const string MissingMessage =
        "Godot was not found. Set the GODOT environment variable to the Godot .NET executable, "
        + "or put it on PATH as godot, godot4 or godot-4. See docs/testing/engine-tests.md.";

    private static readonly string[] _names = ["godot", "godot4", "godot-4"];

    /// <summary>The executable to start, or null when nothing is configured and nothing is on <c>PATH</c>.</summary>
    public static string? Path { get; } = Find();

    /// <summary>
    /// True in a gate run, where a missing engine fails the tests instead of skipping them. The build writes its
    /// <c>Strict</c> setting into this assembly: see the project file.
    /// </summary>
    public static bool IsRequired { get; } = typeof(GodotExecutable).Assembly
        .GetCustomAttributes<AssemblyMetadataAttribute>()
        .Any(metadata => metadata.Key == "Strict" && bool.TryParse(metadata.Value, out bool strict) && strict);

    private static string? Find()
    {
        // A configured path is used as it is. If it is wrong the tests fail: it is not replaced by a search.
        string? configured = Environment.GetEnvironmentVariable(EnvironmentVariable);
        if (!string.IsNullOrWhiteSpace(configured))
        {
            return configured;
        }

        string[] extensions = OperatingSystem.IsWindows() ? [".exe"] : [string.Empty];
        string[] folders = (Environment.GetEnvironmentVariable("PATH") ?? string.Empty)
            .Split(System.IO.Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries);
        return folders
            .SelectMany(folder => _names.Select(name => System.IO.Path.Combine(folder, name)))
            .SelectMany(candidate => extensions.Select(extension => candidate + extension))
            .FirstOrDefault(File.Exists);
    }
}
