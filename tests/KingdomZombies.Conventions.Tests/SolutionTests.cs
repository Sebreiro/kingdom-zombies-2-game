using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using KingdomZombies.Testing;
using Shouldly;
using Xunit;

namespace KingdomZombies.Conventions.Tests;

/// <summary>
/// The gate is <c>dotnet test</c> in the root folder. It finds a project only through the solution, and it compiles
/// only the test projects and what they reference. These tests keep every project file in the checkout inside both
/// limits, so that no code escapes the gate.
/// </summary>
public sealed class SolutionTests
{
    [Fact]
    public void Projects_AreListedInTheSolution()
    {
        HashSet<string> listed =
        [
            .. XDocument.Load(RepositoryPaths.Solution).Descendants("Project")
                .Select(project => project.Attribute("Path")?.Value)
                .OfType<string>()
                .Select(path => path.Replace('\\', '/')),
        ];

        IEnumerable<string> unlisted = ProjectFile.All()
            .Select(project => project.RelativePath)
            .Where(path => !listed.Contains(path));

        unlisted.ShouldBeEmpty("Add the project to the solution: dotnet sln add <project folder>");
    }

    [Fact]
    public void Projects_AreCompiledByATestProject()
    {
        var projects = ProjectFile.All().ToDictionary(project => project.Path, StringComparer.Ordinal);
        HashSet<string> compiled = new(StringComparer.Ordinal);
        Queue<string> queue = new(
            projects.Values.Where(project => project.IsTestProject).Select(project => project.Path));
        while (queue.TryDequeue(out string? path))
        {
            if (projects.TryGetValue(path, out ProjectFile? project) && compiled.Add(path))
            {
                foreach (string reference in project.ProjectReferences)
                {
                    queue.Enqueue(reference);
                }
            }
        }

        IEnumerable<string> skipped = projects.Values
            .Where(project => !compiled.Contains(project.Path))
            .Select(project => project.RelativePath);

        skipped.ShouldBeEmpty(
            "dotnet test compiles the test projects and what they reference. "
            + "Add a test project that references this project: docs/architecture/solution.md#add-a-test-project");
    }

    [Fact]
    public void TestProjects_LiveInTheTestsFolder()
    {
        string testsFolder = Path.Combine(RepositoryPaths.Root, "tests") + Path.DirectorySeparatorChar;

        IEnumerable<string> misplaced = ProjectFile.All()
            .Where(project => project.IsTestProject && !project.Path.StartsWith(testsFolder, StringComparison.Ordinal))
            .Select(project => project.RelativePath);

        misplaced.ShouldBeEmpty("Only a project in tests/ gets the test packages and is run by dotnet test.");
    }
}
