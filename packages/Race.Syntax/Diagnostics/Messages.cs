using System.Globalization;
using System.Resources;

namespace Race.Syntax;

/// <summary>
/// The texts of the compiler's messages in every language (decisions 0038, 0045): <c>Resources/Messages.resx</c> in
/// English, and a satellite assembly for each translation, chosen by <c>race --lang</c>, <c>RACE_LANG</c> or the system.
/// Each text is an ICU MessageFormat template (<see cref="Languages.Format"/>).
/// </summary>
internal static class Messages
{
    internal static readonly ResourceManager Resources = new("Race.Syntax.Resources.Messages", typeof(Messages).Assembly);

    /// <summary>The template of a message, in a language or else in English.</summary>
    public static string Template(MessageId message, CultureInfo culture) =>
        Resources.GetString(message.ToString(), culture)
        ?? throw new InvalidOperationException($"The message {message} is missing from Resources/Messages.resx.");

    /// <summary>A message in a language, its holes filled with its arguments in that language.</summary>
    public static string Format(MessageId message, CultureInfo culture, IEnumerable<MessageArgument> arguments) =>
        Languages.Format(Template(message, culture), culture, [.. Values(arguments, culture)]);

    /// <summary>
    /// The values of the holes of a message: the text of each argument and, for a phrase, its gender in the language
    /// as <c>{name}_gender</c>, from the key <c>Phrase..._gender</c> or else <c>other</c>, so that a language can agree
    /// with it.
    /// </summary>
    internal static IEnumerable<(string Name, object Value)> Values(IEnumerable<MessageArgument> arguments, CultureInfo culture)
    {
        foreach (var argument in arguments)
        {
            yield return (argument.Name, argument.IsKey ? new MessageKey(argument.Text) : argument.ToString(culture));
            if (argument.Phrase is { } phrase)
                yield return (
                    argument.Name + "_gender",
                    new MessageKey(Resources.GetString($"{phrase}_gender", culture) ?? "other")
                );
        }
    }
}
