using Race.Syntax.Green;
using static Race.Syntax.SyntaxKind;

namespace Race.Syntax;

// Expressions, lowest precedence first: grammar.ebnf, "expressions", and spec 7.1.
internal sealed partial class Parser
{
    GreenNode ParseExpression()
    {
        // A Python habit: `lambda w: w.length`.
        if (Current is { Kind: IdentifierToken, Text: "lambda" } && Peek(1) == IdentifierToken && Peek(2) == ColonToken)
        {
            Report(
                "python-lambda",
                CurrentSpan,
                $"Race writes a function value with `=>`, without `lambda`: `{TokenAt(index + 1).Text} => ...`."
            );
            Skip();
            var parameter = Eat();
            Skip();
            return GreenFactory.LambdaExpression(parameter, null, Missing(FatArrowToken), ParseExpression());
        }
        if (AtLambda())
            return CurrentKind == IdentifierToken
                ? GreenFactory.LambdaExpression(Eat(), null, Eat(), ParseExpression())
                : GreenFactory.LambdaExpression(null, ParseParameterList(), Expect(FatArrowToken), ParseExpression());
        return CurrentKind switch
        {
            FailKeyword => GreenFactory.FailExpression(Eat(), ParseExpression()),
            TryKeyword => GreenFactory.TryExpression(Eat(), ParseExpression()),
            IfKeyword => ParseConditional(),
            _ => ParseOr(),
        };
    }

    GreenNode ParseConditional()
    {
        var ifKeyword = Eat();
        var condition = ParseExpression();
        if (CurrentKind != ThenKeyword)
        {
            Report(
                "conditional-without-then",
                new TextSpan(PreviousEnd(), 0),
                "A conditional value reads `if condition then a else b`: add `then` after the condition. "
                    + "An `if` that starts a block is a statement of its own."
            );
            if (CurrentKind == NewLineToken)
                return GreenFactory.ConditionalExpression(
                    ifKeyword,
                    condition,
                    Missing(ThenKeyword),
                    GreenFactory.NameExpression(Missing(IdentifierToken)),
                    Missing(ElseKeyword),
                    GreenFactory.NameExpression(Missing(IdentifierToken))
                );
        }
        var then = Accept(ThenKeyword) ?? Missing(ThenKeyword);
        var outer = elseEndsExpression;
        elseEndsExpression = true;
        var whenTrue = ParseExpression();
        elseEndsExpression = outer;
        var elseKeyword = Expect(
            ElseKeyword,
            "conditional-without-else",
            "A conditional value needs both branches: add `else` and the value to use when the condition is false."
        );
        // Without its `else`, the conditional has no second value either: nothing more to report.
        var whenFalse = elseKeyword.Text.Length > 0 ? ParseExpression() : GreenFactory.NameExpression(Missing(IdentifierToken));
        return GreenFactory.ConditionalExpression(ifKeyword, condition, then, whenTrue, elseKeyword, whenFalse);
    }

    GreenNode ParseOr() => ParseLogical(ParseAnd, OrKeyword, BarToken);

    GreenNode ParseAnd() => ParseLogical(ParseNot, AndKeyword, AmpersandToken);

    // `and` and `or`. Their C spellings, `&&` and `||`, are reported and read as the words.
    GreenNode ParseLogical(Func<GreenNode> parseOperand, SyntaxKind word, SyntaxKind symbol)
    {
        var left = parseOperand();
        while (true)
        {
            GreenToken op;
            if (CurrentKind == word)
                op = Eat();
            else if (AtDoubled(symbol))
            {
                var (wordText, symbolText) = (SyntaxFacts.GetText(word), SyntaxFacts.GetText(symbol));
                Report(
                    word == AndKeyword ? "use-and" : "use-or",
                    new TextSpan(CurrentSpan.Start, 2),
                    $"Race writes `{wordText}`, not `{symbolText}{symbolText}`."
                );
                Skip();
                Skip();
                op = Missing(word);
            }
            else
                return left;
            left = GreenFactory.BinaryExpression(left, null, op, parseOperand());
        }
    }

    GreenNode ParseNot()
    {
        if (CurrentKind == BangToken)
        {
            Report("use-not", CurrentSpan, "Race writes `not x`, not `!x`.");
            Skip();
            return GreenFactory.UnaryExpression(Missing(NotKeyword), ParseNot());
        }
        return CurrentKind == NotKeyword ? GreenFactory.UnaryExpression(Eat(), ParseNot()) : ParseComparison();
    }

    // A single comparison or `is` test: they do not chain.
    GreenNode ParseComparison()
    {
        var left = ParseFallback();
        if (CurrentKind == IsKeyword)
            return GreenFactory.IsExpression(left, Eat(), Accept(NotKeyword), ParsePattern());
        if (CurrentKind == NotKeyword && Peek(1) == InKeyword)
            return GreenFactory.BinaryExpression(left, Eat(), Eat(), ParseFallback());
        if (!AtComparison())
            return left;
        var op = Eat();
        var right = ParseFallback();
        var comparison = GreenFactory.BinaryExpression(left, null, op, right);
        if (!AtComparison())
            return comparison;
        // A Python habit: `0 <= x < 10`.
        var span = CurrentSpan;
        var second = Eat();
        var last = ParseFallback();
        Report(
            "chained-comparison",
            span,
            $"Race does not chain comparisons: write `{Text(left)} {op.Text} {Text(right)} and {Text(right)} "
                + $"{second.Text} {Text(last)}`."
        );
        return GreenFactory.BinaryExpression(comparison, null, second, last);
    }

