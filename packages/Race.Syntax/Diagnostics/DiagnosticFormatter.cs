using System.Collections.Immutable;
using System.Globalization;

namespace Race.Syntax;

/// <summary>
/// Lays out a diagnostic as the command line shows it: its slug and message, its place and code, then its source line
/// marked below (decision 0042). The layout is made of styled pieces, so that the command line colors it and tests
/// read it as plain text, from the same code. The label and the message are in the language asked for; the slug, the
/// code, the path and the source are the same in all.
/// </summary>
public static class DiagnosticFormatter
{
    /// <summary>What separates the code from the place before it, on the line of the place.</summary>
    public const string CodeSeparator = "  ";

    /// <summary>
    /// <code>
    /// error[declare-with-is]: Race declares a name with `is`, not `=`: write `mut total is ...`. ...
    ///  --> main.race:3:15  4501
    ///   |
    /// 3 |     mut total = 0
    ///   |               ^
    /// </code>
    /// </summary>
    public static ImmutableArray<DiagnosticLine> Layout(
        Diagnostic diagnostic,
        string text,
        string path,
        CultureInfo? culture = null
    )
    {
        culture ??= CultureInfo.CurrentUICulture;
        var start = Math.Min(diagnostic.Span.Start, text.Length);
        var lineStart = start == 0 ? 0 : text.LastIndexOf('\n', start - 1) + 1;
        var lineEnd = text.IndexOf('\n', start) is >= 0 and var end ? end : text.Length;
        // Tabs show as one space, so that the marks stay under their characters. A character that changes the direction
        // of the text shows as U+FFFD, so that it cannot reorder the line it is reported on (decision 0041).
        var line = string.Concat(
            text[lineStart..lineEnd]
                .TrimEnd('\r')
                .Select(c =>
                    c == '\t' ? ' '
                    : SyntaxFacts.IsTextDirectionCharacter(c) ? '�'
                    : c
                )
        );
        var column = start - lineStart;
        var marks = Math.Clamp(Math.Min(diagnostic.Span.Length, line.Length - column), 1, int.MaxValue);
        var number = (text.AsSpan(0, lineStart).Count('\n') + 1).ToString(CultureInfo.InvariantCulture);
        var gutter = new string(' ', number.Length);
        var label = Messages.Template(MessageId.ErrorLabel, culture);
        var separator = Messages.Template(MessageId.LabelSeparator, culture);
        return
        [
            new([
                new($"{label}[{diagnostic.Slug}]", DiagnosticStyle.Error),
                new(separator + diagnostic.GetMessage(culture), DiagnosticStyle.Message),
            ]),
            new([
                new($"{gutter}--> ", DiagnosticStyle.Gutter),
                new($"{path}:{number}:{column + 1}", DiagnosticStyle.Plain),
                new(CodeSeparator + diagnostic.Code, DiagnosticStyle.Code),
            ]),
            new([new($"{gutter} |", DiagnosticStyle.Gutter)]),
            new([new($"{number} | ", DiagnosticStyle.Gutter), new(line, DiagnosticStyle.Plain)]),
            new([
                new($"{gutter} | ", DiagnosticStyle.Gutter),
                new(new string(' ', column) + new string('^', marks), DiagnosticStyle.Marks),
            ]),
        ];
    }

    /// <summary>The layout of <see cref="Layout"/> as plain text, one line break after each line.</summary>
    /// <param name="diagnostic">A diagnostic of <paramref name="text"/>.</param>
    /// <param name="text">The source the diagnostic was found in.</param>
    /// <param name="path">The path to show, as the user typed it.</param>
    /// <param name="culture">The language of the message; the current UI language when null.</param>
    /// <returns>The lines of the diagnostic, as <c>tests/errors</c> freezes them.</returns>
    /// <example>
    /// <code>
    /// var source = "private fn main\n    total: int = 0\n";
    /// var diagnostic = SyntaxTree.Parse(source).Diagnostics[0];
    /// Console.Write(DiagnosticFormatter.Format(diagnostic, source, "main.race", CultureInfo.GetCultureInfo("en")));
    /// // error[declare-with-is]: Race declares a name with `is`, not `=`: write `total: int is ...`. ...
    /// //  --> main.race:2:16  4501
    /// </code>
    /// </example>
    public static string Format(Diagnostic diagnostic, string text, string path, CultureInfo? culture = null) =>
        string.Concat(Layout(diagnostic, text, path, culture).Select(line => line + "\n"));
}
