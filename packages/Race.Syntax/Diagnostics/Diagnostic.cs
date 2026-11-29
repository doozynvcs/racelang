using System.Collections.Immutable;
using System.Globalization;

namespace Race.Syntax;

/// <summary>
/// A problem found in a source text. <see cref="Code"/> is a stable slug in English, such as
/// <c>unterminated-text</c>, the same in every language. The message says what is wrong and how to fix it, in Race
/// terms (roadmap: errors are part of the product); it is written when it is shown, in the language asked for
/// (decision 0038), from <see cref="Message"/> and its <see cref="Arguments"/>.
/// </summary>
public sealed record Diagnostic(string Code, MessageId Message, ImmutableArray<MessageArgument> Arguments, TextSpan Span)
{
    /// <summary>The message in a language, or in the current UI language.</summary>
    public string GetMessage(CultureInfo? culture = null) =>
        Messages.Format(Message, culture ?? CultureInfo.CurrentUICulture, Arguments);
}
