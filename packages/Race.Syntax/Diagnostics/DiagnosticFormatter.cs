using System.Collections.Immutable;

namespace Race.Syntax;

/// <summary>
/// Lays out a diagnostic as the command line shows it: the message, then its source line marked below. The layout is
/// made of styled pieces, so that the command line colors it and tests read it as plain text, from the same code.
/// </summary>
public static class DiagnosticFormatter
{
    /// <summary>
    /// <code>
    /// error[declare-with-is]: Race declares a name with `is`, not `=`: write `mut total is ...`. ...
    ///  --> main.race:3:15
    ///   |
    /// 3 |     mut total = 0
    ///   |               ^
    /// </code>
    /// </summary>
    public static ImmutableArray<DiagnosticLine> Layout(Diagnostic diagnostic, string text, string path)
    {
        var start = Math.Min(diagnostic.Span.Start, text.Length);
        var lineStart = start == 0 ? 0 : text.LastIndexOf('\n', start - 1) + 1;
        var lineEnd = text.IndexOf('\n', start) is >= 0 and var end ? end : text.Length;
        // Tabs show as one space, so that the marks stay under their characters.
        var line = text[lineStart..lineEnd].TrimEnd('\r').Replace('\t', ' ');
        var column = start - lineStart;
        var marks = Math.Clamp(Math.Min(diagnostic.Span.Length, line.Length - column), 1, int.MaxValue);
        var number = (text.AsSpan(0, lineStart).Count('\n') + 1).ToString();
        var gutter = new string(' ', number.Length);
        return
        [
            new([
                new($"error[{diagnostic.Code}]", DiagnosticStyle.Error),
                new($": {diagnostic.Message}", DiagnosticStyle.Message),
            ]),
            new([new($"{gutter}--> ", DiagnosticStyle.Gutter), new($"{path}:{number}:{column + 1}", DiagnosticStyle.Plain)]),
            new([new($"{gutter} |", DiagnosticStyle.Gutter)]),
            new([new($"{number} | ", DiagnosticStyle.Gutter), new(line, DiagnosticStyle.Plain)]),
            new([
                new($"{gutter} | ", DiagnosticStyle.Gutter),
                new(new string(' ', column) + new string('^', marks), DiagnosticStyle.Marks),
            ]),
        ];
    }

    /// <summary>The layout of <see cref="Layout"/> as plain text, one line break after each line.</summary>
    public static string Format(Diagnostic diagnostic, string text, string path) =>
        string.Concat(Layout(diagnostic, text, path).Select(line => line + "\n"));
}
