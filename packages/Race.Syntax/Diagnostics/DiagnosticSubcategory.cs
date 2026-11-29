using System.Globalization;

namespace Race.Syntax;

/// <summary>
/// A subcategory of the catalog of diagnostics (decision 0042): the second hexadecimal digit of a code, <c>5</c> in
/// <c>4501</c>, under its category.
/// </summary>
/// <param name="Category">The category it belongs to.</param>
/// <param name="Digit"><c>0x1</c> to <c>0xF</c>, set once in <see cref="DiagnosticCatalog"/>, as the category's.</param>
/// <param name="Slug">The name of the subcategory in its resource keys, such as <c>habits</c>; never shown.</param>
public sealed record DiagnosticSubcategory(DiagnosticCategory Category, int Digit, string Slug)
{
    /// <summary>The two digits as the codes show them: <c>45</c>.</summary>
    public string Code => Category.Code + Digit.ToString("X", CultureInfo.InvariantCulture);

    /// <summary>The name of the subcategory in a language, such as "Habits of other languages".</summary>
    /// <param name="culture">The language; the current UI language when null.</param>
    /// <exception cref="InvalidOperationException">The subcategory has no name: a test of the catalog prevents it.</exception>
    public string Name(CultureInfo? culture = null) => DiagnosticDescriptor.NameOf($"category-{Category.Slug}-{Slug}", culture);
}
