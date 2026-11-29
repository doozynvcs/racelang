using Race.Syntax.Green;
using static Race.Syntax.SyntaxKind;

namespace Race.Syntax;

// Separated lists and indented blocks, with the recovery shared by every rule that reads them.
internal sealed partial class Parser
{
    // Elements separated by commas, up to a closing bracket; a trailing comma is allowed.
    GreenNode? ParseSeparated(Func<GreenNode> parseElement, SyntaxKind close)
    {
        var elements = new List<GreenElement>();
        while (CurrentKind != close && CurrentKind is not (NewLineToken or EndOfFileToken))
        {
            var start = index;
            elements.Add(parseElement());
            if (CurrentKind == CommaToken)
                elements.Add(Eat());
            else if (StartsElement(CurrentKind) && index > start)
            {
                Report("missing-comma", new TextSpan(PreviousEnd(), 0), "Expected `,` between these two elements.");
                elements.Add(Missing(CommaToken));
            }
            else
                break;
        }
        return List(elements);
    }

    // A token that can start an expression, a type, a pattern or a parameter: what follows a forgotten comma.
    static bool StartsElement(SyntaxKind kind) =>
        SyntaxFacts.IsPredefinedType(kind)
        || kind
            is IdentifierToken
                or SelfKeyword
                or IntLiteralToken
                or FloatLiteralToken
                or CharLiteralToken
                or StringStartToken
                or TrueKeyword
                or FalseKeyword
                or NoneKeyword
                or OpenParenToken
                or OpenBracketToken
                or OpenBraceToken
                or MinusToken
                or TildeToken
                or NotKeyword
                or FnKeyword;

    // Elements separated by commas, up to the end of the line: `lock a, b`.
    GreenNode? ParseSeparatedOnLine(Func<GreenNode> parseElement)
    {
        var elements = new List<GreenElement> { parseElement() };
        while (CurrentKind == CommaToken)
        {
            elements.Add(Eat());
            elements.Add(parseElement());
        }
        return List(elements);
    }

    // `implements Sensor, Iterable<text>` and `T: Display + Clone`: named types with their separators.
    GreenNode ParseSeparatedNamedTypes(SyntaxKind separator)
    {
        var types = new List<GreenElement> { ParseNamedType() };
        while (CurrentKind == separator)
        {
            types.Add(Eat());
            types.Add(ParseNamedType());
        }
        return List(types)!;
    }

    GreenNode ParseNamedType() =>
        GreenFactory.NamedType(
            ParsePath(),
            CurrentKind == LessThanToken
                ? GreenFactory.TypeArgumentList(
                    Eat(),
                    ParseSeparated(ParseTypeArgument, GreaterThanToken),
                    Expect(GreaterThanToken)
                )
                : null
        );

    // NEWLINE INDENT item {item} DEDENT, after a block header. A header without its block gets an empty one.
    (GreenToken NewLine, GreenToken Indent, GreenNode? Items, GreenToken Dedent) ParseIndented(Func<GreenNode> parseItem)
    {
        var errors = diagnostics.Count;
        if (CurrentKind == ColonToken && Peek(1) == NewLineToken)
        {
            // A Python habit: `for n in range(3):`.
            Report(
                "header-colon",
                CurrentSpan,
                "A block needs no `:` at the end of its first line: remove it, the indentation starts the block."
            );
            Skip();
        }
        else if (CurrentKind == OpenBraceToken)
        {
            Report(
                "braces-block",
                CurrentSpan,
                "Race blocks are indented, not put in braces: remove `{` and `}`, and indent the lines of the block "
                    + "by 4 spaces."
            );
            while (CurrentKind is not (NewLineToken or EndOfFileToken))
                Skip();
        }
        else if (CurrentKind == EqualsToken)
            Report(
                "equals-in-condition",
                CurrentSpan,
                "`=` gives a value to a name, in a statement of its own: to compare two values, write `==`."
            );
        var newLine = ExpectNewLine();
        // An error on the header line already explains a missing block.
        if (CurrentKind != IndentToken && diagnostics.Count > errors)
            return (newLine, Missing(IndentToken), null, Missing(DedentToken));
        if (CurrentKind != IndentToken)
        {
            Report(
                "expected-block",
                new TextSpan(PreviousEnd(), 0),
                "Expected an indented block after this line: indent the lines that belong to it by 4 spaces "
                    + "(write `pass` for an empty block)."
            );
            return (newLine, Missing(IndentToken), null, Missing(DedentToken));
        }
        var indent = Eat();
        var items = new List<GreenElement>();
        var strayIndents = 0;
        while (CurrentKind != EndOfFileToken)
        {
            if (SkipStrayLayout(ref strayIndents))
                continue;
            if (CurrentKind == DedentToken)
                break;
            var start = index;
            items.Add(parseItem());
            if (index == start)
                Skip();
        }
        return (newLine, indent, List(items), Expect(DedentToken));
    }

    // Spec 3.3: an INDENT where no block starts is reported. It and its DEDENT are skipped, so the indented lines
    // stay in the current list.
    bool SkipStrayLayout(ref int strayIndents)
    {
        if (CurrentKind == IndentToken)
        {
            Report(
                "unexpected-indentation",
                SpanOf(index + 1),
                "This line is indented, but the line above does not start a block: remove the indentation."
            );
            Skip();
            strayIndents++;
            return true;
        }
        if (CurrentKind == DedentToken && strayIndents > 0)
        {
            Skip();
            strayIndents--;
            return true;
        }
        return false;
    }

    // The index of the bracket that closes the one at `open`, if it closes on the same line.
    int? ClosingBracket(int open)
    {
        var depth = 0;
        for (var i = open; i < tokens.Length; i++)
        {
            switch (tokens[i].Kind)
            {
                case OpenParenToken or OpenBracketToken or OpenBraceToken:
                    depth++;
                    break;
                case CloseParenToken or CloseBracketToken or CloseBraceToken when --depth == 0:
                    return i;
                case NewLineToken or EndOfFileToken:
                    return null;
            }
        }
        return null;
    }

    // Inside brackets, `else` is a fallback again (grammar note 2).
    T InBrackets<T>(Func<T> parse)
    {
        var outer = elseEndsExpression;
        elseEndsExpression = false;
        var result = parse();
        elseEndsExpression = outer;
        return result;
    }

    static GreenNode? List(List<GreenElement> elements) => GreenFactory.List([.. elements]);
}
