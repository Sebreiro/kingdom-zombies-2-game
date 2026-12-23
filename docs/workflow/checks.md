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

The gate needs Godot. Without it the engine tests fail in the gate; only a plain `dotnet test` skips them.

After the gate, run `git status`. Godot writes a `.uid` file beside a new script and an `.import` file beside a new asset during the test run. Commit them with the change.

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

Then it fails if the run created or changed a file. That is how a `.uid` or `.import` file you did not commit shows up.

That is the gate, so a green gate and a clean `git status` on your machine mean a green pull request. Two differences are deliberate:

- CI checks the formatting and changes nothing. If it reports a difference after your `dotnet format`, run the command once more: a fix that moves `using` lines can need a second pass.
- CI runs on Linux. The game and the tests must not depend on Windows paths or tools.
