# Conventions

Tools check the [code rules](rules.md). The conventions here need judgment, so a reviewer checks them.

## Names

- A name says what the thing is for: `WaveSchedule`, not `Manager2` or `Phase3Helper`.
- No ticket, phase or plan numbers in names. They mean nothing a month later.
- A Godot scene is named after its root node's script: `Main.tscn` with `Main.cs`.

## Folders

- A folder is a feature of the game, not a kind of class: `Camp/`, `Combat/`, `Waves/`, not `Models/`, `Services/`, `Helpers/`.
- The folder names the feature and the type names the thing in it: `Hud/HudScreen.cs`, not `Hud/Hud.cs`. A folder is a namespace, and a type that has the name of its namespace is reported as `MA0049`.
- A test file mirrors the path of the type it tests: `Simulation/GameSimulation.cs` is tested in `Simulation/GameSimulationTests.cs`.

## Layers

The [layers page](../architecture/layers.md) says which project code goes in. Inside a project:

- **Core is deterministic.** Time arrives as simulation ticks and randomness as a seeded source passed in. The same inputs always give the same world. Core reads no file and prints nothing. The [banned API list](../../build/README.md) stops the usual mistakes; the rule is wider than the list.
- **Application holds no engine types.** What a screen needs is worked out here as plain data.
- **A Godot node is thin.** It reads state, draws it and forwards input. A node that makes a game decision has code that belongs in Core or Application.

## Comments

- A public type has a summary that says why it exists and what it is responsible for.
- A comment explains a reason the code cannot show. It does not repeat the code.
- Documentation comments are not required on every member. Write one where it saves the reader a look at the implementation.

## Dependencies

- A class receives what it needs through its constructor. No global object that hands out dependencies, and no static state that changes.
- Godot creates a node itself, so a node cannot take constructor arguments. The node that owns it passes what it needs through one setup method, before the node is used. `Main` owns the session, so `Main` is where the session is handed to the nodes below it.
- Before you add a package, check that the .NET library does not already do the job. [Solution and build files](../architecture/solution.md#add-a-package) has the steps.
