using System.CommandLine.Parsing;
using Race.Cli.Localization;
using Race.Syntax;

namespace Race.Cli.Files;

/// <summary>The <c>.race</c> files that the paths of a command name, and how the output shows a path.</summary>
internal static class SourceFiles
{
    public const string Extension = ".race";

    // Every file, hidden or not, in every folder the user may read: names that start with a dot are skipped below, the
    // same way on every system. `.race` matches in any case, on Linux too, as a file named on the command line does.
    static readonly EnumerationOptions Search = new()
    {
        RecurseSubdirectories = true,
        IgnoreInaccessible = true,
        AttributesToSkip = 0,
        MatchCasing = MatchCasing.CaseInsensitive,
    };

    /// <summary>
    /// Each file as given, and the <c>.race</c> files of each folder, searched recursively in a stable order. Files and
    /// folders whose name starts with a dot, such as <c>.race</c> and <c>.git</c>, are skipped.
    /// </summary>
    public static IEnumerable<string> Find(IEnumerable<string> paths) =>
        paths
            .SelectMany(path =>
                File.Exists(path)
                    ? [path]
                    : (IEnumerable<string>)
                        Directory
                            .EnumerateFiles(path, "*" + Extension, Search)
                            .Where(file => !Path.GetRelativePath(path, file).Split(Path.DirectorySeparatorChar).Any(IsHidden))
                            .Order(StringComparer.Ordinal)
            )
            .Distinct();

    /// <summary>
    /// Reports, as command-line errors, an option that is not one, a path that does not exist, and a file that is not a
    /// <c>.race</c> file, which a command would otherwise read, or rewrite, as Race.
    /// </summary>
    public static void Validate(ArgumentResult result)
    {
        foreach (var token in result.Tokens.Select(token => token.Value))
        {
            if (token.StartsWith('-'))
                RaceApp.AddError(result, DiagnosticCatalog.UnknownOption, Ui.Text(UiText.UnknownOption, ("option", token)));
            else if (File.Exists(token) && !token.EndsWith(Extension, StringComparison.OrdinalIgnoreCase))
                RaceApp.AddError(result, DiagnosticCatalog.NotRaceFile, Ui.Text(UiText.NotRaceFile, ("path", token)));
            else if (!File.Exists(token) && !Directory.Exists(token))
                RaceApp.AddError(result, DiagnosticCatalog.NoSuchPath, Ui.Text(UiText.NoSuchPath, ("path", token)));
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
