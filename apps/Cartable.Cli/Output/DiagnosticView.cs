using System.Globalization;
using Cartable.Syntax;
using Spectre.Console;

namespace Cartable.Cli.Output;

/// <summary>
/// Shows a diagnostic in color, in the current UI language. Its layout comes from <see cref="DiagnosticFormatter"/>,
/// the one that tests/errors freezes, so the command line prints exactly the frozen text, colors aside.
/// </summary>
internal static class DiagnosticView
{
    public static void Write(IAnsiConsole console, Diagnostic diagnostic, string text, string path)
    {
        var lines = DiagnosticFormatter.Layout(diagnostic, text, path, CultureInfo.CurrentUICulture);
        for (var i = 0; i < lines.Length; i++)
        {
            (string, Style)[] pieces = [.. lines[i].Pieces.Select(piece => (piece.Text, StyleOf(piece.Style)))];
            // The message reads the way the language does; the location and the source are code.
            if (i == 0)
                console.WriteParts(pieces);
            else
                console.WriteCode(pieces);
        }
        console.WriteLine();
    }

    static Style StyleOf(DiagnosticStyle style) =>
        style switch
        {
            DiagnosticStyle.Error => Theme.Error,
            DiagnosticStyle.Message => Theme.Strong,
            DiagnosticStyle.Gutter => Theme.Frame,
            DiagnosticStyle.Marks => Theme.Error,
            DiagnosticStyle.Code => Theme.Muted,
            _ => Theme.Plain,
        };
}
