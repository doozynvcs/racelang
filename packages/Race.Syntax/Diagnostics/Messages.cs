using System.Globalization;
using System.Resources;

namespace Race.Syntax;

/// <summary>
/// The texts of the compiler's messages in every language (decision 0038): <c>Resources/Messages.resx</c> in English,
/// and a satellite assembly for each translation, chosen by the system language or <c>race --lang</c>.
/// </summary>
internal static class Messages
{
    internal static readonly ResourceManager Resources = new("Race.Syntax.Resources.Messages", typeof(Messages).Assembly);

    /// <summary>The template of a message, with its <c>{name}</c> holes, in a language or else in English.</summary>
    public static string Template(MessageId message, CultureInfo culture) =>
        Resources.GetString(message.ToString(), culture)
        ?? throw new InvalidOperationException($"The message {message} is missing from Resources/Messages.resx.");

    /// <summary>A message in a language, its holes filled with its arguments in that language.</summary>
    public static string Format(MessageId message, CultureInfo culture, IEnumerable<MessageArgument> arguments) =>
        Languages.Fill(
            Template(message, culture),
            [.. arguments.Select(argument => (argument.Name, argument.ToString(culture)))]
        );
}
