# Solution and build files

Run every `dotnet` command from the repository root. The files below make that work without arguments.

| File | Purpose |
| --- | --- |
| [KingdomZombies.slnx](../../KingdomZombies.slnx) | The solution with every project. Open it in the IDE |
| [global.json](../../global.json) | The .NET SDK version, and Microsoft.Testing.Platform as the runner behind `dotnet test` |
| [nuget.config](../../nuget.config) | The one package source, nuget.org |
| [Directory.Build.props](../../Directory.Build.props) | Settings every project inherits: target framework, language version, nullable, analyzers and [strict mode](../code/rules.md#strict-mode) |
| [Directory.Packages.props](../../Directory.Packages.props) | Every package version, and the analyzers every project gets |
| [Directory.Build.targets](../../Directory.Build.targets) | Attaches the [banned API lists](../../build/README.md) |
| [tests/Directory.Build.props](../../tests/Directory.Build.props) | Turns every project in `tests/` whose name ends in `.Tests` into an xUnit test program with Shouldly, and lets a test project see what its references reference |
| [.editorconfig](../../.editorconfig) | The [code rules](../code/rules.md) |

Because of these files, a test or library project file holds only its references. The Godot project file also names its SDK version and target framework, because the Godot editor reads them there.

## Add a source project

1. Create `src/KingdomZombies.<Name>/KingdomZombies.<Name>.csproj`:

   ```xml
   <Project Sdk="Microsoft.NET.Sdk">
     <ItemGroup>
       <ProjectReference Include="../KingdomZombies.Core/KingdomZombies.Core.csproj" />
     </ItemGroup>
   </Project>
   ```

2. Add it to the solution: `dotnet sln add src/KingdomZombies.<Name>`.
3. Write `README.md` in the project folder: what belongs in the project and what it may reference. Link it from the [architecture index](README.md).
4. Reference the project from each project that uses it, and add it to the [layers page](layers.md).
5. Add its test project. `dotnet test` compiles a project only when a test project references it.

The [conventions tests](../../tests/KingdomZombies.Conventions.Tests) fail until steps 2, 3 and 5 are done.

## Add a test project

1. Create `tests/KingdomZombies.<Name>.Tests/KingdomZombies.<Name>.Tests.csproj`. The name must end in `.Tests`:

   ```xml
   <Project Sdk="Microsoft.NET.Sdk">
     <ItemGroup>
       <ProjectReference Include="../../src/KingdomZombies.<Name>/KingdomZombies.<Name>.csproj" />
     </ItemGroup>
   </Project>
   ```

2. Add it to the solution: `dotnet sln add tests/KingdomZombies.<Name>.Tests`.
3. Write the first test: see [writing tests](../testing/writing-tests.md). A test project without a test fails `dotnet test` with "Zero tests ran".
4. Add a row to the table in the [testing index](../testing/README.md).

## Add a package

1. Add `<PackageVersion Include="..." Version="..." />` to [Directory.Packages.props](../../Directory.Packages.props).
2. Add `<PackageReference Include="..." />` without a version to the project that uses it.

Core takes no packages: an [architecture test](../../tests/KingdomZombies.Conventions.Tests/ArchitectureTests.cs) fails if it does.

## Godot and the solution

- The Godot project is [src/KingdomZombies.Game](../../src/KingdomZombies.Game/README.md). Its `project.godot` sets `dotnet/project/solution_directory` to the repository root, so Godot finds `KingdomZombies.slnx`.
- The Godot editor builds the game project and the projects it references when you press Play. A `dotnet build` from the root produces the same output. Godot started from a terminal does not build: it runs the last build.
- Godot builds as `Debug` in the editor and as `ExportDebug` or `ExportRelease` for an export, and passes that name to the referenced projects. [Directory.Build.props](../../Directory.Build.props) gives the plain projects the matching settings, so an exported game runs optimized code from every project.
- The engine version is the `Godot.NET.Sdk` version in [KingdomZombies.Game.csproj](../../src/KingdomZombies.Game/KingdomZombies.Game.csproj). It must equal the version of the Godot editor you run. The [engine tests](../testing/engine-tests.md#how-godot-is-found) fail when it does not.

To move to a new Godot version:

1. Install the new editor: see [setup](../workflow/setup.md#godot). Until then the engine tests fail on the version check.
2. Change the version in one pull request: the project file, `GODOT_VERSION` and the archive checksum in the [CI workflow](../../.github/workflows/checks.yml), and the setup page. Godot names the first release of a minor version without a patch number: the SDK version `4.8.0` goes with Godot `4.8`, and `GODOT_VERSION` is then `4.8`.
3. For a new minor version, also change "Godot 4.7" in [AGENTS.md](../../AGENTS.md) and [README.md](../../README.md), and open the project in the new editor once: it updates `config/features` in `project.godot`.
