using System.Collections.Immutable;
using System.Text;

namespace Race.Syntax.Green;

/// <summary>
/// A token with its trivia: a leaf of the green tree. Trailing trivia is the rest of the token's line, line break
/// included; leading trivia is everything before the token since the previous token's trailing trivia: blank lines,
/// comment lines, indentation.
/// </summary>
internal sealed class GreenToken(
    SyntaxKind kind,
    string text,
    ImmutableArray<GreenTrivia> leadingTrivia,
    ImmutableArray<GreenTrivia> trailingTrivia
) : GreenElement(kind)
{
    /// <summary>The token's own text, empty for layout tokens and for tokens the source is missing.</summary>
    public string Text => text;

    public ImmutableArray<GreenTrivia> LeadingTrivia => leadingTrivia;

    public ImmutableArray<GreenTrivia> TrailingTrivia => trailingTrivia;

    public int LeadingWidth { get; } = leadingTrivia.Sum(t => t.Text.Length);

    public override int FullWidth { get; } =
        leadingTrivia.Sum(t => t.Text.Length) + text.Length + trailingTrivia.Sum(t => t.Text.Length);

    public override void WriteTo(StringBuilder builder)
    {
        foreach (var trivia in leadingTrivia)
            builder.Append(trivia.Text);
        builder.Append(text);
        foreach (var trivia in trailingTrivia)
            builder.Append(trivia.Text);
    }

    public override string ToString() => text;
}
