using System.Collections.Immutable;

namespace Race.Syntax.Green;

/// <summary>
/// A token with its trivia, without a position or a parent: a leaf of the green tree (decision 0030). Trailing trivia
/// is the rest of the token's line, line break included; leading trivia is everything before the token since the
/// previous token's trailing trivia: blank lines, comment lines, indentation.
/// </summary>
internal sealed class GreenToken(
    SyntaxKind kind,
    string text,
    ImmutableArray<GreenTrivia> leadingTrivia,
    ImmutableArray<GreenTrivia> trailingTrivia
)
{
    public SyntaxKind Kind => kind;

    /// <summary>The token's own text, empty for layout tokens and for tokens the source is missing.</summary>
    public string Text => text;

    public ImmutableArray<GreenTrivia> LeadingTrivia => leadingTrivia;

    public ImmutableArray<GreenTrivia> TrailingTrivia => trailingTrivia;

    public int LeadingWidth { get; } = leadingTrivia.Sum(t => t.Text.Length);

    /// <summary>The length of the token's text with its trivia.</summary>
    public int FullWidth { get; } =
        leadingTrivia.Sum(t => t.Text.Length) + text.Length + trailingTrivia.Sum(t => t.Text.Length);

    /// <summary>The token's text with its trivia: the exact source it was lexed from.</summary>
    public string ToFullString() =>
        string.Concat(leadingTrivia.Select(t => t.Text).Append(text).Concat(trailingTrivia.Select(t => t.Text)));

    public override string ToString() => text;
}
