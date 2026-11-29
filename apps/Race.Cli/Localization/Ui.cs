using System.Globalization;
using System.Resources;
using Race.Syntax;

namespace Race.Cli.Localization;

/// <summary>
/// The texts of the race command in the current UI language (decision 0038): <c>Resources/Strings.resx</c> in English,
/// and a satellite assembly for each translation. <see cref="RaceApp"/> sets the language from <c>--lang</c> or the
/// system before anything is written.
/// </summary>
internal static class Ui
{
    internal static readonly ResourceManager Resources = new("Race.Cli.Resources.Strings", typeof(Ui).Assembly);

    /// <summary>A text, its <c>{name}</c> holes filled.</summary>
    public static string Text(UiText text, params ReadOnlySpan<(string Name, string Value)> arguments) =>
        Languages.Fill(
            Resources.GetString(text.ToString(), CultureInfo.CurrentUICulture)
                ?? throw new InvalidOperationException($"The text {text} is missing from Resources/Strings.resx."),
            arguments
        );

    /// <summary>The singular or the plural text for a count, with the count in its <c>{count}</c> hole.</summary>
    public static string Count(long count, UiText singular, UiText plural) =>
        Text(
            Languages.IsSingular(count, CultureInfo.CurrentUICulture) ? singular : plural,
            ("count", count.ToString("N0", CultureInfo.CurrentCulture))
        );
}
