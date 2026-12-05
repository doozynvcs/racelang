namespace Cartable.Syntax;

/// <summary>A piece of a <see cref="DiagnosticLine"/>.</summary>
public readonly record struct DiagnosticPiece(string Text, DiagnosticStyle Style);
