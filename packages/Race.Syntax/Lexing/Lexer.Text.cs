using System.Globalization;
using System.Text.RegularExpressions;
using static Race.Syntax.SyntaxKind;

namespace Race.Syntax;

// Characters and text literals, with their escapes, holes and formats (spec 2.4 and 2.5).
internal sealed partial class Lexer
{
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

    // Spec 2.5: [[fill]align][sign][#][0][width][.precision][type].
    [GeneratedRegex(@"^(.?[<^>])?[+-]?#?0?[0-9]*(\.[0-9]+)?[xXobeE]?$")]
    private static partial Regex FormatSpec();
}
