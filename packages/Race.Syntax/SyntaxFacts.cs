using System.Collections.Frozen;
using static Race.Syntax.SyntaxKind;

namespace Race.Syntax;

/// <summary>Facts about the language that do not depend on a tree.</summary>
public static class SyntaxFacts
{
    // A keyword's text is its kind's name without "Keyword", in lowercase: AndKeyword is "and", I128Keyword "i128".
    static readonly FrozenDictionary<string, SyntaxKind> Keywords = Enum.GetValues<SyntaxKind>()
        .Where(kind => kind.ToString().EndsWith("Keyword", StringComparison.Ordinal))
        .ToFrozenDictionary(kind => kind.ToString()[..^"Keyword".Length].ToLowerInvariant());

    static readonly FrozenDictionary<SyntaxKind, string> KeywordTexts = Keywords.ToFrozenDictionary(
        keyword => keyword.Value,
        keyword => keyword.Key
    );

    /// <summary>The keyword spelled <paramref name="text"/>, or <see cref="SyntaxKind.IdentifierToken"/>.</summary>
    public static SyntaxKind GetKeywordKind(string text) => Keywords.GetValueOrDefault(text, IdentifierToken);

    /// <summary>The text of a keyword or of a punctuation token; null for tokens whose text varies.</summary>
    public static string? GetText(SyntaxKind kind) =>
        KeywordTexts.GetValueOrDefault(kind)
        ?? kind switch
        {
            PlusToken => "+",
            MinusToken => "-",
            StarToken => "*",
            SlashToken => "/",
            PercentToken => "%",
            StarStarToken => "**",
            EqualsEqualsToken => "==",
            BangEqualsToken => "!=",
            LessThanToken => "<",
            LessThanEqualsToken => "<=",
            GreaterThanToken => ">",
            GreaterThanEqualsToken => ">=",
            AmpersandToken => "&",
            BarToken => "|",
            CaretToken => "^",
            TildeToken => "~",
            LessThanLessThanToken => "<<",
            GreaterThanGreaterThanToken => ">>",
            EqualsToken => "=",
            PlusEqualsToken => "+=",
            MinusEqualsToken => "-=",
            StarEqualsToken => "*=",
            SlashEqualsToken => "/=",
            PercentEqualsToken => "%=",
            AmpersandEqualsToken => "&=",
            BarEqualsToken => "|=",
            CaretEqualsToken => "^=",
            LessThanLessThanEqualsToken => "<<=",
            GreaterThanGreaterThanEqualsToken => ">>=",
            PipeToken => "|>",
            ParallelPipeToken => "||>",
            FanOutToken => "|*>",
            ArrowToken => "->",
            FatArrowToken => "=>",
            BangToken => "!",
            QuestionToken => "?",
            DotToken => ".",
            CommaToken => ",",
            ColonToken => ":",
            OpenParenToken => "(",
            CloseParenToken => ")",
            OpenBracketToken => "[",
            CloseBracketToken => "]",
            OpenBraceToken => "{",
            CloseBraceToken => "}",
            AtToken => "@",
            _ => null,
        };

    /// <summary>The built-in type names, from <c>int</c> to <c>f64</c>, which are contiguous in SyntaxKind.</summary>
    public static bool IsPredefinedType(SyntaxKind kind) => kind is >= IntKeyword and <= F64Keyword;
}
