using System.CommandLine;
using System.Diagnostics;
using Race.Cli.Files;
using Race.Cli.Output;
using Race.Syntax;

namespace Race.Cli.Commands.Fmt;

/// <summary>
/// <c>race fmt [--check] [paths...]</c>: rewrites <c>.race</c> files in the canonical form of spec 3.5, in place. A
/// file with errors is not formatted: its errors are shown. With <c>--check</c>, nothing changes and the command
/// fails when a file is not in canonical form, as in CI.
/// </summary>
public static class FmtCommand
{
    public static Command Create(Terminal terminal)
    {
        var check = new Option<bool>("--check")
        {
            Description = "Change no file: fail if one is not in canonical form, as in CI.",
        };
        var paths = new Argument<string[]>("paths")
        {
            Description =
                "Files and folders to format. Folders are searched recursively, skipping those whose name "
                + "starts with a dot. Default: the current folder.",
            Arity = ArgumentArity.ZeroOrMore,
        };
        paths.Validators.Add(SourceFiles.Validate);

        var command = new Command(
            "fmt",
            "Formats .race files in their canonical layout (spec 3.5).\n"
                + "Files are rewritten in place. A file with errors is left unchanged and its errors are shown."
        );
        command.Options.Add(check);
        command.Arguments.Add(paths);
        command.SetAction(result =>
            Run(terminal, result.GetValue(paths) is { Length: > 0 } given ? given : ["."], result.GetValue(check))
        );
        return command;
    }

    static int Run(Terminal terminal, string[] paths, bool check)
    {
        var clock = Stopwatch.StartNew();
        var files = new List<FormattedFile>();
        foreach (var path in SourceFiles.Find(paths))
        {
            var file = Format(path, check);
            FmtReport.WriteFile(terminal, file);
            files.Add(file);
        }
        FmtReport.WriteSummary(terminal, files, clock.Elapsed);
        return files.Any(file => file.Outcome is FileOutcome.NotFormatted or FileOutcome.HasErrors)
            ? ExitCode.Failure
            : ExitCode.Success;
    }

    static FormattedFile Format(string path, bool check)
    {
        var text = File.ReadAllText(path);
        var tree = SyntaxTree.Parse(text);
        var formatted = Formatter.Format(tree);
        var outcome =
            formatted is null ? FileOutcome.HasErrors
            : formatted == text ? FileOutcome.Unchanged
            : check ? FileOutcome.NotFormatted
            : FileOutcome.Formatted;
        if (outcome == FileOutcome.Formatted)
            File.WriteAllText(path, formatted);
        return new FormattedFile(SourceFiles.Display(path), text, outcome, tree.Diagnostics);
    }
}
