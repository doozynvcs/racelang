using System.Globalization;

namespace Race.Syntax;

/// <summary>
/// A value of a diagnostic message: <see cref="Text"/> quoted from the source, the same in every language, or a
/// <see cref="Phrase"/> of the message catalog, such as "the end of the line", translated with the message.
/// </summary>
public readonly record struct MessageArgument(string Name, string Text, MessageId? Phrase = null)
{
    public static implicit operator MessageArgument((string Name, string Text) argument) => new(argument.Name, argument.Text);

    public static MessageArgument Of(string name, MessageId phrase) => new(name, "", phrase);

    /// <summary>The value in a language.</summary>
    public string ToString(CultureInfo culture) => Phrase is { } phrase ? Messages.Template(phrase, culture) : Text;
}
