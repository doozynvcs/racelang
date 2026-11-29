using System.Globalization;
using Race.Cli.Output;

namespace Race.Cli.Commands.Fmt;

/// <summary>
/// The output of <c>race fmt</c>: a line for each file it changed or would change, the errors of each file that has
/// some, then one summary line with the time it took.
/// </summary>
public static class FmtReport
{
    public static void WriteFile(Terminal terminal, FormattedFile file)
    {
        switch (file.Outcome)
        {
            case FileOutcome.Formatted:
                terminal.Out.WriteParts(("  formatted      ", Theme.Success), (file.Path, Theme.Path));
                break;
            case FileOutcome.NotFormatted:
                terminal.Out.WriteParts(("  not formatted  ", Theme.Attention), (file.Path, Theme.Path));
                break;
            case FileOutcome.HasErrors:
                foreach (var diagnostic in file.Diagnostics)
                    DiagnosticView.Write(terminal.Error, diagnostic, file.Text, file.Path);
                break;
            case FileOutcome.Failed:
                terminal.Error.WriteParts(
                    ("error", Theme.Error),
                    (": cannot format ", Theme.Strong),
                    (file.Path, Theme.Path),
                    ($": {file.Failure}", Theme.Strong)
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
            terminal.Out.WriteParts((success, Theme.Success), (" No .race file to format.", Theme.Plain));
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
            failed > 0 ? $"{Files(failed)} could not be read or written" : null,
            errors > 0 ? $"{Files(errors)} with errors left unchanged" : null,
            notFormatted > 0 ? $"{Files(notFormatted)} not formatted" : null,
            formatted > 0 ? $"formatted {Files(formatted)}" : null,
            unchanged > 0 ? $"{(unchanged == files.Count ? Files(unchanged) : unchanged)} already formatted" : null,
        ];
        var summary = string.Join(", ", parts.OfType<string>());
        var problem = failed + errors + notFormatted > 0;
        terminal.Out.WriteParts(
            (problem ? failure : success, problem ? Theme.Error : Theme.Success),
            (" " + char.ToUpperInvariant(summary[0]) + summary[1..], Theme.Strong),
            ($" ({elapsed.TotalSeconds.ToString("0.00", CultureInfo.InvariantCulture)}s)", Theme.Muted)
        );
        if (notFormatted > 0)
            terminal.Out.WriteParts(
                ("Run ", Theme.Muted),
                ("race fmt", Theme.Command),
                (notFormatted == 1 ? " to format it." : " to format them.", Theme.Muted)
            );
    }

    static string Files(int count) => count == 1 ? "1 file" : $"{count} files";
}
