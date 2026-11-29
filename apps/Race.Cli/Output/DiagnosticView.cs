using Race.Syntax;
using Spectre.Console;

namespace Race.Cli.Output;

/// <summary>
/// Shows a diagnostic in color. Its layout comes from <see cref="DiagnosticFormatter"/>, the one that tests/errors
/// freezes, so the command line prints exactly the frozen text, colors aside.
/// </summary>
public static class DiagnosticView
{
    public static void Write(IAnsiConsole console, Diagnostic diagnostic, string text, string path)
    {
        foreach (var line in DiagnosticFormatter.Layout(diagnostic, text, path))
            console.WriteParts([.. line.Pieces.Select(piece => (piece.Text, StyleOf(piece.Style)))]);
        console.WriteLine();
    }

    static Style StyleOf(DiagnosticStyle style) =>
        style switch
        {
            DiagnosticStyle.Error => Theme.Error,
            DiagnosticStyle.Message => Theme.Strong,
            DiagnosticStyle.Gutter => Theme.Frame,
            DiagnosticStyle.Marks => Theme.Error,
            _ => Theme.Plain,
        };
}
