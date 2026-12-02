using Race.Syntax.Green;
using static Race.Syntax.SyntaxKind;

namespace Race.Syntax;

// Types: grammar.ebnf, "types".
internal sealed partial class Parser
{
    GreenNode ParseType()
    {
        var type = ParseValueType();
        return CurrentKind == BangToken ? GreenFactory.ResultType(type, Eat(), ParseValueType()) : type;
    }

    GreenNode ParseValueType()
    {
        var type = ParsePrimaryType();
        while (CurrentKind == OpenBracketToken)
        {
            var open = Eat();
            var size = CurrentKind switch
            {
                IntLiteralToken => GreenFactory.LiteralType(Eat()),
                var kind when kind == IdentifierToken || SyntaxFacts.IsInheritanceKeyword(kind) => GreenFactory.NamedType(
                    ParsePath(),
                    null
                ),
                _ => null,
            };
            type = GreenFactory.ArrayType(type, open, size, Expect(CloseBracketToken));
        }
        return CurrentKind == QuestionToken ? GreenFactory.OptionalType(type, Eat()) : type;
    }

    GreenNode ParsePrimaryType()
    {
        if (SyntaxFacts.IsPredefinedType(CurrentKind))
            return GreenFactory.PredefinedType(Eat());
        switch (CurrentKind)
        {
            case var kind when kind == IdentifierToken || SyntaxFacts.IsInheritanceKeyword(kind):
                return ParseNamedType();
            case OpenParenToken:
                return GreenFactory.TupleType(
                    Eat(),
                    InBrackets(() => ParseSeparated(ParseType, CloseParenToken)),
                    Expect(CloseParenToken)
                );
            case FnKeyword:
                return GreenFactory.FunctionType(
                    Eat(),
                    Expect(OpenParenToken),
                    InBrackets(() => ParseSeparated(ParseType, CloseParenToken)),
                    Expect(CloseParenToken),
                    ParseReturnClause(ParseType)
                );
            default:
                Report(DiagnosticCatalog.ExpectedType, CurrentSpan, MessageId.ExpectedType, Describe("found", Current));
                return GreenFactory.NamedType(GreenFactory.Path(GreenFactory.List(Missing(IdentifierToken))), null);
        }
    }

    GreenNode ParseTypeArgument() => CurrentKind == IntLiteralToken ? GreenFactory.LiteralType(Eat()) : ParseType();
}
