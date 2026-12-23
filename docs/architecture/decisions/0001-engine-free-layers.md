# 0001: Three projects: rules, application, engine

Date: 2026-12-23. Status: accepted.

## Context

In the first KingdomZombies most code that did not need the engine still lived inside the Godot project: sessions, screen state, layouts. A test project cannot reference a Godot project, so the tests compiled those source files one by one and kept a hand-written list of the files to leave out. Every new engine file meant editing that list.

## Decision

Split the code into three projects with one direction of dependency:

- `KingdomZombies.Core`: game rules and state. It references nothing.
- `KingdomZombies.Application`: play sessions and the data a screen shows. It references Core.
- `KingdomZombies.Game`: the Godot project. It references both and connects them to the engine.

Core and Application are plain .NET libraries. The [layers page](../layers.md) says what goes where.

## Consequences

- Test projects reference Core and Application directly. No source file is compiled twice and no list is maintained.
- Code that works out what a screen shows must be written as plain data in Application. A node only draws it.
- Each project lists every project it uses. A change to the dependency graph is visible in a project file.

## Alternatives turned down

- **One Godot project.** Simplest to start, and it is what caused the problem above.
- **Two projects, Core and Game.** Screen state and session code would again collect in the Godot project.
- **A fourth project for files and network now.** No such code exists yet. The layers page says when and how to add it.
