# 0003: One test command for everything

Date: 2026-12-23. Status: accepted.

## Context

The first KingdomZombies ran its engine and gameplay checks through Node scripts with their own setup, next to the C# tests. Running everything needed several commands and tools, and the IDE test window showed only part of it.

## Decision

- Every check is an xUnit v3 test with Shouldly assertions, run by `dotnet test` from the repository root on Microsoft.Testing.Platform.
- Tests that need the engine are xUnit tests too. They start Godot without a window on the real game project and read what it prints. See [engine tests](../../testing/engine-tests.md).
- Rules about the repository itself, such as project references and documentation links, are tests in `KingdomZombies.Conventions.Tests`.
- A test project file holds only its references. [tests/Directory.Build.props](../../../tests/Directory.Build.props) supplies the rest.

## Consequences

- One command checks everything, and the IDE test window shows and debugs every test.
- No Node, Python or shell scripts are needed to test.
- An engine test starts a process and takes seconds. Logic belongs in the engine-free projects, where a test takes milliseconds.
- A machine without Godot skips the engine tests in a plain run and says so. The gate and CI never skip them.
- An engine test sees only what Godot prints, so a node prints what a test must check.

## Alternatives turned down

- **GdUnit4 or another test framework inside Godot.** It runs tests in the engine with IDE support, and it adds a dependency that must follow each Godot version. The few engine tests of an empty project do not justify it. Reconsider when tests must drive nodes directly.
- **Node scripts as in the first project.** A second toolchain to install and maintain.
