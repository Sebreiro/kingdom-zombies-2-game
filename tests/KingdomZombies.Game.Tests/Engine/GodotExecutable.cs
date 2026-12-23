using System;
using System.IO;
using System.Linq;

namespace KingdomZombies.Game.Tests.Engine;

/// <summary>Finds the Godot .NET editor executable that the engine tests start.</summary>
internal static class GodotExecutable
{
    /// <summary>Holds the full path of the executable. It wins over the search on <c>PATH</c>.</summary>
    public const string EnvironmentVariable = "GODOT";

    public const string MissingMessage =
        "Godot was not found. Set the GODOT environment variable to the Godot .NET executable, "
        + "or put it on PATH as godot, godot4 or godot-4. See docs/testing/engine-tests.md.";

    private static readonly string[] _names = ["godot", "godot4", "godot-4"];

    /// <summary>The executable, or null when this machine has none.</summary>
    public static string? Path { get; } = Find();

    /// <summary>True in CI, where a missing engine fails the tests instead of skipping them.</summary>
    public static bool IsRequired { get; } =
        string.Equals(Environment.GetEnvironmentVariable("CI"), "true", StringComparison.OrdinalIgnoreCase);

    private static string? Find()
    {
        string? configured = Environment.GetEnvironmentVariable(EnvironmentVariable);
        if (!string.IsNullOrWhiteSpace(configured))
        {
            return File.Exists(configured) ? configured : null;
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
