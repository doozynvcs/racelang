namespace Race.Syntax;

/// <summary>
/// A value that chooses a branch of a <c>select</c> in a template, rather than a text to show: the gender of a phrase,
/// <c>{found_gender, select, feminine {...} other {...}}</c> (decision 0045).
/// </summary>
/// <param name="Value">The key of the branch, such as <c>feminine</c>.</param>
public readonly record struct MessageKey(string Value)
{
    /// <summary>The key, as the template names its branch.</summary>
    public override string ToString() => Value;
}
