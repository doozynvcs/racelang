namespace Cartable.Syntax;

/// <summary><c>[Inventory.take]</c>, or <c>[label](target)</c>; the label of the first form is its target.</summary>
public sealed record DocLink(string Label, string Target, TextSpan Span);
