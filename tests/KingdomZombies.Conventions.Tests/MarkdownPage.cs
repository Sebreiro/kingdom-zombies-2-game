using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using KingdomZombies.Testing;
using Markdig;
using Markdig.Extensions.AutoIdentifiers;
using Markdig.Renderers.Html;
using Markdig.Syntax;
using Markdig.Syntax.Inlines;

namespace KingdomZombies.Conventions.Tests;

/// <summary>
/// One Markdown file of the repository: the local files it links to and the anchors it offers. Markdig reads the
/// page, so code blocks, comments and every link form are told apart as a Markdown renderer tells them apart.
/// </summary>
internal sealed partial class MarkdownPage
{
    // The page is read as GitHub shows it: with tables and footnotes, and with GitHub's heading anchors, which
    // get a number when a title repeats.
    private static readonly MarkdownPipeline _pipeline = new MarkdownPipelineBuilder()
        .UseAutoIdentifiers(AutoIdentifierOptions.GitHub)
        .UsePipeTables()
        .UseFootnotes()
        .Build();

    private readonly MarkdownDocument _document;

    public MarkdownPage(string path)
        : this(path: path, text: File.ReadAllText(path))
    {
    }

    /// <summary>Reads a page from its text. The path says where its relative links start.</summary>
    public MarkdownPage(string path, string text)
    {
        Path = path;
        Characters = text.Length;
        _document = Markdown.Parse(text, _pipeline);
    }

    public string Path { get; }

    public string RelativePath => RepositoryPaths.Relative(Path);

    public string FileName => System.IO.Path.GetFileName(Path);

    public int Characters { get; }

    /// <summary>True for a page whose job is to route the reader: the agent guide and every docs index.</summary>
    public bool IsIndex =>
        RelativePath == "AGENTS.md"
        || (RelativePath.StartsWith("docs/", StringComparison.Ordinal) && FileName == "README.md");

    /// <summary>The links and images that point to local files and folders. Web links are left out.</summary>
    public IReadOnlyList<MarkdownLink> Links =>
    [
        .. _document.Descendants<LinkInline>().Select(link => link.Url)
            .Concat(_document.Descendants<LinkReferenceDefinition>().Select(definition => definition.Url))
            .Concat(HtmlMatches(HtmlTargetPattern()).Select(match => match.Groups["target"].Value))
            .OfType<string>()
            .Where(target => target.Length > 0)
            .Where(target => !target.Contains("://", StringComparison.Ordinal))
            .Where(target => !target.StartsWith("mailto:", StringComparison.Ordinal))
            .Select(ToLink),
    ];

    /// <summary>The anchors a link can name after <c>#</c>: one per heading, and every HTML id.</summary>
    public IReadOnlySet<string> Anchors =>
        _document.Descendants<HeadingBlock>().Select(heading => heading.GetAttributes().Id)
            .Concat(HtmlMatches(HtmlIdPattern()).Select(match => match.Groups["id"].Value))
            .OfType<string>()
            .ToHashSet(StringComparer.Ordinal);

    /// <summary>
    /// Reference links such as <c>[text][label]</c> whose label has no <c>[label]: target</c> line. Markdown shows
    /// them as plain text, so they are found in the text that is left over.
    /// </summary>
    public IReadOnlyList<string> UndefinedReferences =>
    [
        .. _document.Descendants<LeafBlock>()
            .SelectMany(block => PlainTextRuns(block.Inline))
            .SelectMany(text => UndefinedReferencePattern().Matches(text))
            .Select(match => match.Value),
    ];

    /// <summary>Loads every authored Markdown page of the repository.</summary>
    public static IReadOnlyList<MarkdownPage> All()
    {
        return [.. RepositoryFiles.WithExtension(".md").Select(path => new MarkdownPage(path))];
    }

    public bool LinksTo(string path)
    {
        return Links.Any(link => string.Equals(link.Path, path, StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>
    /// Joins neighbouring pieces of plain text. Markdig splits text at every bracket and keeps a bracket that opened
    /// no link as a delimiter with the following text inside it, so the pieces are read in document order.
    /// </summary>
    private static IEnumerable<string> PlainTextRuns(ContainerInline? inlines)
    {
        StringBuilder run = new();
        foreach (Inline inline in inlines?.Descendants<Inline>() ?? [])
        {
            string? text = inline switch
            {
                LiteralInline literal => literal.Content.ToString(),
                DelimiterInline delimiter => delimiter.ToLiteral(),
                _ => null,
            };
            if (text is not null)
            {
                run.Append(text);
            }
            else if (run.Length > 0)
            {
                yield return run.ToString();
                run.Clear();
            }
        }

        if (run.Length > 0)
        {
            yield return run.ToString();
        }
    }

    private IEnumerable<Match> HtmlMatches(Regex pattern)
    {
        return HtmlFragments().SelectMany(html => pattern.Matches(html));
    }

    /// <summary>The raw HTML of the page, without HTML comments.</summary>
    private IEnumerable<string> HtmlFragments()
    {
        IEnumerable<string> blocks = _document.Descendants<HtmlBlock>()
            .Where(block => block.Type != HtmlBlockType.Comment)
            .Select(block => block.Lines.ToString());
        IEnumerable<string> tags = _document.Descendants<HtmlInline>()
            .Select(inline => inline.Tag)
            .Where(tag => !tag.StartsWith("<!--", StringComparison.Ordinal));
        return blocks.Concat(tags);
    }

    private MarkdownLink ToLink(string target)
    {
        string[] parts = Uri.UnescapeDataString(target).Split('#', count: 2);
        string anchor = parts.Length > 1 ? parts[1] : string.Empty;
        string file = parts[0].Split('?', count: 2)[0];
        if (file.Length == 0)
        {
            return new MarkdownLink(Path: Path, Anchor: anchor);
        }

        string path = file.StartsWith('/')
            ? System.IO.Path.GetFullPath(file.TrimStart('/'), RepositoryPaths.Root)
            : System.IO.Path.GetFullPath(file, System.IO.Path.GetDirectoryName(Path)!);
        return new MarkdownLink(Path: path, Anchor: anchor);
    }

    [GeneratedRegex(
        @"\s(href|src)\s*=\s*(""(?<target>[^""]*)""|'(?<target>[^']*)')",
        RegexOptions.ExplicitCapture,
        matchTimeoutMilliseconds: 1000)]
    private static partial Regex HtmlTargetPattern();

    [GeneratedRegex(
        @"\s(id|name)\s*=\s*(""(?<id>[^""]*)""|'(?<id>[^']*)')",
        RegexOptions.ExplicitCapture,
        matchTimeoutMilliseconds: 1000)]
    private static partial Regex HtmlIdPattern();

    [GeneratedRegex(@"\[[^\[\]]+\]\[[^\[\]]*\]", RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex UndefinedReferencePattern();
}
