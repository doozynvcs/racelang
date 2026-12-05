using System.Globalization;
using System.Resources;
using Cartable.Syntax;

namespace Cartable.Cli.Localization;

/// <summary>
/// The texts of the cartable command in the current UI language: <c>Resources/Strings.resx</c> in
/// English, and a satellite assembly for each translation. Each text is an ICU MessageFormat template
/// (<see cref="Languages.Format"/>). <see cref="CartableApp"/> sets the language before anything is written.
/// </summary>
internal static class Ui
{
    internal static readonly ResourceManager Resources = new("Cartable.Cli.Resources.Strings", typeof(Ui).Assembly);

    /// <summary>The template of a text, in the current UI language or else in English.</summary>
    public static string Template(UiText text) =>
        Resources.GetString(text.ToString(), CultureInfo.CurrentUICulture)
        ?? throw new InvalidOperationException($"The text {text} is missing from Resources/Strings.resx.");

    /// <summary>A text, its holes filled: a <see cref="string"/> is shown, a number chooses a plural form.</summary>
    public static string Text(UiText text, params ReadOnlySpan<(string Name, object Value)> arguments) =>
        Languages.Format(Template(text), CultureInfo.CurrentUICulture, arguments);
}
