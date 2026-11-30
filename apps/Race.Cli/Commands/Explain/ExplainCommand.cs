using System.CommandLine;
using Race.Cli.Localization;
using Race.Cli.Output;
using Race.Syntax;
using Spectre.Console;

namespace Race.Cli.Commands.Explain;

/// <summary>
/// <c>race explain &lt;diagnostic&gt;</c>: what a diagnostic means, why it is a problem and how to fix it, with an
/// example (decision 0042). It takes a name, <c>declare-with-is</c>, or a code, <c>4501</c>, in any case.
/// </summary>
internal static class ExplainCommand
{
    public static Command Create(Terminal terminal)
    {
        var code = new Argument<string>("diagnostic")
        {
            Description = Ui.Text(UiText.ExplainCodeArgument),
            HelpName = Ui.Text(UiText.ExplainCodeName),
        };
        code.Validators.Add(result =>
        {
            if (result.GetValueOrDefault<string>() is { } value && DiagnosticCatalog.Find(value) is null)
                RaceApp.AddError(
                    result,
                    DiagnosticCatalog.UnknownDiagnostic,
                    Ui.Text(UiText.UnknownDiagnostic, ("code", value))
                );
        });

        var command = new Command("explain", Ui.Text(UiText.ExplainDescription));
        command.Arguments.Add(code);
        // The validator above refused any code that the catalog does not have.
        command.SetAction(result => Run(terminal, DiagnosticCatalog.Find(result.GetValue(code)!)!));
        return command;
    }

    static int Run(Terminal terminal, DiagnosticDescriptor entry)
    {
        var console = terminal.Out;
        // A key, not a word: each language agrees its status with the severity (decision 0045).
        var severity = new MessageKey(entry.Severity == DiagnosticSeverity.Error ? "error" : "warning");
        var status = entry.Status switch
        {
            DiagnosticStatus.Implemented => Ui.Text(UiText.ExplainImplemented, ("severity", severity)),
            DiagnosticStatus.Planned => Ui.Text(UiText.ExplainPlanned, ("severity", severity), ("phase", entry.Phase)),
            _ => Ui.Text(UiText.ExplainRemoved, ("severity", severity), ("version", entry.RemovedIn ?? "")),
        };
        console.WriteParts((entry.Slug, Theme.Command), (Theme.CodeSeparator + entry.Code, Theme.Muted));
        console.WriteParts((status, Theme.Muted));
        console.WriteLine();
        console.WriteParts((entry.Explain(), Theme.Plain));
        WriteExample(console, UiText.ExplainWrong, entry.Wrong);
        WriteExample(console, UiText.ExplainRight, entry.Right);
        return ExitCode.Success;
    }

    // `Wrong:` or `Right:`, then the code, indented, from left to right in every language.
    static void WriteExample(IAnsiConsole console, UiText title, string? code)
    {
        if (code is null)
            return;
        console.WriteLine();
        console.WriteParts((Ui.Text(title), Theme.Strong));
        foreach (var line in code.Split('\n'))
            console.WriteCode(("    " + line, Theme.Plain));
    }
}
