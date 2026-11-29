using System.Collections.Immutable;
using System.Text;
using Race.Syntax.Green;
using static Race.Syntax.SyntaxKind;

namespace Race.Syntax;

/// <summary>
/// Turns a source text into tokens and trivia (spec section 2). Every character ends up in exactly one token or
/// trivia, errors included, so the tokens' full text is always the source. Line breaks are trivia: the NEWLINE,
/// INDENT and DEDENT tokens of spec 3.3 are added afterwards, from the trivia (decision 0030).
/// </summary>
internal sealed partial class Lexer
{
    enum Mode
    {
        Hole,
        FormatSpec,
        Text,
        MultiLineText,
    }

    // An open text literal or hole. Start is where a text's content starts, or where a hole's "{" is. Depth counts
    // the brackets open inside a hole: only the hole's own "}" closes it, and only a ":" at its top starts a format.
    sealed class Frame(Mode mode, int start)
    {
        public Mode Mode = mode;
        public int Start => start;
        public int Depth;

        // A hole in single-line text ends with its line, so that a missing "}" does not swallow the next lines.
        public bool SingleLine;
    }

    readonly string text;
    readonly List<GreenToken> tokens = [];
    readonly List<Diagnostic> diagnostics = [];

    // The text literals and holes being lexed, innermost on top. Empty in plain code.
    readonly Stack<Frame> frames = new();
    int position;

    Lexer(string text) => this.text = text;

    public static (ImmutableArray<GreenToken> Tokens, ImmutableArray<Diagnostic> Diagnostics) Lex(string text)
    {
        var lexer = new Lexer(text);
        lexer.LexAll();
        return ([.. lexer.tokens], [.. lexer.diagnostics]);
    }

    // Inside text and format specs, spaces and "//" are content, not trivia.
    bool InContent => frames.TryPeek(out var frame) && frame.Mode != Mode.Hole;

    bool InSingleLineHole => frames.TryPeek(out var frame) && frame.SingleLine;

    void LexAll()
    {
        while (true)
        {
            var leading = InContent ? [] : LexTrivia(trailing: false);
            if (position == text.Length && frames.Count == 0)
            {
                tokens.Add(new GreenToken(EndOfFileToken, "", leading, []));
                return;
            }
            var start = position;
            var kind = InContent ? LexContent() : LexCode();
            var tokenText = text[start..position];
            var trailing = InContent ? [] : LexTrivia(trailing: true);
            tokens.Add(new GreenToken(kind, tokenText, leading, trailing));
        }
    }

    // Leading trivia runs up to the next token. Trailing trivia stops after the line break that ends the token's line.
    ImmutableArray<GreenTrivia> LexTrivia(bool trailing)
    {
        var trivia = ImmutableArray.CreateBuilder<GreenTrivia>();
        while (true)
        {
            var start = position;
            SyntaxKind kind;
            if (Peek() is ' ' or '\t')
            {
                while (Peek() is ' ' or '\t')
                    position++;
                kind = WhitespaceTrivia;
            }
            else if (At("//"))
            {
                kind =
                    At("//!") ? ModuleDocCommentTrivia
                    : At("///") && !At("////") ? DocCommentTrivia
                    : CommentTrivia;
                while (position < text.Length && !IsLineBreak())
                    position++;
            }
            else if (IsLineBreak() && !InSingleLineHole)
            {
                position += Peek() == '\r' ? 2 : 1;
                trivia.Add(new GreenTrivia(EndOfLineTrivia, text[start..position]));
                if (trailing)
                    break;
                continue;
            }
            else
                break;
            trivia.Add(new GreenTrivia(kind, text[start..position]));
        }
        return trivia.ToImmutable();
    }

    SyntaxKind LexCode()
    {
        var hole = frames.TryPeek(out var frame) ? frame : null;
        if (hole is not null && (position == text.Length || hole.SingleLine && IsLineBreak()))
            return CloseUnclosedHole(hole);

        var c = Peek();
        if (char.IsLetter(c) || c == '_')
            return LexWord();
        if (char.IsAsciiDigit(c))
            return LexNumber();
        switch (c)
        {
            case '"':
                return LexOpeningQuote();
            case '\'':
                return LexChar();
            case '(' or '[' or '{':
                if (hole is not null)
                    hole.Depth++;
                position++;
                return c == '(' ? OpenParenToken
                    : c == '[' ? OpenBracketToken
                    : OpenBraceToken;
            case ')' or ']' or '}':
                position++;
                if (hole is { Depth: > 0 })
                    hole.Depth--;
                else if (hole is not null && c == '}')
                    frames.Pop();
                return c == ')' ? CloseParenToken
                    : c == ']' ? CloseBracketToken
                    : CloseBraceToken;
            case ':' when hole is { Depth: 0 }:
                position++;
                hole.Mode = Mode.FormatSpec;
                return ColonToken;
            default:
                return LexPunctuation();
        }
    }

    SyntaxKind LexWord()
    {
        var start = position;
        while (char.IsLetterOrDigit(Peek()) || Peek() == '_')
            position++;
        var word = text[start..position];
        if (Ascii.IsValid(word))
            return SyntaxFacts.GetKeywordKind(word);
        Report(
            "non-ascii-name",
            start,
            word.Length,
            $"`{word}` has letters outside ASCII: in Race v0, names use only a-z, A-Z, digits and `_`. "
                + "Any letter is fine inside text and comments."
        );
        return IdentifierToken;
    }

    char Peek(int offset = 0) => position + offset < text.Length ? text[position + offset] : '\0';

    bool At(string expected) => text.AsSpan(position).StartsWith(expected, StringComparison.Ordinal);

    bool IsLineBreak() => Peek() == '\n' || Peek() == '\r' && Peek(1) == '\n';

    void Report(string code, int start, int length, string message) =>
        diagnostics.Add(new Diagnostic(code, message, new TextSpan(start, length)));
}
