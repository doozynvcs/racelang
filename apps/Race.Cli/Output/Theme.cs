using Spectre.Console;

namespace Race.Cli.Output;

/// <summary>
/// The styles of the command line, in one place: red for errors, yellow for what needs attention, green for success,
/// blue for the frame of diagnostics, as in rustc and cargo. On a console without colors, every style is plain text.
/// </summary>
public static class Theme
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
    /// Writes one line made of styled pieces. The pieces wrap together, as one paragraph, when the line is longer
    /// than the window.
    /// </summary>
    public static void WriteParts(this IAnsiConsole console, params ReadOnlySpan<(string Text, Style Style)> pieces)
    {
        var paragraph = new Paragraph();
        foreach (var (text, style) in pieces)
            paragraph.Append(text, style);
        console.Write(paragraph);
        console.WriteLine();
    }

    /// <summary>The mark of a run that succeeded, and of one that failed: a check mark and a cross where they show.</summary>
    public static (string Success, string Failure) Marks(IAnsiConsole console) =>
        console.Profile.Capabilities.Unicode ? ("✓", "✗") : ("ok:", "error:");
}
