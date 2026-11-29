using System.CommandLine;
using System.CommandLine.Invocation;
using Race.Cli.Localization;
using Spectre.Console;

namespace Race.Cli.Output;

/// <summary>
/// <c>race --help</c> and <c>race fmt --help</c>: the usage, the commands, arguments and options with their
/// descriptions, and the exit codes, in aligned columns, in the current UI language. It replaces the help of
/// System.CommandLine so that the help looks like the rest of the output.
/// </summary>
internal sealed class HelpView(Terminal terminal) : SynchronousCommandLineAction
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
        console.WriteTemplate(
            Ui.Text(UiText.HelpTitle),
            Theme.Plain,
            ("command", name, Theme.Command),
            ("version", command == root ? $" {VersionView.Version}" : "", Theme.Muted),
            ("description", summary, Theme.Plain)
        );
        if (details.Length > 0)
            console.WriteParts((details, Theme.Plain));
        console.WriteLine();

        var (commandName, optionsName) = (Ui.Text(UiText.HelpCommandName), Ui.Text(UiText.HelpOptionsName));
        var usage =
            command.Subcommands.Count > 0
                ? $"{name} <{commandName}> [{optionsName}]"
                : $"{name}{Arguments(command)} [{optionsName}]";
        Section(console, UiText.HelpUsage, [(usage, "")]);
        Section(
            console,
            UiText.HelpCommands,
            [.. command.Subcommands.Select(subcommand => (subcommand.Name, Split(subcommand.Description).Summary))]
        );
        Section(
            console,
            UiText.HelpArguments,
            [.. command.Arguments.Select(argument => ($"<{HelpName(argument)}>", argument.Description ?? ""))]
        );
        var options = command.Options.Concat(command == root ? [] : root.Options.Where(option => option.Recursive));
        Section(console, UiText.HelpOptions, [.. options.Select(option => (Names(option), option.Description ?? ""))]);
        Section(
            console,
            UiText.HelpExitCodes,
            [
                ($"{ExitCode.Success}", Ui.Text(UiText.ExitSuccess)),
                ($"{ExitCode.Failure}", Ui.Text(UiText.ExitFailure)),
                ($"{ExitCode.Usage}", Ui.Text(UiText.ExitUsage)),
                ($"{ExitCode.InternalError}", Ui.Text(UiText.ExitBug, ("url", RaceApp.IssuesUrl))),
            ]
        );
        if (command == root)
            console.WriteTemplate(
                Ui.Text(UiText.HelpMore),
                Theme.Muted,
                ("command", $"race <{commandName}> --help", Theme.Command)
            );
    }

    // A title, then one row per entry: its name, then its description in a column of its own. Rows are written as
    // lines rather than as a Spectre grid, which pads every cell and leaves spaces at the end of lines.
    static void Section(IAnsiConsole console, UiText title, List<(string Name, string Description)> rows)
    {
        if (rows.Count == 0)
            return;
        console.WriteParts((Ui.Text(title) + Ui.Text(UiText.LabelSeparator).TrimEnd(), Theme.Strong));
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
                    (0, > 1) => $" [<{HelpName(argument)}>...]",
                    (_, > 1) => $" <{HelpName(argument)}>...",
                    (0, _) => $" [<{HelpName(argument)}>]",
                    _ => $" <{HelpName(argument)}>",
                }
            )
        );

    // The name of an argument in the language of the help, `<chemins>` in French.
    static string HelpName(Argument argument) => argument.HelpName ?? argument.Name;

    // `-h, --help`: the short forms written with a dash, then the name, then `<value>` for an option that takes one.
    // `/h`, `-?` and `/?` work but are not shown.
    static string Names(Option option) =>
        string.Join(
            ", ",
            option.Aliases.Where(alias => alias.Length == 2 && alias[0] == '-' && alias[1] != '?').Append(option.Name)
        ) + (option.HelpName is { } value ? $" <{value}>" : "");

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
