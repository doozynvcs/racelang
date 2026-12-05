using Cartable.Syntax.Green;

namespace Cartable.Syntax;

/// <summary>The red node of a list. Its typed views are <see cref="SyntaxList{T}"/> and its siblings.</summary>
internal sealed class SyntaxListNode(GreenNode green, SyntaxNode? parent, int position) : SyntaxNode(green, parent, position);
