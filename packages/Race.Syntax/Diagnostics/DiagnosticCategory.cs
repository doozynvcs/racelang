using System.Globalization;

namespace Race.Syntax;

/// <summary>
/// A category of the catalog of diagnostics (decision 0042): the first hexadecimal digit of a code, <c>4</c> in
/// <c>4501</c>, and the phase that fills it. A category may have no entries yet: its digit is kept for its phase.
/// </summary>
/// <param name="Digit">
/// <c>0x1</c> to <c>0xF</c>, set once in <see cref="DiagnosticCatalog"/>: changing it renumbers every code of the
/// category, and nothing else.
/// </param>
/// <param name="Slug">The name of the category in its resource keys, such as <c>syntax</c>; never shown.</param>
/// <param name="Phase">The phase of the roadmap that fills it, such as <c>P2</c>.</param>
public sealed record DiagnosticCategory(int Digit, string Slug, string Phase)
{
    /// <summary>The digit as the codes show it: <c>4</c>, or <c>A</c> to <c>F</c>.</summary>
    public string Code => Digit.ToString("X", CultureInfo.InvariantCulture);

    /// <summary>The name of the category in a language, such as "Syntax".</summary>
    /// <param name="culture">The language; the current UI language when null.</param>
    /// <exception cref="InvalidOperationException">The category has no name: a test of the catalog prevents it.</exception>
    public string Name(CultureInfo? culture = null) => DiagnosticDescriptor.NameOf($"category-{Slug}", culture);
}
