using System.CommandLine.Parsing;

namespace Race.Cli.Files;

/// <summary>The <c>.race</c> files that the paths of a command name, and how the output shows a path.</summary>
public static class SourceFiles
{
    /// <summary>
    /// Each file as given, and the <c>.race</c> files of each folder, searched recursively in a stable order. Folders
    /// whose name starts with a dot, such as <c>.race</c> and <c>.git</c>, are skipped.
    /// </summary>
    public static IEnumerable<string> Find(IEnumerable<string> paths) =>
        paths
            .SelectMany(path =>
                File.Exists(path)
                    ? [path]
                    : (IEnumerable<string>)
                        Directory
                            .EnumerateFiles(path, "*.race", SearchOption.AllDirectories)
                            .Where(file => !Path.GetRelativePath(path, file).Split(Path.DirectorySeparatorChar).Any(IsHidden))
                            .Order(StringComparer.Ordinal)
            )
            .Distinct();

    /// <summary>Reports, as command-line errors, an option that is not one and a path that does not exist.</summary>
    public static void Validate(ArgumentResult result)
    {
        foreach (var token in result.Tokens.Select(token => token.Value))
        {
            if (token.StartsWith('-'))
                result.AddError($"Unknown option '{token}'.");
            else if (!File.Exists(token) && !Directory.Exists(token))
                result.AddError($"{token}: no such file or folder.");
        }
    }

    /// <summary>A path relative to the current folder when it is inside it, as the user would type it.</summary>
    public static string Display(string path)
    {
        var relative = Path.GetRelativePath(Environment.CurrentDirectory, Path.GetFullPath(path));
        return relative.StartsWith("..", StringComparison.Ordinal) || Path.IsPathRooted(relative) ? path : relative;
    }

    static bool IsHidden(string segment) => segment.StartsWith('.') && segment is not ("." or "..");
}
