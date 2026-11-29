using System.Globalization;
using Race.Syntax;
using Spectre.Console;

namespace Race.Cli.Output;

/// <summary>
/// The styles of the command line, in one place: red for errors, yellow for what needs attention, green for success,
/// blue for the frame of diagnostics, as in rustc and cargo. On a console without colors, every style is plain text.
/// </summary>
internal static class Theme
{
    public static readonly Style Plain = Style.Plain;
    public static readonly Style Strong = new(decoration: Decoration.Bold);
    public static readonly Style Muted = new(Color.Grey);
    public static readonly Style Error = new(Color.Red, decoration: Decoration.Bold);
    public static readonly Style Attention = new(Color.Yellow, decoration: Decoration.Bold);
    public static readonly Style Success = new(Color.Green, decoration: Decoration.Bold);
    public static readonly Style Frame = new(Color.DodgerBlue1, decoration: Decoration.Bold);
    public static readonly Style Path = new(Color.Aqua);
    public static readonly Style Command = new(Color.Aqua, decoration: Decoration.Bold);

    /// <summary>
    /// Writes one line of text made of styled pieces, aligned the way the language reads: on the right for a language
    /// written from right to left, in a terminal. The pieces wrap together, as one paragraph, when the line is longer
    /// than the window.
    /// </summary>
    public static void WriteParts(this IAnsiConsole console, params ReadOnlySpan<(string Text, Style Style)> pieces) =>
        Write(console, RightToLeft(console) ? Justify.Right : Justify.Left, pieces);

    /// <summary>Writes one line of code, such as a source line under a diagnostic: always from left to right.</summary>
    public static void WriteCode(this IAnsiConsole console, params ReadOnlySpan<(string Text, Style Style)> pieces) =>
        Write(console, Justify.Left, pieces);

    /// <summary>
    /// Writes a text of the language whose holes hold styled pieces: <c>Run {command} to format it.</c>, with the
    /// command in its own style. The holes come from the template, so each language puts them where it needs them.
    /// </summary>
    public static void WriteTemplate(
        this IAnsiConsole console,
        string template,
        Style style,
        params ReadOnlySpan<(string Name, string Text, Style Style)> holes
    )
    {
        var pieces = new List<(string, Style)>();
        var start = 0;
        for (var i = 0; i < template.Length; i++)
        {
            if (template[i] != '{')
                continue;
            foreach (var hole in holes)
            {
                if (string.CompareOrdinal(template, i, "{" + hole.Name + "}", 0, hole.Name.Length + 2) != 0)
                    continue;
                pieces.Add((template[start..i], style));
                pieces.Add((hole.Text, hole.Style));
                i += hole.Name.Length + 1;
                start = i + 1;
                break;
            }
        }
        pieces.Add((template[start..], style));
        console.WriteParts([.. pieces]);
    }

    /// <summary>
    /// Writes an error of the command line as the compiler writes its diagnostics (decision 0042):
    /// <c>error[unknown-command]: message  1101</c>, the code muted at the end, as no place line follows.
    /// </summary>
    public static void WriteError(this IAnsiConsole console, DiagnosticDescriptor code, string message) =>
        console.WriteParts(
            ($"{Localization.Ui.Text(Localization.UiText.ErrorLabel)}[{code.Slug}]", Error),
            (Localization.Ui.Text(Localization.UiText.LabelSeparator) + message, Strong),
            (CodeSeparator + code.Code, Muted)
        );

    /// <summary>What separates a code from the text before it: <see cref="DiagnosticFormatter.CodeSeparator"/>.</summary>
    public const string CodeSeparator = DiagnosticFormatter.CodeSeparator;

    /// <summary>The mark of a run that succeeded, and of one that failed: a check mark and a cross where they show.</summary>
    public static (string Success, string Failure) Marks(IAnsiConsole console) =>
        console.Profile.Capabilities.Unicode
            ? ("✓", "✗")
            : (Localization.Ui.Text(Localization.UiText.MarkSuccess), Localization.Ui.Text(Localization.UiText.MarkFailure));

    // Only a terminal has a width to align on; a file or a pipe keeps every line at its start.
    static bool RightToLeft(IAnsiConsole console) =>
        CultureInfo.CurrentUICulture.TextInfo.IsRightToLeft && console.Profile.Capabilities.Interactive;

    static void Write(IAnsiConsole console, Justify justify, ReadOnlySpan<(string Text, Style Style)> pieces)
    {
        var paragraph = new Paragraph { Justification = justify };
        foreach (var (text, style) in pieces)
            paragraph.Append(text, style);
        console.Write(paragraph);
        console.WriteLine();
    }
}
