using System.Collections.Immutable;

namespace Cartable.Syntax;

/// <summary>
/// An <c>@example</c> (racedoc.md, section 4): its options (<c>no_run</c>, <c>fails(OutOfStock)</c>...), its title,
/// the code of its fence, and the text of its <c>output</c> fence. <see cref="Code"/> is null when no fence follows
/// the tag; <see cref="CodeSpan"/> then is the tag's span.
/// </summary>
public sealed record DocExample(ImmutableArray<string> Options, string Title, string? Code, TextSpan CodeSpan, string? Output);
