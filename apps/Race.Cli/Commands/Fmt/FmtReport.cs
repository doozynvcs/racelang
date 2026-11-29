using System.Globalization;
using Race.Cli.Localization;
using Race.Cli.Output;
using Race.Syntax;

namespace Race.Cli.Commands.Fmt;

/// <summary>
/// The output of <c>race fmt</c>, in the current UI language: a line for each file it changed or would change, the
/// errors of each file that has some, then one summary line with the time it took.
/// </summary>
internal static class FmtReport
{
    public static void WriteFile(Terminal terminal, FormattedFile file)
    {
        switch (file.Outcome)
        {
            case FileOutcome.Formatted:
                terminal.Out.WriteParts((Label(UiText.FmtFormatted), Theme.Success), (file.Path, Theme.Path));
                break;
            case FileOutcome.NotFormatted:
                terminal.Out.WriteParts((Label(UiText.FmtNotFormatted), Theme.Attention), (file.Path, Theme.Path));
                break;
            case FileOutcome.HasErrors:
                foreach (var diagnostic in file.Diagnostics)
                    DiagnosticView.Write(terminal.Error, diagnostic, file.Text, file.Path);
                break;
            case FileOutcome.Failed:
                terminal.Error.WriteTemplate(
                    "{label}" + Ui.Text(UiText.LabelSeparator) + Ui.Text(UiText.FmtCannotFormat) + "{code}",
                    Theme.Strong,
                    ("label", $"{Ui.Text(UiText.ErrorLabel)}[{file.Failure?.Code.Slug}]", Theme.Error),
                    ("code", Theme.CodeSeparator + file.Failure?.Code.Code, Theme.Muted),
                    ("path", file.Path, Theme.Path),
                    ("reason", file.Failure?.Reason ?? "", Theme.Strong)
                );
                break;
        }
    }

    // `✓ Formatted 2 files, 31 already formatted (0.18s)`, or `✗ 1 file with errors left unchanged, ...`.
    public static void WriteSummary(Terminal terminal, IReadOnlyList<FormattedFile> files, TimeSpan elapsed)
    {
        var (success, failure) = Theme.Marks(terminal.Out);
        if (files.Count == 0)
        {
            terminal.Out.WriteParts((success + " ", Theme.Success), (Ui.Text(UiText.FmtNoFile), Theme.Plain));
            return;
        }
        int Count(FileOutcome outcome) => files.Count(file => file.Outcome == outcome);
        var (failed, errors, notFormatted, formatted, unchanged) = (
            Count(FileOutcome.Failed),
            Count(FileOutcome.HasErrors),
            Count(FileOutcome.NotFormatted),
            Count(FileOutcome.Formatted),
            Count(FileOutcome.Unchanged)
        );
        string?[] parts =
        [
            failed > 0 ? Ui.Count(failed, UiText.SummaryFailedOne, UiText.SummaryFailedOther) : null,
            errors > 0 ? Ui.Count(errors, UiText.SummaryErrorsOne, UiText.SummaryErrorsOther) : null,
            notFormatted > 0 ? Ui.Count(notFormatted, UiText.SummaryNotFormattedOne, UiText.SummaryNotFormattedOther) : null,
            formatted > 0 ? Ui.Count(formatted, UiText.SummaryFormattedOne, UiText.SummaryFormattedOther) : null,
            unchanged == files.Count ? Ui.Count(unchanged, UiText.SummaryUnchangedAloneOne, UiText.SummaryUnchangedAloneOther)
            : unchanged > 0 ? Ui.Count(unchanged, UiText.SummaryUnchangedOne, UiText.SummaryUnchangedOther)
            : null,
        ];
        var summary = string.Join(", ", parts.OfType<string>());
        var seconds = elapsed.TotalSeconds.ToString("0.00", CultureInfo.CurrentCulture);
        var problem = failed + errors + notFormatted > 0;
        terminal.Out.WriteParts(
            (problem ? failure : success, problem ? Theme.Error : Theme.Success),
            (" " + char.ToUpper(summary[0], CultureInfo.CurrentUICulture) + summary[1..], Theme.Strong),
            (" " + Ui.Text(UiText.SummaryElapsed, ("seconds", seconds)), Theme.Muted)
        );
        if (notFormatted > 0)
            terminal.Out.WriteTemplate(
                Ui.Text(
                    Languages.IsSingular(notFormatted, CultureInfo.CurrentUICulture)
                        ? UiText.HintFormatOne
                        : UiText.HintFormatOther
                ),
                Theme.Muted,
                ("command", "race fmt", Theme.Command)
            );
    }

    // `  formatted      path`: the labels of the language padded to the longest, so that the paths line up.
    static string Label(UiText label)
    {
        var width = Math.Max(Ui.Text(UiText.FmtFormatted).Length, Ui.Text(UiText.FmtNotFormatted).Length) + 2;
        return "  " + Ui.Text(label).PadRight(width);
    }
}
