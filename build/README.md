# Banned API lists

Each file lists APIs that a group of projects may not call, with the reason shown to the developer. [Directory.Build.targets](../Directory.Build.targets) attaches the lists, and a call is reported as `RS0030`.

| File | Covers | Bans |
| --- | --- | --- |
| [BannedSymbols.txt](BannedSymbols.txt) | Every project that is not a test project | Calls that block the frame: `Thread.Sleep`, `Task.Wait`, `Task.Result`, `GetAwaiter().GetResult()` |
| [BannedSymbols.Core.txt](BannedSymbols.Core.txt) | `KingdomZombies.Core` | The clock, random sources without a seed, new GUIDs, the file types and the console, so the rules stay deterministic and free of input and output |
| [BannedSymbols.Tests.txt](BannedSymbols.Tests.txt) | Every test project | `Xunit.Assert`, so every assertion is written with Shouldly |

A line has the form `<symbol id>;<message>`. The [analyzer help](https://github.com/dotnet/roslyn/blob/main/src/RoslynAnalyzers/Microsoft.CodeAnalysis.BannedApiAnalyzers/BannedApiAnalyzers.Help.md) describes the symbol ids.

Add a line when a call must never appear in those projects, and write the message as the thing to do instead. The [code rules page](../docs/code/rules.md#exemptions) covers exemptions.
