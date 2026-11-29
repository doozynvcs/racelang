using System.Globalization;
using System.Text;

namespace Race.Syntax;

/// <summary>
/// The languages Race speaks (decision 0038), and the rules its texts share in every language: how a template is filled
/// and when a count takes the singular.
/// </summary>
public static class Languages
{
    /// <summary>English, the language of every text that has no translation, then French.</summary>
    public static IReadOnlyList<CultureInfo> Supported { get; } =
    [CultureInfo.GetCultureInfo("en"), CultureInfo.GetCultureInfo("fr")];

    /// <summary>
    /// Fills the <c>{name}</c> holes of a template with their values. A brace that does not start the hole of an
    /// argument stays as it is, so templates show code such as <c>{x}</c> and <c>{{</c> without escapes.
    /// </summary>
    public static string Fill(string template, params ReadOnlySpan<(string Name, string Value)> arguments)
    {
        // One pass over the template: a value that holds `{name}`, such as quoted code, is never filled in its turn.
        var text = new StringBuilder(template.Length);
        for (var i = 0; i < template.Length; i++)
        {
            var close = template[i] == '{' ? template.IndexOf('}', i + 1) : -1;
            var value = close < 0 ? null : Lookup(arguments, template.AsSpan(i + 1, close - i - 1));
            if (value is null)
                text.Append(template[i]);
            else
            {
                text.Append(value);
                i = close;
            }
        }
        return text.ToString();
    }

    static string? Lookup(ReadOnlySpan<(string Name, string Value)> arguments, ReadOnlySpan<char> name)
    {
        foreach (var (key, value) in arguments)
            if (name.SequenceEqual(key))
                return value;
        return null;
    }

    /// <summary>Whether a count takes the singular: 1 in English, 0 and 1 in French.</summary>
    public static bool IsSingular(long count, CultureInfo culture) =>
        culture.TwoLetterISOLanguageName == "fr" ? count is 0 or 1 : count == 1;
}
