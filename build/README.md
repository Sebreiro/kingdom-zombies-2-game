# Banned API lists

Each file lists APIs that a group of projects may not call, with the reason shown to the developer. [Directory.Build.targets](../Directory.Build.targets) attaches the lists, and a call is reported as `RS0030`.

| File | Covers | Bans |
| --- | --- | --- |
| [BannedSymbols.txt](BannedSymbols.txt) | Every project that is not a test project | Calls that block a thread: `Thread.Sleep`, `Task.Wait`, `Task.WaitAll`, `Task.WaitAny`, `.Result`, `GetAwaiter().GetResult()` |
| [BannedSymbols.Core.txt](BannedSymbols.Core.txt) | `KingdomZombies.Core` | The clock, random sources without a seed, new GUIDs, the file types and the console, so the rules stay deterministic and free of input and output |
| [BannedSymbols.Tests.txt](BannedSymbols.Tests.txt) | Every test project | `Xunit.Assert`, so every assertion is written with Shouldly. `Skip` and `Explicit` on a test, so no test passes the gate without running. `Thread.Sleep` and `Task.Delay`, so no test waits for time to pass |

## Add a line

A line has the form `<symbol id>;<message>`. The [analyzer help](https://github.com/dotnet/roslyn/blob/main/src/RoslynAnalyzers/Microsoft.CodeAnalysis.BannedApiAnalyzers/BannedApiAnalyzers.Help.md) describes the symbol ids.

1. Add the line when a call must never appear in those projects. Write the message as the thing to do instead.
2. A method needs one line for each overload. A type or a property needs one line.
3. Prove the line. The analyzer says nothing about an id it cannot match, so a typing mistake bans nothing. Write one call to the API, build, see `RS0030` with your message, and delete the call.

The [code rules page](../docs/code/rules.md#exemptions) covers exemptions.
