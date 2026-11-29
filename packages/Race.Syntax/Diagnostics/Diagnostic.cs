namespace Race.Syntax;

/// <summary>
/// A problem found in a source text. <see cref="Code"/> is a stable slug, such as <c>unterminated-text</c>; the
/// message says what is wrong and how to fix it, in Race terms (roadmap: errors are part of the product).
/// </summary>
public sealed record Diagnostic(string Code, string Message, TextSpan Span);
