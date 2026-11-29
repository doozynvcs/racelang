using System.Globalization;
using System.Resources;

namespace Race.Syntax;

/// <summary>
/// An entry of the catalog of diagnostics (<see cref="DiagnosticCatalog"/>, decision 0042): what is wrong, under a
/// stable code. Several messages can share an entry when they propose different fixes; the messages are in
/// <c>Resources/Messages.resx</c>, the explanation of the entry in <c>Resources/Explanations.resx</c>.
/// </summary>
/// <param name="Code">
/// <c>RACECCSSEEE</c>: the category, the subcategory and the element, such as <c>RACE0605001</c>. Never translated,
/// never renumbered, never given to another diagnostic.
/// </param>
/// <param name="Slug">The readable name of the entry, such as <c>declare-with-is</c>, never translated either.</param>
/// <param name="Severity">The severity of the diagnostic by default.</param>
/// <param name="Phase">The phase of the roadmap that reports it: <c>P1</c>, <c>P2</c>...</param>
/// <param name="Status">Whether Race reports it today.</param>
/// <param name="Wrong">Race code that gives the diagnostic, for its explanation; null when it has none.</param>
/// <param name="Right">The same code, fixed; null when it has none.</param>
/// <param name="RemovedIn">The release that stopped reporting it, for a <see cref="DiagnosticStatus.Removed"/> entry.</param>
public sealed record DiagnosticDescriptor(
    string Code,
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
        "Race.Syntax.Resources.Explanations",
        typeof(DiagnosticDescriptor).Assembly
    );

    /// <summary>The two digits of the category: <c>06</c> for syntax.</summary>
    public string Category => Code[4..6];

    /// <summary>The four digits of the category and the subcategory: <c>0605</c>.</summary>
    public string Subcategory => Code[4..8];

    /// <summary>What happened, why it is a problem and how to fix it, in a language (<c>race explain</c>).</summary>
    /// <param name="culture">The language; the current UI language when null.</param>
    /// <returns>The explanation, in English when the language has no translation of it.</returns>
    /// <exception cref="InvalidOperationException">The entry has no explanation: a test of the catalog prevents it.</exception>
    public string Explain(CultureInfo? culture = null) =>
        Explanation(Slug, culture) ?? throw new InvalidOperationException($"{Slug} has no explanation in Explanations.resx.");

    // The text of a key of Explanations.resx: a slug, or the name of a category (`category-06`, `category-0605`).
    internal static string? Explanation(string key, CultureInfo? culture) =>
        Explanations.GetString(key, culture ?? CultureInfo.CurrentUICulture);
}
