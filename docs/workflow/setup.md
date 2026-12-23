# Setup

Two tools are needed. Nothing else is installed by hand: packages restore on the first build.

| Tool | Version | Notes |
| --- | --- | --- |
| [.NET SDK](https://dotnet.microsoft.com/download/dotnet/10.0) | 10.0, at least the version in [global.json](../../global.json) | A newer 10.0 SDK is accepted |
| [Godot Engine, .NET build](https://godotengine.org/download/archive/4.7.2-stable/) | 4.7.2 | The download named ".NET". The standard build cannot run C# |

Modelling in Blender with an agent needs more tools, which the build and the tests do not use: see [Blender](blender.md).

## Godot

1. Extract the archive to a folder outside the repository. Keep the `GodotSharp` folder next to the executable. On Windows the archive holds two executables: use the one without `_console` in its name.
2. Let the tests find it, in one of two ways:
   - set the environment variable `GODOT` to the full path of the executable, or
   - rename the executable to `godot`, `godot4` or `godot-4` (keep `.exe` on Windows) and put its folder on `PATH`.

   A terminal and an IDE read the environment when they start, so restart them after the change.
3. Open the game: start Godot, choose Import and select [src/KingdomZombies.Game/project.godot](../../src/KingdomZombies.Game/project.godot).

The Godot version must equal the `Godot.NET.Sdk` version in the game project file; the engine tests fail with a clear message when it does not. [Solution and build files](../architecture/solution.md#godot-and-the-solution) says how to upgrade.

## Check the setup

From the repository root:

```sh
dotnet test
```

Every test passes and none is skipped. A skipped engine test means Godot was not found: its message names the two ways above.

## IDE

Open [KingdomZombies.slnx](../../KingdomZombies.slnx) in Rider, Visual Studio or VS Code with the C# Dev Kit. The IDE reads [.editorconfig](../../.editorconfig), so it shows the [code rules](../code/rules.md) as you type and offers the fixes.

Two settings save manual work:

- **Format on save.** Turn on the IDE's "reformat and clean up on save" action. Layout, usings and `var` then follow the rules without a thought.
- **Godot's external editor.** In Godot, open Editor Settings, then Dotnet, then Editor, and choose your IDE. A double click on a script in Godot then opens it in the IDE with the whole solution.

Tests appear in the IDE test window. Run or debug them there; the [testing index](../testing/README.md) describes the test projects. The tests run on Microsoft.Testing.Platform, not on VSTest. If the window stays empty, update the IDE and look for a Microsoft.Testing.Platform switch in its unit test settings.
