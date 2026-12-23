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

    /// <summary>
    /// True for the text <c>godot --version</c> prints when the executable is the .NET build of the required
    /// version, for example <c>4.7.2.stable.mono.official.ed1daf0bf</c>. Another version cannot load the game's
    /// assembly, and the standard build cannot run C# at all.
    /// </summary>
    public static bool IsRequiredBuild(string printedVersion)
    {
        return printedVersion.StartsWith(Required + ".", StringComparison.Ordinal)
            && printedVersion.Contains(".mono.", StringComparison.Ordinal);
    }

    private static string ReadRequired()
    {
        string projectFile = Path.Combine(RepositoryPaths.GameProject, "KingdomZombies.Game.csproj");
        string sdk = XDocument.Load(projectFile).Root?.Attribute("Sdk")?.Value ?? string.Empty;
        return sdk.StartsWith(SdkName, StringComparison.Ordinal)
            ? sdk[SdkName.Length..]
            : throw new InvalidOperationException($"{projectFile} does not name a {SdkName} version in its Sdk attribute.");
    }
}
