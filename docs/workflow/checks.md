# Checks

## The gate

Before you push, and before you say work is done, run from the repository root:

```sh
dotnet format
dotnet test -p:Strict=true
```

- `dotnet format` rewrites the files to follow the style rules. Look at what it changed.
- `dotnet test -p:Strict=true` builds every project with warnings as errors and runs every test: unit tests, the Godot boot test and the conventions tests for architecture and documentation.

Both pass, or the work is not done. Report a failure as it is; do not weaken the check. [Code rules](../code/rules.md#fix-a-finding) says how to fix a finding.

## Everyday commands

| Goal | Command |
| --- | --- |
| Build as the IDE does, findings are warnings | `dotnet build` |
| Run every test | `dotnet test` |
| Run one project, class or test | See [writing tests](../testing/writing-tests.md#run-tests) |
| Check formatting without changing files | `dotnet format --verify-no-changes` |
| Start the game from a terminal | `godot --path src/KingdomZombies.Game` |

## What CI runs

The [checks workflow](../../.github/workflows/checks.yml) runs on every pull request to `main` and on every push to `main`. It installs the .NET SDK from `global.json`, downloads the pinned Godot build and runs:

```sh
dotnet format --verify-no-changes
dotnet test -p:Strict=true
```

That is the gate, so a green gate on your machine means a green pull request. Two differences are deliberate:

- CI runs on Linux. The game and the tests must not depend on Windows paths or tools.
- CI never skips an engine test. A missing Godot fails the run there.
