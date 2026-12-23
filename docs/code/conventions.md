# Conventions

Tools check the [code rules](rules.md). The conventions here need judgment, so a reviewer checks them.

## Names

- A name says what the thing is for: `WaveSchedule`, not `Manager2` or `Phase3Helper`.
- No ticket, phase or plan numbers in names. They mean nothing a month later.
- A Godot scene is named after its root node's script: `Main.tscn` with `Main.cs`.

## Folders

- A folder is a feature of the game, not a kind of class: `Camp/`, `Combat/`, `Waves/`, not `Models/`, `Services/`, `Helpers/`.
- The folder names the feature and the type names the thing in it: `Hud/HudScreen.cs`, not `Hud/Hud.cs`. A folder is a namespace, and a type that has the name of its namespace is reported as `MA0049`.
- A folder does not have the name of a type the code uses, such as Godot's `Input`, `Engine`, `Time` and `Timer` or .NET's `Math` and `Random`. Inside the project that name would mean the folder, and every `Input.IsActionPressed` would stop compiling. Name the feature: `PlayerInput/`.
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
- Before you add a package, check that the .NET library does not already do the job. [Solution and build files](../architecture/solution.md#add-a-package) has the steps.

## Godot nodes

Godot creates a node itself, so a node cannot take constructor arguments. Its fields are set after it is created.

- A node finds its child nodes in `_Ready` and receives everything else through one `Setup` method. The node that owns it calls `Setup`: `Main` owns the session and hands it to the nodes below it.
- Godot calls `_Ready` on the children before the parent. A parent calls `Setup` in its own `_Ready`, or right after `AddChild` for a scene it creates while the game runs. Either way the child's `_Ready` has already run, so a node does not use in `_Ready` what `Setup` gives it.
- Declare such a field with its real type and `= null!`:

  ```csharp
  // Set in _Ready.
  private Label _waveLabel = null!;

  // Set in Setup.
  private GameSession _session = null!;
  ```

  Do not make the field nullable and guard each use. A guard hides a forgotten `Setup` call. Without the guard, the null reference is an error line that fails the [engine test](../testing/engine-tests.md).
