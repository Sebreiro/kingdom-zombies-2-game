using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using KingdomZombies.Testing;
using Shouldly;
using Xunit;

namespace KingdomZombies.Conventions.Tests;

/// <summary>The code rules that no analyzer offers. docs/code/rules.md lists them with the other rules.</summary>
public sealed partial class SourceFileTests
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

    [Fact]
    public void Namespaces_MatchFolders()
    {
        IEnumerable<string> mismatched =
            from file in RepositoryFiles.WithExtension(".cs")
            let declared = DeclaredNamespace(file)
            let expected = ExpectedNamespace(file)
            where declared is not null && expected is not null && declared != expected
            select $"{RepositoryPaths.Relative(file)}: namespace {declared}, expected {expected}";

        mismatched.ShouldBeEmpty("A namespace is the project name plus the folder path. Move the file or rename it.");
    }

    private static string? DeclaredNamespace(string file)
    {
        Match match = NamespacePattern().Match(File.ReadAllText(file));
        return match.Success ? match.Groups["name"].Value : null;
    }

    /// <summary>Returns the project name plus the folder path below the project, or null outside a project.</summary>
    private static string? ExpectedNamespace(string file)
    {
        string folder = Path.GetDirectoryName(file)!;
        for (string? candidate = folder; candidate is not null; candidate = Path.GetDirectoryName(candidate))
        {
            string? project = Directory.EnumerateFiles(candidate, "*.csproj").FirstOrDefault();
            if (project is not null)
            {
                string name = Path.GetFileNameWithoutExtension(project);
                string below = Path.GetRelativePath(candidate, folder);
                return below == "." ? name : name + "." + below.Replace(Path.DirectorySeparatorChar, '.');
            }
        }

        return null;
    }

    [GeneratedRegex(
        @"^namespace\s+(?<name>[\w.]+)\s*;",
        RegexOptions.Multiline | RegexOptions.ExplicitCapture,
        matchTimeoutMilliseconds: 1000)]
    private static partial Regex NamespacePattern();
}
