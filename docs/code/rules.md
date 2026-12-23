# Code rules

## Where a rule is defined

| Kind of rule | Defined in | Reported as |
| --- | --- | --- |
| Layout, usings, namespaces, braces, `var`, modifiers, naming | [.editorconfig](../../.editorconfig) | `IDE....` |
| Code quality, complexity, coupling | The .NET SDK analyzers, tuned in `.editorconfig` | `CA....` |
| One type per file, sealed classes, method length and more | Meziantou.Analyzer, tuned in `.editorconfig` | `MA....` |
| APIs a project may not call | The [banned API lists](../../build/README.md) | `RS0030` |
| File length, namespace equal to the folder path | [SourceFileTests](../../tests/KingdomZombies.Conventions.Tests/SourceFileTests.cs) | A failing test |
| Project references | [ArchitectureTests](../../tests/KingdomZombies.Conventions.Tests/ArchitectureTests.cs) | A failing test |
| Ways to switch a rule off | [ExemptionTests](../../tests/KingdomZombies.Conventions.Tests/ExemptionTests.cs) | A failing test |

A comment next to each rule in `.editorconfig` says what it asks for. Read that file for the exact values.

## How a rule reaches you

- **In the IDE**, a finding is underlined as you type. The quick fix (Alt+Enter or Ctrl+.) applies it.
- **In a build**, the same finding is a warning with its rule id and a link to its description. A few style rules, such as a needless `this.`, are reported only by `dotnet format`; that is why the gate runs it too.
- **In the gate and in CI**, the warning is an error.

## Fix a finding

1. Run `dotnet format` from the repository root. It applies every rule that has an automatic fix: layout, usings, `var`, braces, file-scoped namespaces, modifiers, `sealed` and more.
2. Fix what is left by hand. These rules need a decision from you:

| Finding | What to do |
| --- | --- |
| `MA0051` method too long, `CA1502` too many paths | Extract a method with a name that says what the part does |
| `CA1506` too many types used | Split the class by responsibility |
| File over the line limit | Split the type. One file holds one idea |
| `MA0048` type and file name differ | Rename the file, or move the second type to its own file |
| Namespace and folder differ (a failing test; the IDE shows it as suggestion `IDE0130`) | Move the file, or use the IDE fix to change the namespace |
| `IDE1006` name breaks a naming rule | Rename it with the IDE's rename, so every use follows |
| `CA1034` visible nested type | Make it private, or move it to its own file |
| `RS0030` banned API | Use what the message names instead. The call is banned for a reason given in the list |

## Strict mode

Strict mode turns every warning into an error. [Directory.Build.props](../../Directory.Build.props) defines it.

- It is **off** in a normal build, so the IDE and the Godot editor can run code you have not finished.
- It is **on** in CI, where the `CI` environment variable is `true`.
- Turn it on yourself with `-p:Strict=true`. The gate does: `dotnet test -p:Strict=true`.

Switching the mode recompiles every project, so a strict run never reuses the result of a normal build.

A warning you leave behind fails the pull request. Run the gate before you push.

## Exemptions

A rule sometimes does not fit one place. Then:

1. Check that the code cannot reasonably follow the rule. Most findings point at a real improvement.
2. Suppress it at that place with the reason:

   ```csharp
   [SuppressMessage("Design", "MA0051:Method is too long", Justification = "One table of 80 rows reads better whole.")]
   ```

3. Use a pragma only where an attribute cannot be placed, and write it with the rule and the reason:

   ```csharp
   #pragma warning disable CA1822 // The engine calls this method on the instance.
   ```

Every other way to silence a rule is closed. A test fails on a pragma without a rule id and a reason, on a file named or marked as generated code, and on a project file that sets `NoWarn` or another rule setting. Do not lower a severity in `.editorconfig` to pass one case.

A rule that is wrong for a whole folder is switched off in `.editorconfig` in a section for that folder, with a comment that gives the reason. The file has examples at its end.

## Change a rule

Edit `.editorconfig` in a pull request of its own and give the reason in the comment next to the rule. Run `dotnet format` in the same pull request, so the code follows the new rule. If the change reverses a [decision](../architecture/decisions/README.md), write a new decision page.

Do not add an analyzer written for this project. [Decision 0002](../architecture/decisions/0002-code-rules-from-standard-tools.md) explains why.
