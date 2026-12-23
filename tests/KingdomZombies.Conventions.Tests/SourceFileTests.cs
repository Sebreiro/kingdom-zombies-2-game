using System.Collections.Generic;
using System.IO;
using System.Linq;
using KingdomZombies.Testing;
using Shouldly;
using Xunit;

namespace KingdomZombies.Conventions.Tests;

public sealed class SourceFileTests
{
    // A file longer than this holds more than one idea: split the type.
    private const int MaximumLines = 400;

    [Fact]
    public void CSharpFiles_StayWithinLineLimit()
    {
        IEnumerable<string> oversized =
            from file in RepositoryFiles.WithExtension(".cs")
            let lines = File.ReadLines(file).Count()
            where lines > MaximumLines
            select $"{RepositoryPaths.Relative(file)}: {lines} lines, limit {MaximumLines}";

        oversized.ShouldBeEmpty();
    }
}
