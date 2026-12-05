namespace Cartable.Syntax.Green;

/// <summary>Whitespace, a line break or a comment, attached to the token before or after it.</summary>
internal sealed record GreenTrivia(SyntaxKind Kind, string Text);
