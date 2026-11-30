using System.Collections.Concurrent;
using System.Globalization;
using System.Text;
using Jeffijoe.MessageFormat;

namespace Race.Syntax;

/// <summary>
/// The languages Race speaks (decision 0038), and how a text is written in each (decision 0045): every text is an ICU
/// MessageFormat template, whose plurals, ordinals and choices follow the rules of CLDR for the language. No rule of a
/// language is written in the code, so adding a language is translating its resource files.
/// </summary>
public static class Languages
{
    /// <summary>English, the language of every text that has no translation, then French.</summary>
    public static IReadOnlyList<CultureInfo> Supported { get; } =
    [CultureInfo.GetCultureInfo("en"), CultureInfo.GetCultureInfo("fr")];

    /// <summary>
    /// The pseudo-language that accents and lengthens every text, to find a text that is not a resource or a layout
    /// that a longer translation breaks. Tests only: <c>race --lang</c> does not offer it.
    /// </summary>
    public static CultureInfo Accented { get; } = CultureInfo.GetCultureInfo("en-XA");

    /// <summary>
    /// The pseudo-language written from right to left, with the English texts: it checks the alignment and the
    /// isolation of values that a language such as Arabic or Hebrew needs. Tests only.
    /// </summary>
    public static CultureInfo RightToLeft { get; } = CultureInfo.GetCultureInfo("ar-XB");

    // A formatter keeps the templates it has parsed: one per language.
    static readonly ConcurrentDictionary<string, MessageFormatter> Formatters = new();

    // Each text value travels through the formatter as one private-use character, so that the pieces of the result can
    // be told apart; a template never holds one.
    const char FirstMarker = '';

    // FSI and PDI (UAX #9): a value inside a text written from right to left keeps its own direction.
    const string Isolate = "\u2068";
    const string EndIsolate = "\u2069";

    /// <summary>The language among <see cref="Supported"/> that a language falls back to, such as <c>fr</c> for <c>fr-CA</c>.</summary>
    /// <param name="culture">A language, by its BCP 47 tag.</param>
    /// <returns>The supported language, or null when <paramref name="culture"/> and its parents are none of them.</returns>
    public static CultureInfo? SupportedFor(CultureInfo culture)
    {
        for (var each = culture; each.Name.Length > 0; each = each.Parent)
            if (Supported.FirstOrDefault(language => language.Name == each.Name) is { } supported)
                return supported;
        return null;
    }

    /// <summary>
    /// Writes an ICU MessageFormat template in a language: <c>{name}</c> holes, <c>{count, plural, one {...} other
    /// {...}}</c>, <c>selectordinal</c> and <c>select</c>. Braces and <c>#</c> are written as text between single quotes:
    /// <c>'{'</c>; a lone apostrophe is text.
    /// </summary>
    /// <param name="template">The template, from a resource file.</param>
    /// <param name="culture">
    /// The language: the CLDR rules of the language it falls back to choose the plural forms, and its formats write the
    /// numbers.
    /// </param>
    /// <param name="arguments">
    /// The values of the holes: a <see cref="string"/> is a text, a number chooses a plural form, a <see cref="MessageKey"/>
    /// chooses a branch of a <c>select</c>.
    /// </param>
    /// <returns>The text.</returns>
    /// <example>
    /// <code>
    /// Languages.Format("{count, plural, one {# file} other {# files}}", CultureInfo.GetCultureInfo("en"), ("count", 2));
    /// // 2 files
    /// </code>
    /// </example>
    public static string Format(
        string template,
        CultureInfo culture,
        params ReadOnlySpan<(string Name, object Value)> arguments
    ) => string.Concat(FormatParts(template, culture, arguments).Select(part => part.Text));

    /// <summary>
    /// Writes a template as <see cref="Format"/> does, in pieces: the text of the template, with a null
    /// <c>Hole</c>, and the value of each text hole, with its name, so that the caller styles each piece.
    /// </summary>
    /// <param name="template">The template, from a resource file.</param>
    /// <param name="culture">The language.</param>
    /// <param name="arguments">The values of the holes, as for <see cref="Format"/>.</param>
    /// <returns>The pieces, in the order the language puts them.</returns>
    public static IReadOnlyList<(string Text, string? Hole)> FormatParts(
        string template,
        CultureInfo culture,
        params ReadOnlySpan<(string Name, object Value)> arguments
    )
    {
        var values = new Dictionary<string, object?>(arguments.Length);
        var texts = new List<(string Name, string Text)>();
        foreach (var (name, value) in arguments)
        {
            if (value is string text)
            {
                values[name] = ((char)(FirstMarker + texts.Count)).ToString();
                texts.Add((name, culture.TextInfo.IsRightToLeft ? Isolate + text + EndIsolate : text));
            }
            else
                values[name] = value;
        }

        // The plural rules are those of the language the template is written in: a Russian system shows the English
        // texts with English plurals. `#` writes the count in the current culture: the user's while formatting.
        var rules = SupportedFor(culture) ?? Supported[0];
        var previous = CultureInfo.CurrentCulture;
        CultureInfo.CurrentCulture = culture;
        string formatted;
        try
        {
            formatted = Formatters
                .GetOrAdd(rules.Name, _ => new MessageFormatter(culture: rules))
                .FormatMessage(template, values);
        }
        finally
        {
            CultureInfo.CurrentCulture = previous;
        }

        // The accented pseudo-language changes the text of the template, not the values: they are still markers.
        formatted = Pseudo(formatted, culture);
        var parts = new List<(string Text, string? Hole)>();
        var start = 0;
        for (var i = 0; i < formatted.Length; i++)
        {
            var index = formatted[i] - FirstMarker;
            if (index < 0 || index >= texts.Count)
                continue;
            if (i > start)
                parts.Add((formatted[start..i], null));
            parts.Add((texts[index].Text, texts[index].Name));
            start = i + 1;
        }
        if (start < formatted.Length)
            parts.Add((formatted[start..], null));
        return parts;
    }

    /// <summary>
    /// A text of the language as <see cref="Accented"/> shows it: its letters accented, outside the code between
    /// backticks, and a third longer. Any other language gives the text back.
    /// </summary>
    /// <param name="text">A text of a resource file.</param>
    /// <param name="culture">The language it is shown in.</param>
    public static string Pseudo(string text, CultureInfo culture)
    {
        if (culture.Name != Accented.Name)
            return text;
        var pseudo = new StringBuilder(text.Length * 4 / 3 + 2);
        var code = false;
        foreach (var c in text)
        {
            code ^= c == '`';
            var index = code ? -1 : Plain.IndexOf(c, StringComparison.Ordinal);
            pseudo.Append(index < 0 ? c : AccentedLetters[index]);
        }
        return pseudo.Append('·', text.Length / 3).ToString();
    }

    const string Plain = "aceinorsuyAEINOU";
    const string AccentedLetters = "àçéîñöŕšüýÀÉÎÑÖÜ";
}
