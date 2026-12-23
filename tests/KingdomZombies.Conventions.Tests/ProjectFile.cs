using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using KingdomZombies.Testing;

namespace KingdomZombies.Conventions.Tests;

/// <summary>The parts of a .csproj file the architecture rules read.</summary>
internal sealed class ProjectFile
{
    private readonly XDocument _document;

    public ProjectFile(string path)
    {
        Path = path;
        _document = XDocument.Load(path);
    }

    public string Path { get; }

    public string Name => System.IO.Path.GetFileNameWithoutExtension(Path);

    /// <summary>True for a project built with the Godot SDK: only such a project may use the engine.</summary>
    public bool UsesGodot => Sdk.StartsWith("Godot.NET.Sdk", StringComparison.Ordinal);

    /// <summary>The absolute paths of the projects this project references.</summary>
    public IReadOnlyList<string> ProjectReferences =>
    [
        .. Includes("ProjectReference")
            .Select(include => include.Replace('\\', '/'))
            .Select(include => System.IO.Path.GetFullPath(include, System.IO.Path.GetDirectoryName(Path)!)),
    ];

    public IReadOnlyList<string> PackageReferences => [.. Includes("PackageReference")];

    private string Sdk => _document.Root?.Attribute("Sdk")?.Value ?? string.Empty;

    /// <summary>Loads every project below <c>src/</c>.</summary>
    public static IReadOnlyList<ProjectFile> SourceProjects()
    {
        return [.. RepositoryFiles.WithExtension(".csproj", folder: "src").Select(path => new ProjectFile(path))];
    }

    private IEnumerable<string> Includes(string element)
    {
        return _document.Descendants(element)
            .Select(reference => reference.Attribute("Include")?.Value)
            .OfType<string>();
    }
}
