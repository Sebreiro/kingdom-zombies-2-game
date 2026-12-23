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

`.editorconfig` holds the rules this project chose or tuned, each with a comment that says what it asks for. Read that file for the exact values.

The analyzers also run their own default rules: `AnalysisLevel` in [Directory.Build.props](../../Directory.Build.props) selects the .NET SDK set, and Meziantou.Analyzer runs with its defaults. A finding whose id is not in `.editorconfig`, such as `CA1305` or `MA0011`, comes from those defaults. It counts like any other, and the link in its message explains it.

## How a rule reaches you

- **In the IDE**, a finding is underlined as you type. The quick fix (Alt+Enter or Ctrl+.) applies it.
- **In a build**, the same finding is a warning with its rule id and a link to its description. A few style rules, such as a needless `this.`, are reported only by `dotnet format`; that is why the gate runs it too.
- **In the gate and in CI**, the warning is an error.

## Fix a finding

1. Run `dotnet format` from the repository root. It applies the automatic fix of every finding it sees as a warning: the rules `.editorconfig` names, the Meziantou rules and compiler warnings. That covers layout, usings, `var`, braces, file-scoped namespaces, modifiers, `sealed`, `static` and more. One of its fixes is not the one you want: it makes a field that is set later (`CS8618`) nullable. For a Godot node, write the field as the [conventions](conventions.md#godot-nodes) say.
2. For a finding it left, try the fix of that one rule. `dotnet format` does not see a default `CA....` rule that `.editorconfig` does not name; this command is the command-line form of the IDE quick fix for it:

   ```sh
   dotnet format --diagnostics CA1847 --severity info
   ```

3. Fix what is left by hand. These rules need a decision from you:

| Finding | What to do |
| --- | --- |
| `MA0051` method too long, `CA1502` too many paths | Extract a method with a name that says what the part does |
| `MA0049` type named like its namespace | Rename the type. The folder names the feature and the type names the thing: `Hud/HudScreen.cs`, not `Hud/Hud.cs` |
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

3. Use a pragma only where an attribute cannot be placed, such as one statement inside a method. Write it with the rule id and the reason, and restore the rule right after the code. Without the `restore` line the rule stays off to the end of the file:

   ```csharp
   #pragma warning disable CA0000 // The reason this statement cannot follow the rule.
   DoTheOneThing();
   #pragma warning restore CA0000
   ```

A test closes the usual shortcuts. It fails on:

- a pragma without a rule id and a reason, or without its `restore`
- `#nullable disable`
- a `[SuppressMessage]` without a `Justification`, or one for a whole assembly or module
- a file named or marked as generated code
- a rule setting such as `NoWarn` or `Nullable` outside the root `Directory.Build.props`
- a second `.editorconfig` in a subfolder

No test sees the rest, so a reviewer rejects it: a reason that does not hold, and a lower severity in `.editorconfig` to pass one case.

A rule that is wrong for a whole folder is switched off in the root `.editorconfig` in a section for that folder, with a comment that gives the reason. The file has examples at its end.

## Change a rule

Edit `.editorconfig` in a pull request of its own and give the reason in the comment next to the rule. Run `dotnet format` in the same pull request, so the code follows the new rule. If the change reverses a [decision](../architecture/decisions/README.md), write a new decision page.

Do not add an analyzer written for this project. [Decision 0002](../architecture/decisions/0002-code-rules-from-standard-tools.md) explains why.
