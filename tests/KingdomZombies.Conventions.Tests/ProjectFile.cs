using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using KingdomZombies.Testing;

namespace KingdomZombies.Conventions.Tests;

/// <summary>The parts of a .csproj file the convention tests read.</summary>
internal sealed class ProjectFile
{
    private readonly XDocument _document;

    public ProjectFile(string path)
    {
        Path = path;
        _document = XDocument.Load(path);
    }

    public string Path { get; }

    public string RelativePath => RepositoryPaths.Relative(Path);

    public string Name => System.IO.Path.GetFileNameWithoutExtension(Path);

    /// <summary>True for a project that <c>dotnet test</c> runs. tests/Directory.Build.props uses the same rule.</summary>
    public bool IsTestProject => Name.EndsWith(".Tests", StringComparison.Ordinal);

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

    /// <summary>The names of the properties the file sets, such as <c>OutputType</c>.</summary>
    public IReadOnlyList<string> Properties =>
    [
        .. _document.Descendants("PropertyGroup").Elements().Select(property => property.Name.LocalName),
    ];

    private string Sdk => _document.Root?.Attribute("Sdk")?.Value ?? string.Empty;

    /// <summary>Loads every project file in the checkout.</summary>
    public static IReadOnlyList<ProjectFile> All()
    {
        return [.. RepositoryFiles.WithExtension(".csproj").Select(path => new ProjectFile(path))];
    }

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
