namespace KingdomZombies.Conventions.Tests;

/// <summary>A link to a local file: the absolute path it points to and the heading anchor after <c>#</c>.</summary>
internal sealed record MarkdownLink(string Path, string Anchor);
