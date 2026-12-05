using Cartable.Syntax.Green;

namespace Cartable.Syntax;

/// <summary>A token of the red tree: a green token with its parent node and its position.</summary>
public readonly struct SyntaxToken
{
    internal SyntaxToken(SyntaxNode parent, GreenToken green, int position)
    {
        Parent = parent;
        Green = green;
        Position = position;
    }

    /// <summary>The node that holds the token; for an element of a list, the node that holds the list.</summary>
    public SyntaxNode Parent { get; }

    internal GreenToken Green { get; }

    /// <summary>Where the token's full text starts, leading trivia included.</summary>
    public int Position { get; }

    /// <summary>What the token is: a keyword, an operator, a literal, a name, or a layout token.</summary>
    public SyntaxKind Kind => Green.Kind;

    /// <summary>The token's own text, without trivia; empty for a layout token and for a token the source is missing.</summary>
    public string Text => Green.Text;

    /// <summary>Where the token's own text is, without its trivia.</summary>
    public TextSpan Span => new(Position + Green.LeadingWidth, Green.Text.Length);

    /// <summary>Where the token is with its trivia: the spaces, comments and line breaks around it.</summary>
    public TextSpan FullSpan => new(Position, Green.FullWidth);

    /// <summary>The exact source of the token, trivia included.</summary>
    public string ToFullString() => Green.ToFullString();

    /// <summary>The token's own text, as <see cref="Text"/>.</summary>
    public override string ToString() => Text;
}
