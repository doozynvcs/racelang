namespace Cartable.Syntax;

/// <summary>What a piece of a diagnostic shows, which the command line turns into a color.</summary>
public enum DiagnosticStyle
{
    /// <summary>The source line and the location.</summary>
    Plain,

    /// <summary><c>error[slug]</c></summary>
    Error,

    /// <summary>The message, after the slug.</summary>
    Message,

    /// <summary>The arrow, the bars and the line number on the left.</summary>
    Gutter,

    /// <summary>The <c>^</c> marks under the source.</summary>
    Marks,

    /// <summary>The code, after the place: there to find the entry, not to read first.</summary>
    Code,
}
