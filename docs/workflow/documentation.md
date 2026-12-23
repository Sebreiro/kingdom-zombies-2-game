# Documentation

The documentation is a tree. A reader starts at the top and opens only the branch the task needs, so a task costs a few short pages instead of everything.

```text
CLAUDE.md            loads AGENTS.md for Claude Code
AGENTS.md            rules for every task, and the index of the areas
  docs/<area>/README.md    index of one area: need -> page
    docs/<area>/<page>.md  one topic
  src/<project>/README.md  what belongs in one project
```

## Rules

1. **One topic per page.** If a page answers two unrelated questions, split it.
2. **Every page is linked from the index of its folder.** A new folder gets a `README.md` index, linked from the index one level up. An index directly below `docs/` is linked from `AGENTS.md`.
3. **Pages stay small.** An index fits on about one screen and a page on about three. The exact budgets are constants in [DocumentationTests](../../tests/KingdomZombies.Conventions.Tests/DocumentationTests.cs). Over budget means split the page, not raise the budget.
4. **Describe the project as it is now.** No dated amendments, no status notes, no "previously". The reason for a choice goes in a [decision page](../architecture/decisions/README.md); the history is in Git.
5. **Say a thing once.** A value that a tool reads lives in the tool's file. The page links to that file and explains why and what to do. It does not copy the value.
6. **Write an index row as the reader's need**, then the link: "How to fix a finding" and not "rules.md".
7. **Write plainly.** Short sentences, common words, a concrete example where it helps. Link text names the target.

## Where a new page goes

| You are writing | Put it in |
| --- | --- |
| What the game is and how it plays: design, features, balance | A new area `docs/game/` with its own `README.md` index and a row in [AGENTS.md](../../AGENTS.md) |
| Why the project is built a certain way | A [decision page](../architecture/decisions/README.md#add-a-decision) |
| What belongs in one project | That project's `README.md` |
| How code is structured or split | [Architecture](../architecture/README.md) |
| A rule for code, or how to follow one | [Code](../code/README.md) |
| How to test something | [Testing](../testing/README.md) |
| How to set up, check, branch or document | [Workflow](README.md) |

Before you add a page, ask whether a comment in the config file or the code would serve better. A comment sits where the reader already is.

## What the tests check

`dotnet test` fails when:

- a link or an image in a Markdown file points to a file that does not exist under exactly that name, capital letters included, or to a heading the target page does not have
- a reference link such as `[text][label]` has no definition
- a page in `docs/` is not linked from the `README.md` of its folder, or an index is not linked from the index one level up
- a Markdown page anywhere else cannot be reached from `AGENTS.md` by following links
- a page is larger than its budget
- `CLAUDE.md` no longer loads `AGENTS.md`
- a project in `src/` has no `README.md`

The tests cannot tell whether a page is true. When your change makes a page wrong, fix the page in the same pull request.
