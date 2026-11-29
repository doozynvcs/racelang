namespace Race.Syntax;

/// <summary>What a piece of a diagnostic shows, which the command line turns into a color.</summary>
public enum DiagnosticStyle
{
    /// <summary>The source line and the location.</summary>
    Plain,

    /// <summary><c>error[code]</c></summary>
    Error,

    /// <summary>The message, after the code.</summary>
    Message,

    /// <summary>The arrow, the bars and the line number on the left.</summary>
    Gutter,

    /// <summary>The <c>^</c> marks under the source.</summary>
    Marks,
}
