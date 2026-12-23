using System;
using System.IO;
using System.Linq;
using KingdomZombies.Testing;
using Shouldly;
using Xunit;

namespace KingdomZombies.Conventions.Tests;

/// <summary>
/// The documentation tests are only as good as the page reader. These tests pin what it finds on a page, so a new
/// version of the Markdown library cannot change that unseen.
/// </summary>
public sealed class MarkdownPageTests
{
    private static readonly string _pagePath = Path.Combine(RepositoryPaths.Root, "docs", "sample", "page.md");

    [Fact]
    public void Links_EveryLinkForm_AreFound()
    {
        MarkdownPage page = Page(
            """
            An [inline](a.md) link, an [angle](<b c.md>) link, a [reference][label] link and an ![image](d.png).

            | Table |
            | --- |
            | [cell](e.md?plain=1#part) |

            <a href='f.md'>single quotes</a> and <img src="g.png">

            [label]: h.md
            """);

        // The reference link is found twice, where it is used and where it is defined.
        page.Links.Select(link => RepositoryPaths.Relative(link.Path)).Distinct(StringComparer.Ordinal).ShouldBe(
            [
                "docs/sample/a.md",
                "docs/sample/b c.md",
                "docs/sample/h.md",
                "docs/sample/d.png",
                "docs/sample/e.md",
                "docs/sample/f.md",
                "docs/sample/g.png",
            ],
            ignoreOrder: true);
        page.Links.Single(link => link.Path.EndsWith("e.md", StringComparison.Ordinal)).Anchor.ShouldBe("part");
    }

    [Fact]
    public void Links_InCodeCommentsAndFootnotes_AreIgnored()
    {
        MarkdownPage page = Page(
            """
            Inline code `[code](a.md)` and a footnote[^1] and a web link to <https://example.com>.

            1. A fence inside a list:

               ```sh
               [fenced](b.md)
               ```

            ~~~
            [tilde](c.md)
            ~~~

            <!-- [comment](d.md) -->

            [^1]: A note.
            """);

        page.Links.ShouldBeEmpty();
        page.UndefinedReferences.ShouldBeEmpty();
    }

    [Fact]
    public void Anchors_Headings_FollowGitHubRules()
    {
        MarkdownPage page = Page(
            """
            # Fix a `finding` now

            ## Title ##

            ## Title

            Setext heading
            --------------

            <a id="custom"></a>
            """);

        page.Anchors.ShouldBe(["fix-a-finding-now", "title", "title-1", "setext-heading", "custom"], ignoreOrder: true);
    }

    [Fact]
    public void UndefinedReferences_LabelWithoutDefinition_IsReported()
    {
        MarkdownPage page = Page(
            """
            A [defined][label] link and an [undefined][missing] link.

            [label]: a.md
            """);

        page.UndefinedReferences.ShouldBe(["[undefined][missing]"]);
    }

    private static MarkdownPage Page(string text)
    {
        return new MarkdownPage(path: _pagePath, text: text);
    }
}
