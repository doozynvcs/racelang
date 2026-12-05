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

    // The same table read with a part of the source, so that the lexer does not copy each word to look it up.
    static readonly FrozenDictionary<string, SyntaxKind>.AlternateLookup<ReadOnlySpan<char>> KeywordsBySpan =
        Keywords.GetAlternateLookup<ReadOnlySpan<char>>();

    /// <summary>The keyword spelled <paramref name="text"/>, or <see cref="SyntaxKind.IdentifierToken"/>.</summary>
    public static SyntaxKind GetKeywordKind(string text) => Keywords.GetValueOrDefault(text, IdentifierToken);

    internal static SyntaxKind GetKeywordKind(ReadOnlySpan<char> text) =>
        KeywordsBySpan.TryGetValue(text, out var kind) ? kind : IdentifierToken;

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

    /// <summary>
    /// A word that is no name: a keyword, a built-in type or a word reserved for later, which are contiguous in
    /// SyntaxKind.
    /// </summary>
    internal static bool IsKeyword(SyntaxKind kind) => kind is >= AbstractKeyword and <= UnsafeKeyword;

    /// <summary>The words that decisions 0063 and 0066 made keywords: earlier Race read them as names.</summary>
    internal static bool IsFormerName(SyntaxKind kind) =>
        kind
            is ExtendsKeyword
                or AbstractKeyword
                or VirtualKeyword
                or OverrideKeyword
                or SealedKeyword
                or ProtectedKeyword
                or PartialKeyword
                or BaseKeyword
                or CopyofKeyword
                or CloneofKeyword
                or OriginalKeyword;

    /// <summary>The built-in type names, from <c>int</c> to <c>f64</c>, which are contiguous in SyntaxKind.</summary>
    public static bool IsPredefinedType(SyntaxKind kind) => kind is >= IntKeyword and <= F64Keyword;

    /// <summary>
    /// The embedding, override and isolate controls of Unicode (UAX #9): they reorder how the text around them shows,
    /// so code can read in another order than the one the compiler reads (Trojan Source, CVE-2021-42574).
    /// </summary>
    internal static bool IsTextDirectionCharacter(char c) => c is >= '\u202A' and <= '\u202E' or >= '\u2066' and <= '\u2069';

    /// <summary>
    /// Source text as a diagnostic shows it: a tab as one space, so that marks stay under their characters, and as
    /// U+FFFD a control character, such as ESC or a carriage return alone, or one that changes the direction of the
    /// text, so that the text cannot drive the terminal or reorder the line it is shown on (decision 0041).
    /// </summary>
    internal static string Visible(string text) =>
        string.Concat(
            text.Select(c =>
                c == '\t' ? ' '
                : char.IsControl(c) || IsTextDirectionCharacter(c) ? '\uFFFD'
                : c
            )
        );
}
