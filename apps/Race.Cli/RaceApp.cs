using System.CommandLine;
using System.CommandLine.Help;
using Race.Cli.Commands.Fmt;
using Race.Cli.Output;

namespace Race.Cli;

/// <summary>
/// The <c>race</c> command: its command tree, the parsing of the command line, and the exit code (decision 0035).
/// P1 ships <c>race fmt</c>; <c>new</c>, <c>build</c>, <c>run</c>, <c>check</c>, <c>test</c> and <c>clean</c> come with
/// P4. Each command is a folder of <c>Commands/</c>, with the command line it accepts and the code that runs it.
/// </summary>
public static class RaceApp
{
    public const string IssuesUrl = "https://github.com/doozynvcs/racelang/issues";

    public static int Run(string[] args, Terminal terminal)
    {
        var root = new RootCommand("The Race compiler: formats, checks and builds .race programs.");
        root.Subcommands.Add(FmtCommand.Create(terminal));
        foreach (var option in root.Options)
        {
            if (option is HelpOption help)
                help.Action = new HelpView(terminal);
            else if (option is VersionOption version)
                version.Action = new VersionView(terminal);
        }

        var result = root.Parse(args);
        if (result.Errors.Count > 0)
            return UsageError(result, terminal);
        try
        {
            return result.Invoke(new InvocationConfiguration { EnableDefaultExceptionHandler = false });
        }
        catch (Exception exception)
        {
            terminal.Error.WriteParts(("error", Theme.Error), (": race stopped on an internal error.", Theme.Strong));
            terminal.Error.WriteParts(($"This is a bug in race: please report it at {IssuesUrl}.", Theme.Plain));
            terminal.Error.WriteParts(($"{exception.GetType().Name}: {exception.Message}", Theme.Muted));
            return ExitCode.InternalError;
        }
    }

    // `race` alone shows the commands; any other mistake is shown with where to find the right form.
    static int UsageError(ParseResult result, Terminal terminal)
    {
        var command = result.CommandResult.Command;
        if (result.Tokens.Count == 0)
        {
            HelpView.Write(terminal.Error, command);
            return ExitCode.Usage;
        }
        // `race build`: one clear message, rather than "no command" and "unrecognized argument".
        IEnumerable<string> errors =
            command is RootCommand && result.UnmatchedTokens is [var word, ..]
                ? [$"'{word}' is not a race command."]
                : result.Errors.Select(error => error.Message);
        foreach (var error in errors)
            terminal.Error.WriteParts(("error", Theme.Error), (": " + error, Theme.Strong));
        var help = command is RootCommand ? "race --help" : $"race {command.Name} --help";
        terminal.Error.WriteParts(("Run ", Theme.Muted), (help, Theme.Command), (" to see what it accepts.", Theme.Muted));
        return ExitCode.Usage;
    }
}
