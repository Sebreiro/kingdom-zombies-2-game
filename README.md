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
