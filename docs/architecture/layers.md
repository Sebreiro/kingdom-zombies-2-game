# Layers

The game is three projects. A project references only projects below it, and it references each one it uses by name.

```text
KingdomZombies.Game          Godot: scenes, nodes, input, sound, assets. Creates and connects everything.
    |           |
    v           |
KingdomZombies.Application   Play sessions and the data a screen shows. No Godot.
    |           |
    v           v
KingdomZombies.Core          Game rules and state. No Godot, no files, no clock. References nothing.
```

Core and Application are engine-free. That is the point of the split: their tests run in milliseconds without starting Godot, and a test project can reference them. Code inside the Godot project only runs inside the engine, so keep it small.

## Where code goes

| You are adding | Project |
| --- | --- |
| A rule of the game: what a zombie, a wall, a wave or a resource does | [Core](../../src/KingdomZombies.Core/README.md) |
| A value or a piece of state of the game world | Core |
| Starting, pausing or ending a play session | [Application](../../src/KingdomZombies.Application/README.md) |
| Turning what the player wants ("build a wall here") into a change of the game state | Application |
| What a screen shows, when it has to be worked out from the game state: the seconds until the next wave, a list of build options. Plain values, not finished text: the node formats and translates them | Application |
| A value the game state already holds | Stays in Core. The session passes it on as it is, without a second type in Application |
| A scene, a node, a shader, a sound, an animation | [Game](../../src/KingdomZombies.Game/README.md) |
| Reading the mouse, the keyboard or a gamepad | Game |
| What the host tells the players and what a player asks of the host: the messages, the commands, writing and reading them as bytes | Application |
| A player's copy of the world, kept up to date from the host's messages | Application |
| Carrying those bytes between the machines, and stepping the host's session with engine time | Game. [The host runs the world](decisions/0005-host-runs-the-world.md) says why |

One question settles most cases: would this code stay the same if the game moved to another engine? If yes, it does not belong in Game.

## How the rules are enforced

| Rule | Enforced by |
| --- | --- |
| A project uses only the projects it references | The compiler. `DisableTransitiveProjectReferences` in [Directory.Build.props](../../Directory.Build.props) stops a reference from arriving through another project. Test projects are exempt, so a test can name every type its project works with |
| Core references no project and no package | [ArchitectureTests](../../tests/KingdomZombies.Conventions.Tests/ArchitectureTests.cs) |
| An engine-free project references no Godot project and no Godot package | ArchitectureTests |
| Core reads no clock, no random source without a seed and no file | The banned API list [BannedSymbols.Core.txt](../../build/BannedSymbols.Core.txt), reported as RS0030. It names the usual ways to do those things, not every one; a reviewer catches the rest |

The tests read the project files, so a new project is covered without editing a list.

## When a new project is needed

Code that reaches outside the game without Godot, such as save files or a network connection, has no project yet. When the first such code arrives:

1. Add `KingdomZombies.Infrastructure`, an engine-free project that references Application and Core.
2. Declare what the game needs as an interface in Application.
3. Implement the interface in Infrastructure.
4. Create the implementation in Game and pass it to the session.

[Solution and build files](solution.md#add-a-source-project) has the steps for adding a project. Record the reason in a [decision](decisions/README.md).
