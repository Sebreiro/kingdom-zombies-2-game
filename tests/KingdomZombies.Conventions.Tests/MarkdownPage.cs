using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using KingdomZombies.Testing;

namespace KingdomZombies.Conventions.Tests;

/// <summary>One Markdown file of the repository and the local files it links to.</summary>
internal sealed partial class MarkdownPage
{
    private readonly string _text;

    public MarkdownPage(string path)
    {
        Path = path;
        _text = File.ReadAllText(path);
    }

    public string Path { get; }

    public string RelativePath => RepositoryPaths.Relative(Path);

    public int Characters => _text.Length;

    /// <summary>True for a page whose job is to route the reader: the agent guide and every docs index.</summary>
    public bool IsIndex =>
        RelativePath == "AGENTS.md"
        || (RelativePath.StartsWith("docs/", StringComparison.Ordinal)
            && System.IO.Path.GetFileName(Path) == "README.md");

    /// <summary>The absolute paths of the local files and folders this page links to. Web links are left out.</summary>
    public IReadOnlyList<string> LinkedPaths =>
    [
        .. LinkPattern().Matches(CodePattern().Replace(_text, string.Empty))
            .Select(match => match.Groups["target"].Value)
            .Where(target => !target.Contains("://", StringComparison.Ordinal))
            .Where(target => !target.StartsWith("mailto:", StringComparison.Ordinal))
            .Select(target => target.Split('#')[0])
            .Where(target => target.Length > 0)
            .Select(Resolve),
    ];

    /// <summary>Loads every authored Markdown page of the repository.</summary>
    public static IReadOnlyList<MarkdownPage> All()
    {
        return [.. RepositoryFiles.WithExtension(".md").Select(path => new MarkdownPage(path))];
    }

    private string Resolve(string target)
    {
        string decoded = Uri.UnescapeDataString(target);
        return decoded.StartsWith('/')
            ? System.IO.Path.GetFullPath(decoded.TrimStart('/'), RepositoryPaths.Root)
            : System.IO.Path.GetFullPath(decoded, System.IO.Path.GetDirectoryName(Path)!);
    }

    // [text](target) and [text](target "title").
    [GeneratedRegex(@"\[[^\]]*\]\((?<target>[^)\s]+)(\s+""[^""]*"")?\)", RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex LinkPattern();

    // Fenced code blocks and inline code are examples, not links.
    [GeneratedRegex(@"```.*?```|`[^`\n]*`", RegexOptions.Singleline | RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex CodePattern();
}
