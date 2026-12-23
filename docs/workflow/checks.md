# Checks

## The gate

Before you push, and before you say work is done, run from the repository root:

```sh
dotnet format
dotnet test -p:Strict=true
```

- `dotnet format` rewrites the files to follow the style rules. Look at what it changed.
- `dotnet test -p:Strict=true` builds with warnings as errors and runs every test: unit tests, the Godot boot test and the conventions tests for architecture and documentation.

Both pass, or the work is not done. Report a failure as it is; do not weaken the check. [Code rules](../code/rules.md#fix-a-finding) says how to fix a finding.

Read the summary of the test run: `skipped` must be 0. A skipped engine test means Godot was not found, so the engine was not tested. Say so when you report the result.

`dotnet test` compiles the test projects and the projects they reference, and nothing else. [SolutionTests](../../tests/KingdomZombies.Conventions.Tests/SolutionTests.cs) fail when a project is missing from the solution or no test project references it, so the gate covers every project.

## Everyday commands

| Goal | Command |
| --- | --- |
| Build as the IDE does, findings are warnings | `dotnet build` |
| Run every test | `dotnet test` |
| Run one project, class or test | See [writing tests](../testing/writing-tests.md#run-tests) |
| Check formatting without changing files | `dotnet format --verify-no-changes` |
| Start the game from a terminal | `dotnet build`, then `godot --path src/KingdomZombies.Game` |

Godot started from a terminal runs the last build and does not compile, so build first. Use the name your Godot executable has. A fresh checkout must be imported once before it can run: open it in the editor, or run the tests.

## What CI runs

The [checks workflow](../../.github/workflows/checks.yml) runs on every pull request to `main` and on every push to `main`. It installs the .NET SDK from `global.json`, downloads the pinned Godot build and runs:

```sh
dotnet format --verify-no-changes
dotnet test -p:Strict=true
```

That is the gate, so a green gate on your machine means a green pull request. Three differences are deliberate:

- CI checks the formatting and changes nothing. If it reports a difference after your `dotnet format`, run the command once more: a fix that moves `using` lines can need a second pass.
- CI runs on Linux. The game and the tests must not depend on Windows paths or tools.
- CI never skips an engine test. A missing Godot fails the run there.
