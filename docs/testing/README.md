# Testing index

Every check is an xUnit v3 test. `dotnet test` from the repository root runs all of them, and the IDE test window shows them.

| Test project | What it tests | A test takes |
| --- | --- | --- |
| [KingdomZombies.Core.Tests](../../tests/KingdomZombies.Core.Tests) | Game rules in Core | Milliseconds |
| [KingdomZombies.Application.Tests](../../tests/KingdomZombies.Application.Tests) | Sessions and screen data in Application | Milliseconds |
| [KingdomZombies.Game.Tests](../../tests/KingdomZombies.Game.Tests) | The real game, started in Godot without a window | Seconds |
| [KingdomZombies.Conventions.Tests](../../tests/KingdomZombies.Conventions.Tests) | The repository itself: the solution, project references, documentation links, file length, rule exemptions | Milliseconds |

[KingdomZombies.Testing](../../tests/KingdomZombies.Testing) holds helpers the test projects share. It has no tests.

| Need | Read |
| --- | --- |
| Where a test goes, how to name and write it, how to run one test | [Writing tests](writing-tests.md) |
| Tests that start Godot: when to write one, how Godot is found, how to write one | [Engine tests](engine-tests.md) |
| Adding a test project | [Solution and build files](../architecture/solution.md#add-a-test-project) |
| The whole gate and what CI runs | [Checks](../workflow/checks.md) |
| Why testing is set up this way | [Decision 0003](../architecture/decisions/0003-one-test-command.md) |

Back to the [agent guide](../../AGENTS.md).
