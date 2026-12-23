using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace KingdomZombies.Testing;

/// <summary>
/// Finds the authored files of the checkout. Build output, caches, tool folders and Godot add-ons, which are other
/// people's code, are skipped.
/// </summary>
public static class RepositoryFiles
{
    private static readonly string[] _buildOutputFolders = ["bin", "obj"];
    private static readonly string[] _foreignFolders = ["TestResults", "node_modules", "addons"];

    /// <summary>Returns the absolute paths of all authored files with the extension, for example ".md".</summary>
    public static IReadOnlyList<string> WithExtension(string extension, string folder = "")
    {
        string start = Path.Combine(RepositoryPaths.Root, folder);
        List<string> files = [];
        Collect(directory: start, extension: extension, files: files);
        files.Sort(StringComparer.Ordinal);
        return files;
    }

    /// <summary>
    /// True when a file or folder has exactly this spelling. Windows also finds <c>ReadMe.md</c> under the name
    /// <c>README.md</c>; Linux and GitHub do not, so a path in the repository is checked letter by letter.
    /// </summary>
    public static bool Exists(string path)
    {
        string current = RepositoryPaths.Root;
        string[] names = Path.GetRelativePath(current, path).Split(Path.DirectorySeparatorChar);
        foreach (string name in names.Where(name => name != "."))
        {
            bool isListed = Directory.Exists(current)
                && Directory.EnumerateFileSystemEntries(current)
                    .Select(Path.GetFileName)
                    .Contains(name, StringComparer.Ordinal);
            if (!isListed)
            {
                return false;
            }

            current = Path.Combine(current, name);
        }

        return true;
    }

    private static void Collect(string directory, string extension, List<string> files)
    {
        files.AddRange(Directory.EnumerateFiles(directory, "*" + extension));

        // bin and obj are build output only beside a project file. Elsewhere such a folder holds authored code.
        bool isProjectFolder = Directory.EnumerateFiles(directory, "*.csproj").Any();
        foreach (string child in Directory.EnumerateDirectories(directory))
        {
            string name = Path.GetFileName(child);
            bool isSkipped = name.StartsWith('.')
                || _foreignFolders.Contains(name, StringComparer.OrdinalIgnoreCase)
                || (isProjectFolder && _buildOutputFolders.Contains(name, StringComparer.OrdinalIgnoreCase));
            if (!isSkipped)
            {
                Collect(directory: child, extension: extension, files: files);
            }
        }
    }
}