    bool AtComparison() =>
        CurrentKind
            is EqualsEqualsToken
                or BangEqualsToken
                or LessThanToken
                or LessThanEqualsToken
                or GreaterThanEqualsToken
                or InKeyword
        || CurrentKind == GreaterThanToken && !AtJoined(GreaterThanEqualsToken);

    // `x else y` and `x else fail e`, right-associative.
    GreenNode ParseFallback()
    {
        var left = ParseLeftAssociative(ParseBitXor, kind => kind == BarToken && !AtDoubled(BarToken));
        if (CurrentKind != ElseKeyword || elseEndsExpression)
            return left;
        var elseKeyword = Eat();
        var right = CurrentKind == FailKeyword ? GreenFactory.FailExpression(Eat(), ParseExpression()) : ParseFallback();
        return GreenFactory.BinaryExpression(left, null, elseKeyword, right);
    }

    GreenNode ParseBitXor() => ParseLeftAssociative(ParseBitAnd, kind => kind == CaretToken);

    GreenNode ParseBitAnd() => ParseLeftAssociative(ParseShift, kind => kind == AmpersandToken && !AtDoubled(AmpersandToken));

    GreenNode ParseShift()
    {
        var left = ParseAdditive();
        while (true)
        {
            GreenToken shift;
            if (CurrentKind == LessThanLessThanToken)
                shift = Eat();
            else if (AtJoined(GreaterThanToken))
                shift = EatJoined(GreaterThanGreaterThanToken);
            else
                return left;
            left = GreenFactory.BinaryExpression(left, null, shift, ParseAdditive());
        }
    }

    GreenNode ParseAdditive() => ParseLeftAssociative(ParseMultiplicative, kind => kind is PlusToken or MinusToken);

    GreenNode ParseMultiplicative() =>
        ParseLeftAssociative(ParseUnary, kind => kind is StarToken or SlashToken or PercentToken);

    GreenNode ParseUnary() =>
        CurrentKind is MinusToken or TildeToken ? GreenFactory.UnaryExpression(Eat(), ParseUnary()) : ParsePower();

    // `**` is right-associative and binds tighter than a sign on its left: -x ** 2 is -(x ** 2).
    GreenNode ParsePower()
    {
        var left = ParsePostfix();
        return CurrentKind == StarStarToken ? GreenFactory.BinaryExpression(left, null, Eat(), ParseUnary()) : left;
    }

    GreenNode ParseLeftAssociative(Func<GreenNode> parseOperand, Func<SyntaxKind, bool> isOperator)
    {
        var left = parseOperand();
        while (isOperator(CurrentKind))
            left = GreenFactory.BinaryExpression(left, null, Eat(), parseOperand());
        return left;
    }

    GreenNode ParsePostfix()
    {
        var expression = ParsePrimary();
        while (true)
        {
            switch (CurrentKind)
            {
                case OpenParenToken:
                    expression = GreenFactory.CallExpression(expression, ParseArgumentList());
                    break;
                case OpenBracketToken:
                    expression = GreenFactory.IndexExpression(
                        expression,
                        Eat(),
                        InBrackets(ParseIndex),
                        Expect(CloseBracketToken)
                    );
                    break;
                case DotToken:
                    expression = GreenFactory.MemberAccessExpression(expression, Eat(), ExpectName());
                    break;
                case PipeToken or ParallelPipeToken:
                    expression = GreenFactory.PipeExpression(expression, Eat(), ParseStage());
                    break;
                case FanOutToken:
                    var fanOut = Eat();
                    var functions =
                        CurrentKind == OpenBracketToken
                            ? ParseList()
                            : GreenFactory.ListExpression(Expect(OpenBracketToken), null, Missing(CloseBracketToken));
                    expression = GreenFactory.PipeExpression(expression, fanOut, functions);
                    break;
                default:
                    return expression;
            }
        }
    }

    // A pipeline stage is a function, by name or path, called with its other arguments: `map(f)`, `stats.mean()`.
    GreenNode ParseStage()
    {
        GreenNode function = GreenFactory.NameExpression(ExpectName());
        while (CurrentKind == DotToken)
            function = GreenFactory.MemberAccessExpression(function, Eat(), ExpectName());
        var arguments =
            CurrentKind == OpenParenToken
                ? ParseArgumentList()
                : GreenFactory.ArgumentList(Expect(OpenParenToken), null, Missing(CloseParenToken));
        return GreenFactory.CallExpression(function, arguments);
    }

