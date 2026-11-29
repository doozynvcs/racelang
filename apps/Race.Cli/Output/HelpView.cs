using System.CommandLine;
using System.CommandLine.Invocation;
using Spectre.Console;

namespace Race.Cli.Output;

/// <summary>
/// <c>race --help</c> and <c>race fmt --help</c>: the usage, the commands, arguments and options with their
/// descriptions, and the exit codes, in aligned columns. It replaces the help of System.CommandLine so that the help
/// looks like the rest of the output.
/// </summary>
public sealed class HelpView(Terminal terminal) : SynchronousCommandLineAction
{
    public override bool ClearsParseErrors => true;

    public override int Invoke(ParseResult parseResult)
    {
        Write(terminal.Out, parseResult.CommandResult.Command);
        return ExitCode.Success;
    }

    public static void Write(IAnsiConsole console, Command command)
    {
        var root = Root(command);
        var name = command == root ? "race" : $"race {command.Name}";
        var (summary, details) = Split(command.Description);
        console.WriteParts(
            (name, Theme.Command),
            (command == root ? $" {VersionView.Version}" : "", Theme.Muted),
            ($": {summary}", Theme.Plain)
        );
        if (details.Length > 0)
            console.WriteParts((details, Theme.Plain));
        console.WriteLine();

        var usage = command.Subcommands.Count > 0 ? $"{name} <command> [options]" : $"{name}{Arguments(command)} [options]";
        Section(console, "Usage", [(usage, "")]);
        Section(console, "Commands", [.. command.Subcommands.Select(sub => (sub.Name, Split(sub.Description).Summary))]);
        Section(
            console,
            "Arguments",
            [.. command.Arguments.Select(argument => ($"<{argument.Name}>", argument.Description ?? ""))]
        );
        var options = command.Options.Concat(command == root ? [] : root.Options.Where(option => option.Recursive));
        Section(console, "Options", [.. options.Select(option => (Names(option), option.Description ?? ""))]);
        Section(
            console,
            "Exit codes",
            [
                ($"{ExitCode.Success}", "success"),
                ($"{ExitCode.Failure}", "a file has errors, or a check failed"),
                ($"{ExitCode.Usage}", "the command line is wrong"),
                ($"{ExitCode.InternalError}", $"a bug in race: please report it at {RaceApp.IssuesUrl}"),
            ]
        );
        if (command == root)
            console.WriteParts(
                ("Run ", Theme.Muted),
                ("race <command> --help", Theme.Command),
                (" for the options of a command.", Theme.Muted)
            );
    }

    // A title, then one row per entry: its name, then its description in a column of its own. Rows are written as
    // lines rather than as a Spectre grid, which pads every cell and leaves spaces at the end of lines.
    static void Section(IAnsiConsole console, string title, List<(string Name, string Description)> rows)
    {
        if (rows.Count == 0)
            return;
        console.WriteParts((title + ":", Theme.Strong));
        var width = rows.Max(row => row.Name.Length) + 3;
        foreach (var (name, description) in rows)
            console.WriteParts(
                ("  " + (description.Length == 0 ? name : name.PadRight(width)), Theme.Command),
                (description, Theme.Plain)
            );
        console.WriteLine();
    }

    // A description is a summary line, shown in lists, then details, shown in the command's own help.
    static (string Summary, string Details) Split(string? description) =>
        (description ?? "").Split('\n', 2) is [var summary, var details] ? (summary, details) : (description ?? "", "");

    // ` [<paths>...]` for an argument that takes any number of values.
    static string Arguments(Command command) =>
        string.Concat(
            command.Arguments.Select(argument =>
                (argument.Arity.MinimumNumberOfValues, argument.Arity.MaximumNumberOfValues) switch
                {
                    (0, > 1) => $" [<{argument.Name}>...]",
                    (_, > 1) => $" <{argument.Name}>...",
                    (0, _) => $" [<{argument.Name}>]",
                    _ => $" <{argument.Name}>",
                }
            )
        );

    // `-h, --help`: the short forms written with a dash, then the name. `/h`, `-?` and `/?` work but are not shown.
    static string Names(Option option) =>
        string.Join(
            ", ",
            option.Aliases.Where(alias => alias.Length == 2 && alias[0] == '-' && alias[1] != '?').Append(option.Name)
        );

    static Command Root(Command command)
    {
        for (var symbol = command; ; )
        {
            if (symbol.Parents.OfType<Command>().FirstOrDefault() is not { } parent)
                return symbol;
            symbol = parent;
        }
    }
}
