using System.Text.RegularExpressions;
using static Race.Syntax.SyntaxKind;

namespace Race.Syntax;

// Numbers (spec 2.4).
internal sealed partial class Lexer
{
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

    [GeneratedRegex(@"^[0-9]+(_[0-9]+)*(\.[0-9]+(_[0-9]+)*)?([eE][+-]?[0-9]+(_[0-9]+)*)?$")]
    private static partial Regex DecimalNumber();

    [GeneratedRegex("^(0x[0-9a-fA-F]+(_[0-9a-fA-F]+)*|0b[01]+(_[01]+)*|0o[0-7]+(_[0-7]+)*)$")]
    private static partial Regex PrefixedNumber();
}
