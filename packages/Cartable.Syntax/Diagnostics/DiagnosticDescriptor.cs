using System.Globalization;
using System.Resources;

namespace Cartable.Syntax;

/// <summary>
/// An entry of the catalog of diagnostics (<see cref="DiagnosticCatalog"/>): what is wrong, under a
/// name that never changes and a code that files it. Several messages can share an entry when they propose different
/// fixes; the messages are in <c>Resources/Messages.resx</c>, the explanation of the entry in
/// <c>Resources/Explanations.resx</c>.
/// </summary>
/// <param name="Subcategory">Where the entry is filed: its category and subcategory give the first two digits.</param>
/// <param name="Number">The last two digits, <c>0x01</c> to <c>0xFF</c>, unique in the subcategory.</param>
/// <param name="Slug">
/// The name of the entry, such as <c>declare-with-is</c>: what the output shows, <c>error[declare-with-is]</c>, and what
/// links, <c>cartable explain</c> and settings rely on. Never translated, never given to another diagnostic.
/// </param>
/// <param name="Severity">The severity of the diagnostic by default.</param>
/// <param name="Phase">The phase of the roadmap that reports it: <c>P1</c>, <c>P2</c>...</param>
/// <param name="Status">Whether Cartable reports it today.</param>
/// <param name="Wrong">Race code that gives the diagnostic, for its explanation; null when it has none.</param>
/// <param name="Right">The same code, fixed; null when it has none.</param>
/// <param name="RemovedIn">The release that stopped reporting it, for a <see cref="DiagnosticStatus.Removed"/> entry.</param>
public sealed record DiagnosticDescriptor(
    DiagnosticSubcategory Subcategory,
    int Number,
    string Slug,
    DiagnosticSeverity Severity,
    string Phase,
    DiagnosticStatus Status,
    string? Wrong = null,
    string? Right = null,
    string? RemovedIn = null
)
{
    static readonly ResourceManager Explanations = new(
        "Cartable.Syntax.Resources.Explanations",
        typeof(DiagnosticDescriptor).Assembly
    );

    /// <summary>
    /// Four hexadecimal digits, category, subcategory and number: <c>4501</c>. It files the entry, so it follows the
    /// digits of its category and subcategory; the slug is what never changes.
    /// </summary>
    public string Code => Subcategory.Code + Number.ToString("X2", CultureInfo.InvariantCulture);

    /// <summary>The category of the entry.</summary>
    public DiagnosticCategory Category => Subcategory.Category;

    /// <summary>
    /// What happened, why it is a problem and how to fix it, in a language (<c>cartable explain</c>).
    /// </summary>
    /// <param name="culture">The language; the current UI language when null.</param>
    /// <returns>The explanation, in English when the language has no translation of it.</returns>
    /// <exception cref="InvalidOperationException">The entry has no explanation: a test of the catalog prevents it.</exception>
    public string Explain(CultureInfo? culture = null) => NameOf(Slug, culture);

    // The text of a key of Explanations.resx: a slug, or the name of a category (`category-syntax`,
    // `category-syntax-habits`).
    internal static string NameOf(string key, CultureInfo? culture) =>
        Languages.Pseudo(
            Explanations.GetString(key, culture ?? CultureInfo.CurrentUICulture)
                ?? throw new InvalidOperationException($"{key} has no text in Explanations.resx."),
            culture ?? CultureInfo.CurrentUICulture
        );
}
