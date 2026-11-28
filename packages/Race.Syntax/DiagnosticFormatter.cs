namespace Race.Syntax;

/// <summary>Renders a diagnostic as the command line shows it: the message, then its source line marked below.</summary>
public static class DiagnosticFormatter
{
    /// <summary>
    /// <code>
    /// error[def-with-equals]: Race gives a value to a name with `as`, not `=`: write `def total as ...`.
    ///  --> main.race:3:15
    ///   |
    /// 3 |     def total = 0
    ///   |               ^
    /// </code>
    /// </summary>
    public static string Format(Diagnostic diagnostic, string text, string path)
    {
        var start = Math.Min(diagnostic.Span.Start, text.Length);
        var lineStart = start == 0 ? 0 : text.LastIndexOf('\n', start - 1) + 1;
        var lineEnd = text.IndexOf('\n', start) is >= 0 and var end ? end : text.Length;
        // Tabs show as one space, so that the marks stay under their characters.
        var line = text[lineStart..lineEnd].TrimEnd('\r').Replace('\t', ' ');
        var column = start - lineStart;
        var marks = new string('^', Math.Clamp(Math.Min(diagnostic.Span.Length, line.Length - column), 1, int.MaxValue));
        var number = text.AsSpan(0, lineStart).Count('\n') + 1;
        var gutter = new string(' ', number.ToString().Length);
        return $"error[{diagnostic.Code}]: {diagnostic.Message}\n"
            + $"{gutter}--> {path}:{number}:{column + 1}\n"
            + $"{gutter} |\n"
            + $"{number} | {line}\n"
            + $"{gutter} | {new string(' ', column)}{marks}\n";
    }
}
