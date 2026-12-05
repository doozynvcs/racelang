namespace Cartable.Syntax;

/// <summary>
/// A tag: <c>@param name  text</c>. <see cref="Argument"/> is the parameter of <c>@param</c>, the variant of
/// <c>@fails</c> and the target of <c>@see</c>; <see cref="Span"/> covers the <c>@</c> and the tag's name.
/// </summary>
public sealed record DocTag(string Name, string? Argument, string Text, TextSpan Span, DocExample? Example);
