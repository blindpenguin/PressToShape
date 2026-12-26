using System;
using System.IO;
using System.Linq;
using Microsoft.CodeAnalysis;

namespace PressToShape.CodeIndex.Extraction;

/// <summary>
/// Turns syntax tree paths into index paths: repo-relative with <c>/</c>, or <c>generated/&lt;name&gt;</c> for sources that are not files of
/// the repository: generator output, files the build makes under <c>obj</c> and files of packages.
/// </summary>
internal static class SourcePaths
{
    public static string Of(ProjectCompilation project, SyntaxTree tree, string repoRoot)
    {
        ArgumentNullException.ThrowIfNull(project);
        ArgumentNullException.ThrowIfNull(tree);
        ArgumentNullException.ThrowIfNull(repoRoot);

        var path = tree.FilePath;
        if (string.IsNullOrEmpty(path))
        {
            return string.Empty;
        }

        var parts = Path.GetRelativePath(repoRoot, path).Replace('\\', '/').Split('/');

        // The index is the same on every machine, so it holds no path that depends on where things lie or on what was built before.
        return project.IsGenerated(tree) || Path.IsPathRooted(parts[0]) || parts[0] == ".." || parts.Contains("obj")
            ? "generated/" + path.Replace('\\', '/').Split('/')[^1]
            : string.Join('/', parts);
    }
}
