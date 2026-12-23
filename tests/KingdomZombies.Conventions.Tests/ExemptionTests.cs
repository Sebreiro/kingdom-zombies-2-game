using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using KingdomZombies.Testing;
using Shouldly;
using Xunit;

namespace KingdomZombies.Conventions.Tests;

/// <summary>
/// A rule is not silenced to get past it. These tests close the usual ways to switch a rule off that no analyzer
/// reports; docs/code/rules.md#exemptions describes the way that is allowed and what is left to the reviewer.
/// </summary>
public sealed partial class ExemptionTests
{
    private const string RulesPage = "See docs/code/rules.md#exemptions.";
    private const string RootRulesFile = ".editorconfig";
    private const string RootBuildFile = "Directory.Build.props";

    // The settings that decide which rules run and how hard they count.
    private static readonly string[] _rulesSettings =
    [
        "Nullable",
        "NoWarn",
        "WarningLevel",
        "WarningsNotAsErrors",
        "TreatWarningsAsErrors",
        "AnalysisLevel",
        "AnalysisMode",
        "RunAnalyzers",
        "EnableNETAnalyzers",
        "EnforceCodeStyleInBuild",
    ];

    private static readonly string[] _buildFileExtensions = [".csproj", ".props", ".targets"];

    [Fact]
    public void WarningPragmas_NameTheRuleAndTheReason()
    {
        IEnumerable<string> bare =
            from file in RepositoryFiles.WithExtension(".cs")
            from line in File.ReadLines(file).Index()
            where DisablePattern().IsMatch(line.Item) && !ReasonedDisablePattern().IsMatch(line.Item)
            select $"{RepositoryPaths.Relative(file)}:{line.Index + 1}";

        bare.ShouldBeEmpty("Write the pragma as: #pragma warning disable CA0000 // the reason. " + RulesPage);
    }

    [Fact]
    public void WarningPragmas_AreRestored()
    {
        IEnumerable<string> open =
            from file in RepositoryFiles.WithExtension(".cs")
            let lines = File.ReadAllLines(file)
            let disabled = lines.Count(line => DisablePattern().IsMatch(line))
            let restored = lines.Count(line => RestorePattern().IsMatch(line))
            where disabled != restored
            select $"{RepositoryPaths.Relative(file)}: {disabled} disable, {restored} restore";

        open.ShouldBeEmpty("Without #pragma warning restore the rule stays off to the end of the file. " + RulesPage);
    }

    [Fact]
    public void NullableChecks_StayOn()
    {
        IEnumerable<string> switchedOff =
            from file in RepositoryFiles.WithExtension(".cs")
            from line in File.ReadLines(file).Index()
            where NullableDisablePattern().IsMatch(line.Item)
            select $"{RepositoryPaths.Relative(file)}:{line.Index + 1}";

        switchedOff.ShouldBeEmpty("#nullable disable hides every null finding below it. Say what can be null.");
    }

    [Fact]
    public void Suppressions_GiveAReasonAndCoverOnePlace()
    {
        IEnumerable<string> weak =
            from file in RepositoryFiles.WithExtension(".cs")
            from Match suppression in SuppressionPattern().Matches(File.ReadAllText(file))
            let problem = Problem(suppression)
            where problem is not null
            select $"{RepositoryPaths.Relative(file)}: {problem}";

        weak.ShouldBeEmpty(RulesPage);
    }

    [Fact]
    public void AuthoredFiles_AreNotMarkedAsGenerated()
    {
        IEnumerable<string> marked = RepositoryFiles.WithExtension(".cs")
            .Where(file => GeneratedNamePattern().IsMatch(Path.GetFileName(file))
                || HeaderComment(file).Any(IsGeneratedMark))
            .Select(RepositoryPaths.Relative);

        marked.ShouldBeEmpty("The analyzers skip a file that is named or marked as generated code. " + RulesPage);
    }

    [Fact]
    public void RuleSettings_LiveInTheRootBuildFile()
    {
        IEnumerable<string> changed =
            from file in _buildFileExtensions.SelectMany(extension => RepositoryFiles.WithExtension(extension))
            where RepositoryPaths.Relative(file) != RootBuildFile
            from element in XDocument.Load(file).Descendants()
            where _rulesSettings.Contains(element.Name.LocalName, StringComparer.OrdinalIgnoreCase)
            select $"{RepositoryPaths.Relative(file)}: {element.Name.LocalName}";

        changed.ShouldBeEmpty($"{RootBuildFile} in the root folder sets the rules for every project. " + RulesPage);
    }

    [Fact]
    public void RuleFiles_ExistOnlyInTheRootFolder()
    {
        IEnumerable<string> extra = RepositoryFiles.WithExtension(".editorconfig")
            .Concat(RepositoryFiles.WithExtension(".globalconfig"))
            .Select(RepositoryPaths.Relative)
            .Where(path => path != RootRulesFile);

        extra.ShouldBeEmpty(
            $"{RootRulesFile} in the root folder holds every rule. A rule that is wrong for one folder gets a section "
            + "there, with the reason. " + RulesPage);
    }

    private static string? Problem(Match suppression)
    {
        if (suppression.Groups["scope"].Success)
        {
            return "a suppression for a whole assembly or module hides every later finding of the rule";
        }

        return suppression.Groups["arguments"].Value.Contains("Justification", StringComparison.Ordinal)
            ? null
            : "a [SuppressMessage] without a Justification";
    }

    /// <summary>Returns the comment lines a file starts with, where a generated-code mark counts.</summary>
    private static IEnumerable<string> HeaderComment(string file)
    {
        return File.ReadLines(file)
            .Select(line => line.Trim())
            .TakeWhile(line => line.Length == 0 || line.StartsWith("//", StringComparison.Ordinal)
                || line.StartsWith("/*", StringComparison.Ordinal) || line.StartsWith('*'));
    }

    private static bool IsGeneratedMark(string line)
    {
        return line.Contains("<auto-generated", StringComparison.OrdinalIgnoreCase)
            || line.Contains("<autogenerated", StringComparison.OrdinalIgnoreCase);
    }

    [GeneratedRegex(@"^\s*#pragma\s+warning\s+disable\b", RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex DisablePattern();

    [GeneratedRegex(
        @"^\s*#pragma\s+warning\s+disable\s+\w+(\s*,\s*\w+)*\s*//\s*\S",
        RegexOptions.ExplicitCapture,
        matchTimeoutMilliseconds: 1000)]
    private static partial Regex ReasonedDisablePattern();

    [GeneratedRegex(@"^\s*#pragma\s+warning\s+restore\b", RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex RestorePattern();

    [GeneratedRegex(@"^\s*#nullable\s+disable\b", RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex NullableDisablePattern();

    // One suppression attribute with its arguments, which may span lines. The scope group is set for an attribute
    // on the assembly or the module.
    [GeneratedRegex(
        @"\[\s*((?<scope>assembly|module)\s*:\s*)?([\w.]+\.)?SuppressMessage(Attribute)?\s*\((?<arguments>.*?)\)\s*\]",
        RegexOptions.ExplicitCapture | RegexOptions.Singleline,
        matchTimeoutMilliseconds: 1000)]
    private static partial Regex SuppressionPattern();

    [GeneratedRegex(
        @"(\.designer|\.generated|\.g|\.g\.i)\.cs$|^TemporaryGeneratedFile_",
        RegexOptions.ExplicitCapture | RegexOptions.IgnoreCase,
        matchTimeoutMilliseconds: 1000)]
    private static partial Regex GeneratedNamePattern();
}
