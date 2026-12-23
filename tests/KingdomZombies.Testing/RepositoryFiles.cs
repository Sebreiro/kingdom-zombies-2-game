using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace KingdomZombies.Testing;

/// <summary>Finds the authored files of the checkout: build output, caches and tool folders are skipped.</summary>
public static class RepositoryFiles
{
    private static readonly string[] _skippedFolders = ["bin", "obj", "TestResults", "node_modules"];

    /// <summary>Returns the absolute paths of all authored files with the extension, for example ".md".</summary>
    public static IReadOnlyList<string> WithExtension(string extension, string folder = "")
    {
        string start = Path.Combine(RepositoryPaths.Root, folder);
        List<string> files = [];
        Collect(directory: start, extension: extension, files: files);
        files.Sort(StringComparer.Ordinal);
        return files;
    }

    private static void Collect(string directory, string extension, List<string> files)
    {
        files.AddRange(Directory.EnumerateFiles(directory, "*" + extension));
        foreach (string child in Directory.EnumerateDirectories(directory))
        {
            string name = Path.GetFileName(child);
            bool isSkipped = name.StartsWith('.') || _skippedFolders.Contains(name, StringComparer.OrdinalIgnoreCase);
            if (!isSkipped)
            {
                Collect(directory: child, extension: extension, files: files);
            }
        }
    }
}
