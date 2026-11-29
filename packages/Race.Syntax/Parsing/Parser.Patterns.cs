using Race.Syntax.Green;
using static Race.Syntax.SyntaxKind;

namespace Race.Syntax;

// Patterns: grammar.ebnf, "patterns", and spec 9.
internal sealed partial class Parser
{
    GreenNode ParsePattern()
    {
        var first = ParseSinglePattern();
        if (CurrentKind != BarToken)
            return first;
        var alternatives = new List<GreenElement> { first };
        while (CurrentKind == BarToken)
        {
            alternatives.Add(Eat());
            alternatives.Add(ParseSinglePattern());
        }
        return GreenFactory.OrPattern(List(alternatives));
    }

    // Spec 9. `some`, `ok`, `err` and `range` are keywords only at the start of a pattern.
    GreenNode ParseSinglePattern()
    {
        switch (CurrentKind)
        {
            case IdentifierToken when Current.Text is "some" or "ok" or "err" && StartsPattern(Peek(1)):
                return GreenFactory.WrappedPattern(Eat(), ParseSinglePattern());
            case IdentifierToken when Current.Text == "range" && Peek(1) == OpenParenToken:
                return GreenFactory.RangePattern(
                    Eat(),
                    Eat(),
                    ParseLiteralPattern(),
                    Expect(CommaToken),
                    ParseLiteralPattern(),
                    Expect(CloseParenToken)
                );
            case IdentifierToken when Peek(1) == OpenParenToken:
                return GreenFactory.VariantPattern(
                    Eat(),
                    Eat(),
                    InBrackets(() => ParseSeparated(ParsePattern, CloseParenToken)),
                    Expect(CloseParenToken)
                );
            case IdentifierToken:
                return GreenFactory.NamePattern(Eat());
            case OpenParenToken:
                return GreenFactory.TuplePattern(
                    Eat(),
                    InBrackets(() => ParseSeparated(ParsePattern, CloseParenToken)),
                    Expect(CloseParenToken)
                );
            case MinusToken
            or IntLiteralToken
            or FloatLiteralToken
            or CharLiteralToken
            or StringStartToken
            or TrueKeyword
            or FalseKeyword
            or NoneKeyword:
                return ParseLiteralPattern();
            default:
                Report(
                    "expected-pattern",
                    CurrentSpan,
                    $"Expected a pattern, found {Describe(Current)}: a value such as `0` or `\"GET\"`, a name, "
                        + "`_`, a variant such as `Done(id)`, or `some v`."
                );
                return GreenFactory.NamePattern(Missing(IdentifierToken));
        }
    }

    GreenNode ParseLiteralPattern()
    {
        GreenNode value = CurrentKind switch
        {
            MinusToken => GreenFactory.UnaryExpression(
                Eat(),
                GreenFactory.LiteralExpression(CurrentKind is FloatLiteralToken ? Eat() : Expect(IntLiteralToken))
            ),
            StringStartToken => ParseText(),
            IntLiteralToken or FloatLiteralToken or CharLiteralToken or TrueKeyword or FalseKeyword or NoneKeyword =>
                GreenFactory.LiteralExpression(Eat()),
            _ => GreenFactory.LiteralExpression(Expect(IntLiteralToken)),
        };
        return GreenFactory.LiteralPattern(value);
    }

    static bool StartsPattern(SyntaxKind kind) =>
        kind
            is IdentifierToken
                or OpenParenToken
                or MinusToken
                or IntLiteralToken
                or FloatLiteralToken
                or CharLiteralToken
                or StringStartToken
                or TrueKeyword
                or FalseKeyword
                or NoneKeyword;
}
