using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using KingdomZombies.Testing;
using Shouldly;
using Xunit;

namespace KingdomZombies.Conventions.Tests;

/// <summary>
/// Keeps the documentation a tree an agent can walk from AGENTS.md: every link works, every page is linked, and
/// pages stay small enough to read whole. docs/workflow/documentation.md explains the rules.
/// </summary>
public sealed class DocumentationTests
{
    private const string AgentGuide = "AGENTS.md";
    private const string ClaudeGuide = "CLAUDE.md";

    // About 4 characters make one token: an index costs at most ~1,250 tokens, any other page ~3,000.
    private const int IndexCharacterBudget = 5_000;
    private const int PageCharacterBudget = 12_000;

    [Fact]
    public void ClaudeGuide_ImportsAgentGuide()
    {
        string text = File.ReadAllText(Path.Combine(RepositoryPaths.Root, ClaudeGuide));

        text.ShouldContain("@" + AgentGuide);
    }

    [Fact]
    public void Links_PointToExistingFiles()
    {
        IEnumerable<string> broken =
            from page in MarkdownPage.All()
            from target in page.LinkedPaths
            where !File.Exists(target) && !Directory.Exists(target)
            select $"{page.RelativePath} -> {RepositoryPaths.Relative(target)}";

        broken.ShouldBeEmpty();
    }

    [Fact]
    public void Pages_AreReachableFromAgentGuide()
    {
        var pages = MarkdownPage.All()
            .ToDictionary(page => page.Path, StringComparer.OrdinalIgnoreCase);
        HashSet<string> reached = new(StringComparer.OrdinalIgnoreCase);
        Queue<string> queue = new([Path.Combine(RepositoryPaths.Root, AgentGuide)]);
        while (queue.TryDequeue(out string? path))
        {
            if (pages.TryGetValue(path, out MarkdownPage? page) && reached.Add(path))
            {
                foreach (string target in page.LinkedPaths)
                {
                    queue.Enqueue(target);
                }
            }
        }

        IEnumerable<string> orphans = pages.Values
            .Where(page => !reached.Contains(page.Path) && page.RelativePath != ClaudeGuide)
            .Select(page => page.RelativePath);

        orphans.ShouldBeEmpty("Link each page from the index of its folder, so a reader can find it.");
    }

    [Fact]
    public void Pages_StayWithinCharacterBudget()
    {
        IEnumerable<string> oversized =
            from page in MarkdownPage.All()
            let budget = page.IsIndex ? IndexCharacterBudget : PageCharacterBudget
            where page.Characters > budget
            select $"{page.RelativePath}: {page.Characters} characters, budget {budget}";

        oversized.ShouldBeEmpty("Split the page by topic and link the parts from an index.");
    }

    [Fact]
    public void SourceProjects_HaveReadme()
    {
        IEnumerable<string> missing = ProjectFile.SourceProjects()
            .Select(project => Path.Combine(Path.GetDirectoryName(project.Path)!, "README.md"))
            .Where(readme => !File.Exists(readme))
            .Select(RepositoryPaths.Relative);

        missing.ShouldBeEmpty("Each source project explains what belongs in it in its own README.md.");
    }
}
