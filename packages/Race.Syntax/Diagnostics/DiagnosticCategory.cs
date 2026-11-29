using System.Collections.Immutable;
using System.Globalization;

namespace Race.Syntax;

/// <summary>
/// A category of the catalog of diagnostics (decision 0042): the <c>CC</c> of <c>RACECCSSEEE</c>, the phase that
/// fills it, and its subcategories, the <c>CCSS</c> of the codes it holds. A category may have none yet: its number
/// is reserved.
/// </summary>
/// <param name="Number">Two digits, <c>01</c> to <c>99</c>.</param>
/// <param name="Phase">The phase of the roadmap that fills it, such as <c>P2</c>, or <c>later</c>.</param>
/// <param name="Subcategories">Four digits each, <c>0601</c>: the category, then <c>01</c> to <c>99</c>.</param>
public sealed record DiagnosticCategory(string Number, string Phase, ImmutableArray<string> Subcategories)
{
    /// <summary>The name of the category in a language, such as "Syntax".</summary>
    /// <param name="culture">The language; the current UI language when null.</param>
    public string Name(CultureInfo? culture = null) => NameOf(Number, culture);

    /// <summary>The name of a category or of a subcategory, from its digits: <c>06</c> or <c>0605</c>.</summary>
    /// <param name="digits">Two or four digits.</param>
    /// <param name="culture">The language; the current UI language when null.</param>
    /// <exception cref="InvalidOperationException">The digits have no name: a test of the catalog prevents it.</exception>
    public static string NameOf(string digits, CultureInfo? culture = null) =>
        DiagnosticDescriptor.Explanation($"category-{digits}", culture)
        ?? throw new InvalidOperationException($"category-{digits} has no name in Explanations.resx.");
}
