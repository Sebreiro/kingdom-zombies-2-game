# 0004: Documentation is a small tree with budgets

Date: 2026-12-23. Status: accepted.

## Context

An AI agent reads documentation into a limited context. In the first KingdomZombies the entry page was short, and the pages behind it grew long: dated amendments, status notes and history sat next to the current rules, and one page restated what another page or a config file already said. An agent had to read a lot to find a little, and the copies drifted apart.

## Decision

- `CLAUDE.md` loads `AGENTS.md`. `AGENTS.md` holds the rules for every task and an index. Each documentation folder has a `README.md` index. Pages hang off an index.
- A page covers one topic and describes the project as it is now. History goes into decision pages and Git.
- A rule is stated once, where the tool reads it. A page links to that file and explains why and how to act.
- Tests in [DocumentationTests](../../../tests/KingdomZombies.Conventions.Tests/DocumentationTests.cs) keep the tree whole: every link resolves, every page is listed in the index of its folder and reachable from `AGENTS.md`, and every page stays within a size budget.

The [documentation page](../../workflow/documentation.md) has the working rules.

## Consequences

- An agent loads the entry page, one index and one or two pages for a task.
- A page that outgrows its budget is split, and a new page cannot be forgotten in the index. The gate fails otherwise.
- Writing documentation costs a little more thought: where does this belong, and is it already said elsewhere?

## Alternatives turned down

- **One large guide.** Every task pays for every topic.
- **Rules without tests.** Links break and pages grow unnoticed.
