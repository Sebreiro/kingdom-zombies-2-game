# 0002: Code rules come from standard tools and fix themselves

Date: 2026-12-23. Status: accepted.

## Context

The first KingdomZombies enforced its style with fifteen analyzers written for the project, all as build errors. Several had no automatic fix and some disagreed with the IDE formatter, so a developer formatted code by hand. The analyzers were a project of their own to test and maintain.

## Decision

- Rules are reported by the analyzers of the .NET SDK, Meziantou.Analyzer and the banned API analyzer. Their recommended defaults apply, and [.editorconfig](../../../.editorconfig) holds what this project chooses or tunes. The project writes no analyzers.
- A style rule is enforced only if `dotnet format` or the IDE can apply it.
- The few limits no analyzer offers are tests in [KingdomZombies.Conventions.Tests](../../../tests/KingdomZombies.Conventions.Tests): file length, namespaces, and the ways to switch a rule off.
- Findings are warnings while you work. [Strict mode](../../code/rules.md#strict-mode) turns them into errors in CI and in the gate command.
- NuGet lock files and exact SDK pins are not used. Package versions are fixed in one file and the SDK may move to a newer feature band.

## Consequences

- Every IDE shows the same findings as the build, with quick fixes.
- The Godot editor and the IDE can run unfinished code. The gate still fails on a finding.
- Some rules of the first project are gone: named arguments everywhere, member order, continuation indent, line length as an error.

## Alternatives turned down

- **Bring the custom analyzers over.** They are the manual work this decision removes.
- **Errors in every build.** A missing blank line would stop Play in the Godot editor.
- **No enforcement, review only.** Agents write most of the code, and a rule nobody checks is not kept.
