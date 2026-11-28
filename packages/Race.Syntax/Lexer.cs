using System.Collections.Immutable;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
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

    // Spec 2.4: "_" stands only between digits, a float has digits on both sides of ".", and there is no suffix.
    SyntaxKind LexNumber()
    {
        var start = position;
        if (Peek() == '0' && Peek(1) is 'x' or 'b' or 'o')
        {
            position += 2;
            SkipWord();
            if (!PrefixedNumber().IsMatch(text.AsSpan(start, position - start)))
            {
                var digits = text[start + 1] switch
                {
                    'x' => "hexadecimal",
                    'b' => "binary",
                    _ => "octal",
                };
                Report(
                    "invalid-number",
                    start,
                    position - start,
                    $"`{text[start..position]}` is not a valid number: after `{text[start..(start + 2)]}` come "
                        + $"{digits} digits, with `_` only between two digits."
                );
            }
            return IntLiteralToken;
        }

        var kind = IntLiteralToken;
        SkipDigits();
        if (Peek() == '.' && char.IsAsciiDigit(Peek(1)))
        {
            position++;
            SkipDigits();
            kind = FloatLiteralToken;
        }
        else if (Peek() == '.' && !char.IsLetter(Peek(1)) && Peek(1) is not ('_' or '.'))
        {
            position++;
            Report(
                "float-without-fraction",
                start,
                position - start,
                $"`{text[start..position]}` needs a digit after the point: write `{text[start..position]}0`."
            );
            return FloatLiteralToken;
        }
        if (Peek() is 'e' or 'E' && (char.IsAsciiDigit(Peek(1)) || Peek(1) is '+' or '-' && char.IsAsciiDigit(Peek(2))))
        {
            position += char.IsAsciiDigit(Peek(1)) ? 1 : 2;
            SkipDigits();
            kind = FloatLiteralToken;
        }

        var end = position;
        SkipWord();
        var number = text[start..position];
        if (position > end)
            Report(
                "number-suffix",
                start,
                number.Length,
                $"`{number}`: numbers have no suffix in Race. The type comes from the context, or from a conversion "
                    + "such as `u8(10)`."
            );
        else if (!DecimalNumber().IsMatch(number))
            Report(
                "invalid-number",
                start,
                number.Length,
                $"`{number}` is not a valid number: `_` can only stand between two digits, as in `1_000_000`."
            );
        return kind;
    }

    SyntaxKind LexChar()
    {
        var start = position++;
        var length = 0;
        while (position < text.Length && Peek() != '\'' && !IsLineBreak())
        {
            if (Peek() == '\\')
                LexEscape();
            else
                position += char.IsSurrogatePair(text, position) ? 2 : 1;
            length++;
        }
        if (Peek() != '\'')
        {
            Report(
                "unterminated-char",
                start,
                position - start,
                "This character has no closing `'`. A character is one letter between single quotes, such as `'a'`; "
                    + "text uses double quotes."
            );
            return CharLiteralToken;
        }
        position++;
        if (length != 1)
            Report(
                "invalid-char",
                start,
                position - start,
                length == 0
                    ? "`''` is empty: a character holds exactly one letter, such as `'a'`. Empty text is `\"\"`."
                    : $"`{text[start..position]}` holds {length} characters, but a character holds exactly one. "
                        + "For text, use double quotes."
            );
        return CharLiteralToken;
    }

    // Spec 2.4: \n \r \t \0 \\ \" \' and \u{XXXX}.
    void LexEscape()
    {
        var start = position++;
        if (Peek() is 'n' or 'r' or 't' or '0' or '\\' or '"' or '\'')
        {
            position++;
            return;
        }
        if (At("u{"))
        {
            position += 2;
            var digitsStart = position;
            while (char.IsAsciiHexDigit(Peek()))
                position++;
            var digits = text.AsSpan(digitsStart, position - digitsStart);
            var closed = Peek() == '}';
            if (closed)
                position++;
            if (
                closed
                && digits.Length is >= 1 and <= 6
                && int.Parse(digits, NumberStyles.HexNumber) is <= 0x10FFFF and not (>= 0xD800 and <= 0xDFFF)
            )
                return;
            Report(
                "invalid-escape",
                start,
                position - start,
                "`\\u{...}` holds the 1 to 6 hexadecimal digits of a Unicode character, such as `\\u{20AC}` for €."
            );
            return;
        }
        if (position < text.Length && !IsLineBreak())
            position += char.IsSurrogatePair(text, position) ? 2 : 1;
        Report(
            "invalid-escape",
            start,
            position - start,
            $"`{text[start..position]}` is not an escape. "
                + "Escapes are `\\n`, `\\r`, `\\t`, `\\0`, `\\\\`, `\\\"`, `\\'` and `\\u{20AC}`; "
                + "literal braces are written `{{` and `}}`."
        );
    }

    SyntaxKind LexOpeningQuote()
    {
        if (At("\"\"\""))
        {
            position += 3;
            if (!IsLineBreak())
                Report(
                    "multiline-text-opening",
                    position - 3,
                    3,
                    "Nothing may follow an opening `\"\"\"` on its line, not even spaces: the text starts on the next line."
                );
            frames.Push(new Frame(Mode.MultiLineText, position));
        }
        else
            frames.Push(new Frame(Mode.Text, ++position));
        return StringStartToken;
    }

    // Inside a text literal: content, the "{" of a hole, or the closing quote.
    SyntaxKind LexContent()
    {
        var frame = frames.Peek();
        if (frame.Mode == Mode.FormatSpec)
            return LexFormatSpec(frame);

        var multiLine = frame.Mode == Mode.MultiLineText;
        if (multiLine ? At("\"\"\"") : Peek() == '"')
        {
            frames.Pop();
            if (multiLine)
                CheckMultiLineText(frame.Start);
            position += multiLine ? 3 : 1;
            return StringEndToken;
        }
        if (Peek() == '{' && Peek(1) != '{')
        {
            frames.Push(new Frame(Mode.Hole, position++) { SingleLine = !multiLine });
            return OpenBraceToken;
        }
        if (position == text.Length || !multiLine && IsLineBreak())
        {
            // The closing quote is missing: end the text here with an empty one.
            frames.Pop();
            if (multiLine)
                Report(
                    "unterminated-text",
                    frame.Start - 3,
                    3,
                    "This text has no closing `\"\"\"`. End it with `\"\"\"` alone on a line."
                );
            else
                Report(
                    "unterminated-text",
                    frame.Start - 1,
                    1,
                    "This text has no closing `\"` on its line. For text over several lines, use `\"\"\"`."
                );
            return StringEndToken;
        }
        LexTextContent(multiLine);
        return StringTextToken;
    }

    // Text up to the closing quote, a hole or, in single-line text, the end of the line.
    void LexTextContent(bool multiLine)
    {
        while (position < text.Length)
        {
            if (multiLine ? At("\"\"\"") : (Peek() == '"' || IsLineBreak()))
                return;
            if (At("{{") || At("}}"))
                position += 2;
            else if (Peek() == '{')
                return;
            else if (Peek() == '}')
            {
                Report(
                    "lone-brace",
                    position,
                    1,
                    "A `}` in text must be doubled: write `}}`. A single `}` only closes a `{...}` hole."
                );
                position++;
            }
            else if (Peek() == '\\')
                LexEscape();
            else
                position++;
        }
    }

    // Spec 2.5: the closing """ stands alone on its line, and no content line is indented less than it.
    void CheckMultiLineText(int contentStart)
    {
        var closingLine = text.LastIndexOf('\n', position - 1) + 1;
        if (!text.AsSpan(closingLine, position - closingLine).IsWhiteSpace())
        {
            Report(
                "multiline-text-closing",
                position,
                3,
                "The closing `\"\"\"` must stand alone on its line: move it to the next line. Its indentation is "
                    + "removed from every line of the text."
            );
            return;
        }
        var indentation = position - closingLine;
        for (var line = text.IndexOf('\n', contentStart) + 1; line > 0 && line < closingLine; )
        {
            var next = text.IndexOf('\n', line) + 1;
            var content = text.AsSpan(line, next - 1 - line).TrimEnd('\r');
            if (content.Length - content.TrimStart(' ').Length < indentation && !content.IsWhiteSpace())
                Report(
                    "multiline-text-indentation",
                    line,
                    content.Length,
                    "This line is indented less than the closing `\"\"\"`, whose indentation is removed from every "
                        + "line: indent it at least as much."
                );
            line = next;
        }
    }

    SyntaxKind LexFormatSpec(Frame hole)
    {
        if (Peek() == '}')
        {
            frames.Pop();
            position++;
            return CloseBraceToken;
        }
        if (position == text.Length || Peek() == '"' || IsLineBreak())
            return CloseUnclosedHole(hole);

        var start = position;
        while (position < text.Length && Peek() is not ('}' or '"') && !IsLineBreak())
            position++;
        var spec = text[start..position];
        if (!FormatSpec().IsMatch(spec))
            Report(
                "invalid-format-spec",
                start,
                spec.Length,
                spec.Length > 1 && spec[^1] is 'f' or 'd' or 's' && FormatSpec().IsMatch(spec[..^1])
                    ? $"`{spec}` is a Python format: Race takes the type from the value, so write `{spec[..^1]}`."
                    : $"`{spec}` is not a format. A format is [[fill]align][sign][#][0][width][.precision][type], "
                        + "such as `>8`, `.2`, `08.3` or `02X`."
            );
        return FormatSpecToken;
    }

    // The text or the file ends before the hole's "}": report it at the "{" and close the hole with an empty "}".
    SyntaxKind CloseUnclosedHole(Frame hole)
    {
        frames.Pop();
        Report(
            "unclosed-hole",
            hole.Start,
            1,
            "This `{` starts a hole that is never closed: add `}` after the expression. To write a brace in text, "
                + "double it: `{{`."
        );
        return CloseBraceToken;
    }

    SyntaxKind LexPunctuation()
    {
        var (kind, length) = (Peek(), Peek(1), Peek(2)) switch
        {
            ('|', '|', '>') => (ParallelPipeToken, 3),
            ('|', '*', '>') => (FanOutToken, 3),
            ('<', '<', '=') => (LessThanLessThanEqualsToken, 3),
            ('*', '*', _) => (StarStarToken, 2),
            ('=', '=', _) => (EqualsEqualsToken, 2),
            ('!', '=', _) => (BangEqualsToken, 2),
            ('<', '=', _) => (LessThanEqualsToken, 2),
            ('>', '=', _) => (GreaterThanEqualsToken, 2),
            ('<', '<', _) => (LessThanLessThanToken, 2),
            ('+', '=', _) => (PlusEqualsToken, 2),
            ('-', '=', _) => (MinusEqualsToken, 2),
            ('*', '=', _) => (StarEqualsToken, 2),
            ('/', '=', _) => (SlashEqualsToken, 2),
            ('%', '=', _) => (PercentEqualsToken, 2),
            ('&', '=', _) => (AmpersandEqualsToken, 2),
            ('|', '=', _) => (BarEqualsToken, 2),
            ('^', '=', _) => (CaretEqualsToken, 2),
            ('|', '>', _) => (PipeToken, 2),
            ('-', '>', _) => (ArrowToken, 2),
            ('=', '>', _) => (FatArrowToken, 2),
            ('+', _, _) => (PlusToken, 1),
            ('-', _, _) => (MinusToken, 1),
            ('*', _, _) => (StarToken, 1),
            ('/', _, _) => (SlashToken, 1),
            ('%', _, _) => (PercentToken, 1),
            ('<', _, _) => (LessThanToken, 1),
            ('>', _, _) => (GreaterThanToken, 1),
            ('=', _, _) => (EqualsToken, 1),
            ('!', _, _) => (BangToken, 1),
            ('&', _, _) => (AmpersandToken, 1),
            ('|', _, _) => (BarToken, 1),
            ('^', _, _) => (CaretToken, 1),
            ('~', _, _) => (TildeToken, 1),
            ('?', _, _) => (QuestionToken, 1),
            ('.', _, _) => (DotToken, 1),
            (',', _, _) => (CommaToken, 1),
            (':', _, _) => (ColonToken, 1),
            ('@', _, _) => (AtToken, 1),
            _ => (BadToken, char.IsSurrogatePair(text, position) ? 2 : 1),
        };
        if (kind == BadToken)
        {
            var character = text.Substring(position, length);
            var shown =
                char.IsControl(character[0]) || char.IsWhiteSpace(character[0])
                    ? $"U+{(int)character[0]:X4}"
                    : $"`{character}`";
            Report(
                "unexpected-character",
                position,
                length,
                character switch
                {
                    ";" => "Race has no `;`: a statement ends at the end of its line.",
                    "\\" => "Race has no `\\` to continue a line: wrap the expression in parentheses instead.",
                    "#" => "Comments start with `//` in Race, not `#`.",
                    _ => $"The character {shown} cannot start a name, a number, an operator or a text literal.",
                }
            );
        }
        position += length;
        return kind;
    }

    void SkipDigits()
    {
        while (char.IsAsciiDigit(Peek()) || Peek() == '_')
            position++;
    }

    void SkipWord()
    {
        while (char.IsLetterOrDigit(Peek()) || Peek() == '_')
            position++;
    }

    char Peek(int offset = 0) => position + offset < text.Length ? text[position + offset] : '\0';

    bool At(string expected) => text.AsSpan(position).StartsWith(expected, StringComparison.Ordinal);

    bool IsLineBreak() => Peek() == '\n' || Peek() == '\r' && Peek(1) == '\n';

    void Report(string code, int start, int length, string message) =>
        diagnostics.Add(new Diagnostic(code, message, new TextSpan(start, length)));

    [GeneratedRegex(@"^[0-9]+(_[0-9]+)*(\.[0-9]+(_[0-9]+)*)?([eE][+-]?[0-9]+(_[0-9]+)*)?$")]
    private static partial Regex DecimalNumber();

    [GeneratedRegex("^(0x[0-9a-fA-F]+(_[0-9a-fA-F]+)*|0b[01]+(_[01]+)*|0o[0-7]+(_[0-7]+)*)$")]
    private static partial Regex PrefixedNumber();

    // Spec 2.5: [[fill]align][sign][#][0][width][.precision][type].
    [GeneratedRegex(@"^(.?[<^>])?[+-]?#?0?[0-9]*(\.[0-9]+)?[xXobeE]?$")]
    private static partial Regex FormatSpec();
}
