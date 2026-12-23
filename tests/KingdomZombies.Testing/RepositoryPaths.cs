using System;
using System.IO;

namespace KingdomZombies.Testing;

/// <summary>Absolute paths inside the checkout the tests run from.</summary>
public static class RepositoryPaths
{
    private const string SolutionFile = "KingdomZombies.slnx";

    /// <summary>The folder that holds the solution file.</summary>
    public static string Root { get; } = FindRoot();

    /// <summary>The solution file that <c>dotnet</c> commands in the root folder use.</summary>
    public static string Solution => Path.Combine(Root, SolutionFile);

    /// <summary>The Godot project folder, where <c>res://</c> starts.</summary>
    public static string GameProject => Path.Combine(Root, "src", "KingdomZombies.Game");

    /// <summary>Turns an absolute path into a repository path with forward slashes, for test messages.</summary>
    public static string Relative(string path)
    {
        return Path.GetRelativePath(Root, path).Replace('\\', '/');
    }

    private static string FindRoot()
    {
        DirectoryInfo? directory = new(AppContext.BaseDirectory);
        while (directory is not null)
        {
            if (File.Exists(Path.Combine(directory.FullName, SolutionFile)))
            {
                return directory.FullName;
            }

            directory = directory.Parent;
        }

        throw new InvalidOperationException(
            $"{SolutionFile} was not found above {AppContext.BaseDirectory}. Run the tests from a checkout.");
    }
}
