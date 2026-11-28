using System.Collections.Frozen;

namespace Race.Syntax;

/// <summary>Facts about the language that do not depend on a tree.</summary>
public static class SyntaxFacts
{
    // A keyword's text is its kind's name without "Keyword", in lowercase: AndKeyword is "and", I128Keyword "i128".
    static readonly FrozenDictionary<string, SyntaxKind> Keywords = Enum.GetValues<SyntaxKind>()
        .Where(kind => kind.ToString().EndsWith("Keyword", StringComparison.Ordinal))
        .ToFrozenDictionary(kind => kind.ToString()[..^"Keyword".Length].ToLowerInvariant());

    /// <summary>The keyword spelled <paramref name="text"/>, or <see cref="SyntaxKind.IdentifierToken"/>.</summary>
    public static SyntaxKind GetKeywordKind(string text) => Keywords.GetValueOrDefault(text, SyntaxKind.IdentifierToken);
}
