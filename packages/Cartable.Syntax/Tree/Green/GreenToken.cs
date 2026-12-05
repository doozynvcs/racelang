using System.Collections.Immutable;
using System.Text;

namespace Cartable.Syntax.Green;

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

    public int LeadingWidth { get; } = Width(leadingTrivia);

    public override int FullWidth { get; } = Width(leadingTrivia) + text.Length + Width(trailingTrivia);

    // A loop, not Enumerable.Sum, which boxes the array and allocates an enumerator for every token.
    static int Width(ImmutableArray<GreenTrivia> trivia)
    {
        var width = 0;
        foreach (var item in trivia)
            width += item.Text.Length;
        return width;
    }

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
