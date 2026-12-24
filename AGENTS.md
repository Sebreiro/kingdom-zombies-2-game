# KingdomZombies 2: agent guide

A 3D game about defending a camp from waves of zombies, built with Godot 4.7 (.NET) and C#.

This page is the entry point of the documentation. Read it, then open only the pages your task needs. Every page is linked from here, directly or through an index.

## Rules for every task

1. **Put code in the right project.** Game rules go in `KingdomZombies.Core`. Sessions and the data a screen shows go in `KingdomZombies.Application`. Only code that needs Godot goes in `KingdomZombies.Game`. The [layers page](docs/architecture/layers.md) has the placement table. Inside a project, name types and folders by the [conventions](docs/code/conventions.md): no tool checks them.
2. **Write the test with the code.** [Testing](docs/testing/README.md) says which test project it belongs in.
3. **Run the gate before you call the work done.** From the repository root:

   ```sh
   dotnet format
   dotnet test -p:Strict=true
   ```

   The first command applies the style rules. The second builds everything with warnings as errors and runs every test. Both must pass. Details: [checks](docs/workflow/checks.md).
4. **Do not silence a rule to get past it.** [Code rules](docs/code/rules.md#exemptions) says when an exemption is right and how to write one.
5. **Work on a feature branch and open a pull request to `main`.** See [pull requests](docs/workflow/pull-requests.md).
6. **Clean up after yourself.** Before the pull request is ready, remove the worktrees you no longer use and the files the work left behind. After the merge, delete the local branch. See [clean up](docs/workflow/pull-requests.md#clean-up).
7. **Keep the documentation true.** A change that makes a page wrong fixes that page in the same pull request. See [documentation](docs/workflow/documentation.md).

## Index

| Need | Read |
| --- | --- |
| What the game is, how it plays, what is built and what is next | [Game](docs/game/README.md) |
| The projects, what each may reference, where new code goes, adding a project or a package, the Godot version, why it is built this way | [Architecture](docs/architecture/README.md) |
| The code rules, how to fix a finding, conventions no tool checks | [Code](docs/code/README.md) |
| Which test to write, how to run one test, tests that start Godot | [Testing](docs/testing/README.md) |
| Setting up a machine, working in Blender, the checks, branches and pull requests, writing documentation | [Workflow](docs/workflow/README.md) |
| What the repository contains and how a person starts the game | [README](README.md) |
