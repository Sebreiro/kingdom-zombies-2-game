using System;
using System.IO;
using System.Xml.Linq;
using KingdomZombies.Testing;

namespace KingdomZombies.Game.Tests.Engine;

/// <summary>The Godot version the game is built for, and the check that the Godot in use is that version.</summary>
internal static class GodotVersion
{
    private const string SdkName = "Godot.NET.Sdk/";

    /// <summary>The <c>Godot.NET.Sdk</c> version in the game project file, for example <c>4.7.2</c>.</summary>
    public static string Required { get; } = ReadRequired();

    /// <summary>True when the text <c>godot --version</c> prints names the .NET build the game project needs.</summary>
    public static bool IsRequiredBuild(string printedVersion)
    {
        return IsDotNetBuildOf(sdkVersion: Required, printedVersion: printedVersion);
    }

    /// <summary>
    /// True when the printed version, for example <c>4.7.2.stable.mono.official.ed1daf0bf</c>, is the .NET build of
    /// the Godot release that belongs to the SDK version. Another release cannot load the game's assembly, and the
    /// standard build cannot run C# at all.
    /// </summary>
    public static bool IsDotNetBuildOf(string sdkVersion, string printedVersion)
    {
        // The first release of a minor version has no patch number in Godot: SDK 4.8.0 belongs to Godot 4.8.
        string release = sdkVersion.EndsWith(".0", StringComparison.Ordinal) ? sdkVersion[..^2] : sdkVersion;
        return printedVersion.StartsWith(release + ".stable.", StringComparison.Ordinal)
            && printedVersion.Contains(".mono.", StringComparison.Ordinal);
    }

    private static string ReadRequired()
    {
        string projectFile = Path.Combine(RepositoryPaths.GameProject, "KingdomZombies.Game.csproj");
        string sdk = XDocument.Load(projectFile).Root?.Attribute("Sdk")?.Value ?? string.Empty;
        return sdk.StartsWith(SdkName, StringComparison.Ordinal)
            ? sdk[SdkName.Length..]
            : throw new InvalidOperationException(
                $"{projectFile} does not name a {SdkName} version in its Sdk attribute.");
    }
}