    GreenNode ParseIndex()
    {
        var start = CurrentKind == ColonToken ? null : ParseExpression();
        if (CurrentKind != ColonToken)
            return start!;
        var colon = Eat();
        var end = CurrentKind == CloseBracketToken ? null : ParseExpression();
        return GreenFactory.SliceExpression(start, colon, end);
    }

    GreenNode ParseArgumentList() =>
        GreenFactory.ArgumentList(
            Eat(),
            InBrackets(() => ParseSeparated(ParseArgument, CloseParenToken)),
            Expect(CloseParenToken)
        );

    GreenNode ParseArgument()
    {
        if (CurrentKind != IdentifierToken || Peek(1) is not (ColonToken or EqualsToken))
            return GreenFactory.Argument(null, null, ParseExpression());
        var name = Eat();
        if (CurrentKind == ColonToken)
            return GreenFactory.Argument(name, Eat(), ParseExpression());
        // A Python habit: `height=3.0`.
        Report("named-argument-equals", CurrentSpan, $"Race names an argument with `:`, not `=`: write `{name.Text}: ...`.");
        Skip();
        return GreenFactory.Argument(name, Missing(ColonToken), ParseExpression());
    }

    GreenNode ParsePrimary()
    {
        // A Python habit: f-strings.
        if (Current is { Kind: IdentifierToken, Text: "f" } && Peek(1) == StringStartToken && AtAdjacent())
        {
            Report("f-string", CurrentSpan, "Every text is interpolated in Race: remove the `f` before the quote.");
            Skip();
            return ParseText();
        }
        if (SyntaxFacts.IsPredefinedType(CurrentKind) || CurrentKind is IdentifierToken or SelfKeyword)
            return GreenFactory.NameExpression(Eat());
        switch (CurrentKind)
        {
            case IntLiteralToken or FloatLiteralToken or CharLiteralToken or TrueKeyword or FalseKeyword or NoneKeyword:
                return GreenFactory.LiteralExpression(Eat());
            case StringStartToken:
                return ParseText();
            case OpenParenToken:
                return ParseParenthesized();
            case OpenBracketToken:
                return ParseList();
            case OpenBraceToken:
                return GreenFactory.MapExpression(
                    Eat(),
                    InBrackets(() => ParseSeparated(ParseMapEntry, CloseBraceToken)),
                    Expect(CloseBraceToken)
                );
            case AsyncKeyword or AwaitKeyword or PartialKeyword or SpawnKeyword or UnsafeKeyword:
                return GreenFactory.NameExpression(ExpectName());
            default:
                Report(
                    "expected-expression",
                    CurrentSpan,
                    $"Expected an expression, found {Describe(Current)}: a value, a name, a call..."
                );
                return GreenFactory.NameExpression(Missing(IdentifierToken));
        }
    }

    GreenNode ParseParenthesized()
    {
        var open = Eat();
        return InBrackets(() =>
        {
            var first = ParseExpression();
            if (CurrentKind != CommaToken)
                return GreenFactory.ParenthesizedExpression(open, first, Expect(CloseParenToken));
            var elements = new List<GreenElement> { first };
            while (CurrentKind == CommaToken)
            {
                elements.Add(Eat());
                if (CurrentKind == CloseParenToken)
                    break;
                elements.Add(ParseExpression());
            }
            return GreenFactory.TupleExpression(open, List(elements), Expect(CloseParenToken));
        });
    }

    GreenNode ParseList() =>
        GreenFactory.ListExpression(
            Eat(),
            InBrackets(() => ParseSeparated(ParseExpression, CloseBracketToken)),
            Expect(CloseBracketToken)
        );

    GreenNode ParseMapEntry() => GreenFactory.MapEntry(ParseExpression(), Expect(ColonToken), ParseExpression());

    GreenNode ParseText()
    {
        var start = Eat();
        var contents = new List<GreenElement>();
        while (CurrentKind is StringTextToken or OpenBraceToken)
            contents.Add(CurrentKind == StringTextToken ? GreenFactory.TextPart(Eat()) : ParseInterpolation());
        return GreenFactory.TextExpression(start, List(contents), Expect(StringEndToken));
    }

    GreenNode ParseInterpolation()
    {
        var open = Eat();
        var expression = InBrackets(ParseExpression);
        if (CurrentKind is not (ColonToken or CloseBraceToken))
        {
            Report("unexpected-token", CurrentSpan, $"Unexpected {Describe(Current)}: the hole should end here.");
            while (CurrentKind is not (ColonToken or CloseBraceToken or StringEndToken or EndOfFileToken))
                Skip();
        }
        var format = CurrentKind == ColonToken ? GreenFactory.FormatClause(Eat(), Accept(FormatSpecToken)) : null;
        return GreenFactory.Interpolation(open, expression, format, Expect(CloseBraceToken));
    }

    // Grammar note 1: `x =>` and `(...) =>` start a lambda.
    bool AtLambda() =>
        CurrentKind == IdentifierToken
            ? Peek(1) == FatArrowToken
            : CurrentKind == OpenParenToken && ClosingBracket(index) is { } close && TokenAt(close + 1).Kind == FatArrowToken;
}
