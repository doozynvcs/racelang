using System.Collections.Immutable;

namespace Cartable.Syntax;

/// <summary>A line of a laid-out diagnostic: pieces of text, each with its style.</summary>
public sealed record DiagnosticLine(ImmutableArray<DiagnosticPiece> Pieces)
{
    /// <summary>The line as plain text.</summary>
    public override string ToString() => string.Concat(Pieces.Select(piece => piece.Text));
}
