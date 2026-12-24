# KingdomZombies 2

A 3D game about defending a camp from waves of zombies, built with Godot 4.7 (.NET) and C#.

## Start here

1. Install the two tools in [setup](docs/workflow/setup.md): the .NET SDK and the Godot .NET editor.
2. Check that everything works. From the repository root:

   ```sh
   dotnet test
   ```

3. Open the game in Godot: import [src/KingdomZombies.Game/project.godot](src/KingdomZombies.Game/project.godot) and press Play.
4. Open the code in your IDE: [KingdomZombies.slnx](KingdomZombies.slnx).

## Play with friends

The game is played on one local network. Every player needs the game: a build that one of you makes and sends around, or this repository and the two tools, started from Godot. [Make a build](docs/workflow/export.md) says how to make one and what to send.

1. One player presses **Host a game**. That machine runs the world: when it leaves, the game ends for everyone.
2. The others see the game under **Games on the local network** and click it. When the list stays empty, they type the address of the host and press **Join at this address**. The host finds the address on the Esc screen.
3. The game uses UDP ports 47800 and 47801. When nobody can join, allow the game through the firewall of the host: the build, or Godot when the game is started from it.

[Overview](docs/game/overview.md) says how the game plays and [controls](docs/game/controls.md) lists the keys.

AI agents start at [AGENTS.md](AGENTS.md).

## Repository map

| Location | Purpose |
| --- | --- |
| [src](docs/architecture/layers.md) | The game: `KingdomZombies.Core`, `KingdomZombies.Application` and the Godot project `KingdomZombies.Game` |
| [tests](docs/testing/README.md) | Unit tests, tests that start Godot, and tests of the repository's own conventions |
| [docs](AGENTS.md#index) | Architecture, code rules, testing and workflow pages |
| [build](build/README.md) | The lists of banned APIs |
| [.editorconfig](.editorconfig) and the `Directory.*.props` files | Code rules and build settings shared by every project: see [solution and build files](docs/architecture/solution.md) |
| [.github/workflows](.github/workflows/checks.yml) | The checks that run on every pull request |
| [.mcp.json](.mcp.json) | The MCP servers an AI agent may start in this repository: see [Blender](docs/workflow/blender.md) |
