using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using KingdomZombies.Testing;
using Shouldly;
using Xunit;

namespace KingdomZombies.Conventions.Tests;

/// <summary>
/// Keeps the documentation a tree an agent can walk from AGENTS.md: every link works, every page is linked from its
/// index, and pages stay small enough to read whole. docs/workflow/documentation.md explains the rules.
/// </summary>
public sealed class DocumentationTests
{
    private const string AgentGuide = "AGENTS.md";
    private const string ClaudeGuide = "CLAUDE.md";
    private const string IndexFile = "README.md";

    // About 4 characters make one token: an index costs at most ~1,000 tokens, any other page ~2,000.
    private const int IndexCharacterBudget = 4_000;
    private const int PageCharacterBudget = 8_000;

    private static readonly string _docsFolder = Path.Combine(RepositoryPaths.Root, "docs");

    [Fact]
    public void ClaudeGuide_ImportsAgentGuide()
    {
        string text = File.ReadAllText(Path.Combine(RepositoryPaths.Root, ClaudeGuide));

        text.ShouldContain("@" + AgentGuide);
    }

    [Fact]
    public void Links_PointToExistingFilesAndHeadings()
    {
        var pages = MarkdownPage.All().ToDictionary(page => page.Path, StringComparer.OrdinalIgnoreCase);

        IEnumerable<string> broken =
            from page in pages.Values
            from link in page.Links
            let problem = Problem(link, pages)
            where problem is not null
            select $"{page.RelativePath} -> {RepositoryPaths.Relative(link.Path)}: {problem}";
        IEnumerable<string> undefined =
            from page in pages.Values
            from reference in page.UndefinedReferences
            select $"{page.RelativePath}: the reference link {reference} has no definition";

        broken.Concat(undefined).ShouldBeEmpty();
    }

    [Fact]
    public void Pages_AreReachableFromAgentGuide()
    {
        var pages = MarkdownPage.All().ToDictionary(page => page.Path, StringComparer.OrdinalIgnoreCase);
        HashSet<string> reached = new(StringComparer.OrdinalIgnoreCase);
        Queue<string> queue = new([Path.Combine(RepositoryPaths.Root, AgentGuide)]);
        while (queue.TryDequeue(out string? path))
        {
            if (pages.TryGetValue(path, out MarkdownPage? page) && reached.Add(path))
            {
                foreach (MarkdownLink link in page.Links)
                {
                    queue.Enqueue(link.Path);
                }
            }
        }

        IEnumerable<string> orphans = pages.Values
            .Where(page => !reached.Contains(page.Path) && page.RelativePath != ClaudeGuide)
            .Select(page => page.RelativePath);

        orphans.ShouldBeEmpty("Link each page from the index of its folder, so a reader can find it.");
    }

    [Fact]
    public void DocsPages_AreLinkedFromTheirIndex()
    {
        var pages = MarkdownPage.All().ToDictionary(page => page.Path, StringComparer.OrdinalIgnoreCase);

        IEnumerable<string> unlisted =
            from page in pages.Values
            where page.RelativePath.StartsWith("docs/", StringComparison.Ordinal)
            let index = IndexOf(page)
            where !pages.TryGetValue(index, out MarkdownPage? indexPage) || !indexPage.LinksTo(page.Path)
            select $"{page.RelativePath} is not linked from {RepositoryPaths.Relative(index)}";

        unlisted.ShouldBeEmpty(
            "A page is listed in the README.md of its folder; an index is listed in the index one level up.");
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
            .Select(project => Path.Combine(Path.GetDirectoryName(project.Path)!, IndexFile))
            .Where(readme => !RepositoryFiles.Exists(readme))
            .Select(RepositoryPaths.Relative);

        missing.ShouldBeEmpty("Each source project explains what belongs in it in its own README.md.");
    }

    private static string? Problem(MarkdownLink link, Dictionary<string, MarkdownPage> pages)
    {
        if (!RepositoryFiles.Exists(link.Path))
        {
            return "no file or folder has this name, spelled with these capital and small letters";
        }

        bool isMissingHeading = link.Anchor.Length > 0
            && pages.TryGetValue(link.Path, out MarkdownPage? target)
            && !target.Anchors.Contains(link.Anchor);
        return isMissingHeading ? $"no heading gives the anchor #{link.Anchor}" : null;
    }

    /// <summary>
    /// Returns the page that must list the given docs page: the README.md of its folder, or for an index the
    /// README.md one folder up. The agent guide lists the indexes directly below docs/.
    /// </summary>
    private static string IndexOf(MarkdownPage page)
    {
        string folder = Path.GetDirectoryName(page.Path)!;
        if (page.FileName != IndexFile)
        {
            return Path.Combine(folder, IndexFile);
        }

        string parent = Path.GetDirectoryName(folder)!;
        return string.Equals(parent, _docsFolder, StringComparison.OrdinalIgnoreCase)
            ? Path.Combine(RepositoryPaths.Root, AgentGuide)
            : Path.Combine(parent, IndexFile);
    }
}
