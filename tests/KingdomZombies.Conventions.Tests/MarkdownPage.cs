using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using KingdomZombies.Testing;

namespace KingdomZombies.Conventions.Tests;

/// <summary>One Markdown file of the repository: the local files it links to and the anchors it offers.</summary>
internal sealed partial class MarkdownPage
{
    private readonly string _text;

    public MarkdownPage(string path)
    {
        Path = path;
        _text = FencePattern().Replace(File.ReadAllText(path), string.Empty);
    }

    public string Path { get; }

    public string RelativePath => RepositoryPaths.Relative(Path);

    public string FileName => System.IO.Path.GetFileName(Path);

    public int Characters => File.ReadAllText(Path).Length;

    /// <summary>True for a page whose job is to route the reader: the agent guide and every docs index.</summary>
    public bool IsIndex =>
        RelativePath == "AGENTS.md" || (RelativePath.StartsWith("docs/", StringComparison.Ordinal) && FileName == "README.md");

    /// <summary>The links to local files and folders. Web links are left out.</summary>
    public IReadOnlyList<MarkdownLink> Links =>
    [
        .. LinkPattern().Matches(InlineCodePattern().Replace(_text, string.Empty))
            .Select(match => match.Groups["target"].Value)
            .Where(target => !target.Contains("://", StringComparison.Ordinal))
            .Where(target => !target.StartsWith("mailto:", StringComparison.Ordinal))
            .Select(ToLink),
    ];

    /// <summary>The anchors a link can name after <c>#</c>: one per heading, as GitHub builds it, and every id.</summary>
    public IReadOnlySet<string> Anchors =>
        HeadingPattern().Matches(_text).Select(match => Slug(match.Groups["title"].Value))
            .Concat(IdPattern().Matches(_text).Select(match => match.Groups["id"].Value))
            .ToHashSet(StringComparer.Ordinal);

    /// <summary>Loads every authored Markdown page of the repository.</summary>
    public static IReadOnlyList<MarkdownPage> All()
    {
        return [.. RepositoryFiles.WithExtension(".md").Select(path => new MarkdownPage(path))];
    }

    public bool LinksTo(string path)
    {
        return Links.Any(link => string.Equals(link.Path, path, StringComparison.OrdinalIgnoreCase));
    }

    private static string Slug(string title)
    {
        string text = InlineLinkPattern().Replace(title, "${text}").Trim().ToLowerInvariant();
        return string.Concat(text.Where(c => char.IsLetterOrDigit(c) || c is ' ' or '-' or '_')).Replace(' ', '-');
    }

    private MarkdownLink ToLink(string target)
    {
        string[] parts = Uri.UnescapeDataString(target).Split('#', count: 2);
        string anchor = parts.Length > 1 ? parts[1] : string.Empty;
        if (parts[0].Length == 0)
        {
            return new MarkdownLink(Path: Path, Anchor: anchor);
        }

        string path = parts[0].StartsWith('/')
            ? System.IO.Path.GetFullPath(parts[0].TrimStart('/'), RepositoryPaths.Root)
            : System.IO.Path.GetFullPath(parts[0], System.IO.Path.GetDirectoryName(Path)!);
        return new MarkdownLink(Path: path, Anchor: anchor);
    }

    // The target of [text](target), [text](<target>), a reference definition "[label]: target" and href="target".
    [GeneratedRegex(
        @"\]\(\s*(<(?<target>[^>]+)>|(?<target>[^)\s]+))|^[ ]{0,3}\[[^\]]+\]:\s*<?(?<target>[^\s>]+)|href\s*=\s*""(?<target>[^""]+)""",
        RegexOptions.Multiline | RegexOptions.ExplicitCapture,
        matchTimeoutMilliseconds: 1000)]
    private static partial Regex LinkPattern();

    [GeneratedRegex(@"\[(?<text>[^\]]*)\]\([^)]*\)", RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex InlineLinkPattern();

    [GeneratedRegex(
        @"^#{1,6}[ \t]+(?<title>.+?)[ \t]*$",
        RegexOptions.Multiline | RegexOptions.ExplicitCapture,
        matchTimeoutMilliseconds: 1000)]
    private static partial Regex HeadingPattern();

    [GeneratedRegex(@"\sid\s*=\s*""(?<id>[^""]+)""", RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex IdPattern();

    // Fenced code blocks and inline code are examples: a link or a heading inside them does not count.
    [GeneratedRegex(
        @"^```.*?^```[ \t]*$",
        RegexOptions.Multiline | RegexOptions.Singleline | RegexOptions.ExplicitCapture,
        matchTimeoutMilliseconds: 1000)]
    private static partial Regex FencePattern();

    [GeneratedRegex(@"`[^`\n]*`", RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex InlineCodePattern();
}
