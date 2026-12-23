# KingdomZombies.Game

The Godot project. `res://` starts in this folder, and [project.godot](project.godot) is the file Godot imports.

## Belongs here

- Scenes, nodes and their scripts, shaders, sounds, animations and other assets.
- Input: reading the mouse, the keyboard and gamepads, and passing the intent to the session.
- The one place that creates the parts of the game and connects them. [Main](Main.cs) creates the session and passes engine time to it.

## Does not belong here

- A game decision. A node reads state, draws it and forwards input. If a script works something out about the game, move that code to [Application](../KingdomZombies.Application/README.md) or [Core](../KingdomZombies.Core/README.md), where a test can reach it.

## References

`KingdomZombies.Application` and `KingdomZombies.Core`.

## Working in this project

- Keep a scene and its script side by side in a folder named after the feature. The scene is named after the script of its root node: `Main.tscn` with `Main.cs`.
- A folder that holds C# is PascalCase and equals the namespace part, so a script cannot have the name of its folder: `Hud/HudScreen.cs`, not `Hud/Hud.cs`. Asset files are lower-case with underscores, as Godot recommends.
- A script class is `sealed partial` and has the name of its file. Godot's source generator needs `partial`.
- A method the engine calls by name, such as a signal handler, is an instance method. The rule that asks for `static` (`CA1822`) is off in this project for that reason.
- `addons/` is for Godot add-ons from other people. The code rules and the conventions tests skip that folder.
- Change `project.godot` and scene files in the Godot editor when you can. It writes them in its own format.
- Commit the `.uid` and `.import` files Godot writes next to scripts and assets. The `.godot/` folder is a cache and is ignored.
- The Godot version is set in [KingdomZombies.Game.csproj](KingdomZombies.Game.csproj): see [solution and build files](../../docs/architecture/solution.md#godot-and-the-solution).

## Tests

[KingdomZombies.Game.Tests](../../tests/KingdomZombies.Game.Tests) starts this project in Godot without a window: see [engine tests](../../docs/testing/engine-tests.md).
