using System.Collections.Generic;
using System.Linq;
using Shouldly;
using Xunit;

namespace KingdomZombies.Conventions.Tests;

/// <summary>
/// The dependency rules of docs/architecture/layers.md that the compiler cannot state. They read the project files,
/// so a new project is covered without editing a list.
/// </summary>
public sealed class ArchitectureTests
{
    [Fact]
    public void Core_DeclaresNoReferences()
    {
        ProjectFile core = ProjectFile.SourceProjects().Single(project => project.Name == "KingdomZombies.Core");

        core.ProjectReferences.ShouldBeEmpty("Core is the innermost layer: it depends on no other project.");
        core.PackageReferences.ShouldBeEmpty("Core is plain C#: a package would tie the game rules to a library.");
    }

    [Fact]
    public void EngineFreeProjects_DoNotReferenceGodot()
    {
        IReadOnlyList<ProjectFile> projects = ProjectFile.SourceProjects();
        HashSet<string> godotProjects =
        [
            .. projects.Where(project => project.UsesGodot).Select(project => project.Path),
        ];

        foreach (ProjectFile project in projects.Where(project => !project.UsesGodot))
        {
            project.ProjectReferences.Where(godotProjects.Contains).ShouldBeEmpty(
                $"{project.Name} is engine-free: it cannot reference a Godot project.");
            project.PackageReferences.Where(package => package.StartsWith("Godot", System.StringComparison.Ordinal))
                .ShouldBeEmpty($"{project.Name} is engine-free: it cannot use a Godot package.");
        }
    }

    [Fact]
    public void SourceProjects_IncludeExactlyOneGodotProject()
    {
        ProjectFile.SourceProjects().Count(project => project.UsesGodot).ShouldBe(1);
    }
}
