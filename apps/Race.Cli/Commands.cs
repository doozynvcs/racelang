using Race.Syntax;

namespace Race.Cli;

/// <summary>
/// The <c>race</c> command. P1 ships <c>race fmt</c> only; the other commands and the project layout come with P4.
/// </summary>
public static class Commands
{
    const string Usage = """
        Usage: race fmt [--check] [path...]

          Formats .race files in canonical form (spec 3.5), in place. A path is a file or a folder, searched
          recursively; the default is the current folder. Folders whose name starts with a dot, such as .race,
          are skipped. A file with errors is not formatted: its errors are printed.

          --check  Changes nothing; fails if a file is not in canonical form.

        Exit code: 0 when every file is (or is now) formatted, 1 when a file has errors or, with --check, is not
        formatted, 2 for a usage error.
        """;

    public static int Run(string[] args, TextWriter output, TextWriter error)
    {
        if (args is not ["fmt", .. var options] || options.Any(o => o.StartsWith('-') && o != "--check"))
        {
            error.WriteLine(Usage);
            return 2;
        }
        var check = options.Contains("--check");
        var paths = options.Where(option => option != "--check").DefaultIfEmpty(".").ToList();
        if (paths.FirstOrDefault(path => !File.Exists(path) && !Directory.Exists(path)) is { } missing)
        {
            error.WriteLine($"race fmt: {missing}: no such file or folder");
            return 2;
        }

        var failed = false;
        foreach (var file in paths.SelectMany(RaceFiles))
        {
            var text = File.ReadAllText(file);
            var tree = SyntaxTree.Parse(text);
            if (Formatter.Format(tree) is not { } formatted)
            {
                foreach (var diagnostic in tree.Diagnostics)
                    error.WriteLine(DiagnosticFormatter.Format(diagnostic, text, file));
                failed = true;
            }
            else if (formatted != text && check)
            {
                output.WriteLine($"{file}: not formatted");
                failed = true;
            }
            else if (formatted != text)
            {
                File.WriteAllText(file, formatted);
                output.WriteLine($"{file}: formatted");
            }
        }
        return failed ? 1 : 0;
    }

    static IEnumerable<string> RaceFiles(string path) =>
        File.Exists(path)
            ? [path]
            : Directory
                .EnumerateFiles(path, "*.race", SearchOption.AllDirectories)
                .Where(file => !Path.GetRelativePath(path, file).Split(Path.DirectorySeparatorChar).Any(IsHidden))
                .Order(StringComparer.Ordinal);

    static bool IsHidden(string segment) => segment.StartsWith('.') && segment is not ("." or "..");
}
