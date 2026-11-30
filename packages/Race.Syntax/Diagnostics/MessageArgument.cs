using System.Globalization;

namespace Race.Syntax;

/// <summary>
/// A value of a diagnostic message: <see cref="Text"/> quoted from the source, the same in every language, or a
/// <see cref="Phrase"/> of the message catalog, such as "the end of the line", translated with the message.
/// </summary>
public readonly record struct MessageArgument(string Name, string Text, MessageId? Phrase = null)
{
    /// <summary>A value quoted from the source, the same in every language: <c>("found", "`;`")</c>.</summary>
    /// <param name="argument">The name of the hole it fills, and its text.</param>
    public static implicit operator MessageArgument((string Name, string Text) argument) => new(argument.Name, argument.Text);

    /// <summary>A phrase of the message catalog, written in the language of the message that holds it.</summary>
    /// <param name="name">The name of the hole it fills.</param>
    /// <param name="phrase">The phrase, such as <see cref="MessageId.PhraseEndOfLine"/>.</param>
    /// <returns>An argument whose <see cref="Text"/> is empty: the phrase gives its text.</returns>
    public static MessageArgument Of(string name, MessageId phrase) => new(name, "", phrase);

    /// <summary>The value in a language.</summary>
    public string ToString(CultureInfo culture) =>
        Phrase is { } phrase ? Languages.Format(Messages.Template(phrase, culture), culture) : Text;
}
