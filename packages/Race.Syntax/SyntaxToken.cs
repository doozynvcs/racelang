using Race.Syntax.Green;

namespace Race.Syntax;

/// <summary>A token of the red tree: a green token with its parent node and its position.</summary>
public readonly struct SyntaxToken
{
    internal SyntaxToken(SyntaxNode parent, GreenToken green, int position)
    {
        Parent = parent;
        Green = green;
        Position = position;
    }

    public SyntaxNode Parent { get; }

    internal GreenToken Green { get; }

    /// <summary>Where the token's full text starts, leading trivia included.</summary>
    public int Position { get; }

    public SyntaxKind Kind => Green.Kind;

    public string Text => Green.Text;

    public TextSpan Span => new(Position + Green.LeadingWidth, Green.Text.Length);

    public TextSpan FullSpan => new(Position, Green.FullWidth);

    public string ToFullString() => Green.ToFullString();

    public override string ToString() => Text;
}
