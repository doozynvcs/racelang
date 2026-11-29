using Race.Syntax.Green;
using static Race.Syntax.SyntaxKind;

namespace Race.Syntax;

// Statements, blocks and `match`: grammar.ebnf, "statements".
internal sealed partial class Parser
{
    GreenNode ParseBlock()
    {
        var (newLine, indent, statements, dedent) = ParseIndented(ParseStatement);
        return GreenFactory.Block(newLine, indent, statements, dedent);
    }

    GreenNode ParseStatement()
    {
        if (AtVariable())
            return ParseVariable();
        switch (CurrentKind)
        {
            // Rust, C# and JavaScript habits: `let x = 1`, `let mut x = 1`, `var x = 1`.
            case IdentifierToken when Current.Text is "let" or "var" && Peek(1) is IdentifierToken or MutKeyword:
            {
                var word = Current.Text;
                return ParseVariable(head =>
                    (
                        "let-and-var",
                        head.StartsWith("mut ", StringComparison.Ordinal)
                            ? $"Race declares a name without `{word}`: write `{head} is ...`."
                            : $"Race declares a name without `{word}`: write `{head} is ...`, or `mut {head} is ...` for "
                                + "a name whose value changes."
                    )
                );
            }
            // A Python habit, `def greet(name):`, and the declarations of Race before version 0.1, `def total as 0`.
            case IdentifierToken when Current.Text == "def" && Peek(1) == IdentifierToken && Peek(2) == OpenParenToken:
            {
                ReportPythonDef();
                var incomplete = GreenFactory.IncompleteStatement(SkipRestOfLine());
                SkipBlock();
                return incomplete;
            }
            case IdentifierToken when Current.Text == "def" && Peek(1) is IdentifierToken or MutKeyword or OpenParenToken:
                return ParseVariable(head => ("no-def", $"Race declares a name without `def`: write `{head} is ...`."));
            case ElseKeyword:
            {
                Report(
                    "else-without-if",
                    CurrentSpan,
                    "This `else` has no `if` just above it: line it up with the `if` it belongs to, or remove it."
                );
                var incomplete = GreenFactory.IncompleteStatement(SkipRestOfLine());
                SkipBlock();
                return incomplete;
            }
            case ReturnKeyword:
            {
                var keyword = Eat();
                if (CurrentKind == NewLineToken)
                    return GreenFactory.ReturnStatement(keyword, null, Eat());
                var (value, newLine) = ParseValue();
                return GreenFactory.ReturnStatement(keyword, value, newLine);
            }
            case IfKeyword:
                return ParseIf();
            case WhileKeyword:
                return GreenFactory.WhileStatement(Eat(), ParseExpression(), ParseBlock());
            case ForKeyword:
                return ParseFor(null);
            case ParallelKeyword when Peek(1) == ForKeyword:
                return ParseFor(Eat());
            case ParallelKeyword:
                return GreenFactory.ParallelStatement(Eat(), ParseBlock());
            case LockKeyword:
                return GreenFactory.LockStatement(Eat(), ParseSeparatedOnLine(ParseExpression), ParseBlock());
            case MatchKeyword:
                return GreenFactory.ExpressionStatement(ParseMatch(), null);
            case BreakKeyword or ContinueKeyword or PassKeyword:
                return GreenFactory.SimpleStatement(Eat(), ExpectNewLine());
            case YieldKeyword:
                return GreenFactory.YieldStatement(Eat(), ParseExpression(), ExpectNewLine());
            case AssertKeyword:
            {
                var keyword = Eat();
                var condition = ParseExpression();
                var comma = Accept(CommaToken);
                var message = comma is null ? null : ParseExpression();
                return GreenFactory.AssertStatement(keyword, condition, comma, message, ExpectNewLine());
            }
            case ConstKeyword
            or PublicKeyword
            or InternalKeyword
            or PrivateKeyword
            or FnKeyword
            or StructKeyword
            or RecordKeyword
            or ClassKeyword
            or EnumKeyword
            or InterfaceKeyword
            or TypeKeyword:
                return GreenFactory.DeclarationStatement(ParseMember(local: true));
            default:
                return ParseExpressionStatement();
        }
    }

    // Spec 6.1: a statement that starts with `mut`, `shared` or `atomic`, or with a name or a tuple of names followed by
    // `is` or `:`, declares a variable. An `is` test cannot start a statement, so `name is` is never one. `as` there
    // is the declaration of Race before version 0.1, reported by ParseVariable.
    bool AtVariable()
    {
        if (CurrentKind is MutKeyword or SharedKeyword or AtomicKeyword)
            return true;
        var after = CurrentKind switch
        {
            IdentifierToken => Peek(1),
            OpenParenToken when ClosingBracket(index) is { } close => TokenAt(close + 1).Kind,
            _ => None,
        };
        return after is IsKeyword or ColonToken or AsKeyword;
    }

    // `name is value`, `mut total: float is 0.0`, `(low, high) is bounds`. After a habit of another language (`let`,
    // `var`, `def`), the habit's word is skipped, then reported with the declaration it stands for: `mut count`.
    GreenNode ParseVariable(Func<string, (string Code, string Message)>? habit = null)
    {
        var habitSpan = CurrentSpan;
        if (habit is not null)
            Skip();
        var modifier = CurrentKind is MutKeyword or SharedKeyword or AtomicKeyword ? Eat() : null;
        var binding = ParseSinglePattern();
        var type = ParseTypeAnnotationIfAny();
        var head = (modifier is null ? "" : modifier.Text + " ") + Text(binding) + (type is null ? "" : Text(type));
        if (habit?.Invoke(head) is (string code, string message))
            Report(code, habitSpan, message);

        GreenToken isKeyword;
        if (CurrentKind is EqualsToken or AsKeyword)
        {
            // Python and JavaScript habits, `total = 0`, and Race before version 0.1, `total as 0`.
            if (habit is null)
                Report(
                    "declare-with-is",
                    CurrentSpan,
                    CurrentKind == EqualsToken
                        ? $"Race declares a name with `is`, not `=`: write `{head} is ...`. `=` gives a new value to a "
                            + "name declared with `mut`."
                        : $"Race declares a name with `is`, not `as`: write `{head} is ...`."
                );
            Skip();
            isKeyword = Missing(IsKeyword);
        }
        else
            isKeyword = Expect(IsKeyword);
        var (value, newLine) = ParseValue();
        return GreenFactory.VariableStatement(modifier, binding, type, isKeyword, value, newLine);
    }

    GreenNode ParseIf()
    {
        var ifKeyword = Eat();
        var condition = ParseExpression();
        var body = ParseBlock();
        var clauses = new List<GreenElement>();
        while (CurrentKind == ElseKeyword || Current is { Kind: IdentifierToken, Text: "elif" })
        {
            if (CurrentKind == IdentifierToken)
            {
                Report("elif", CurrentSpan, "Race writes `else if`, not `elif`.");
                Skip();
                clauses.Add(GreenFactory.ElseClause(Missing(ElseKeyword), Missing(IfKeyword), ParseExpression(), ParseBlock()));
                continue;
            }
            var elseKeyword = Eat();
            var elseIf = Accept(IfKeyword);
            var elseCondition = elseIf is null ? null : ParseExpression();
            clauses.Add(GreenFactory.ElseClause(elseKeyword, elseIf, elseCondition, ParseBlock()));
        }
        return GreenFactory.IfStatement(ifKeyword, condition, body, List(clauses));
    }

    GreenNode ParseFor(GreenToken? parallel) =>
        GreenFactory.ForStatement(parallel, Eat(), ParseSinglePattern(), Expect(InKeyword), ParseExpression(), ParseBlock());

    // An expression, then either an assignment operator and a value, or the end of the line.
    GreenNode ParseExpressionStatement()
    {
        var expression = ParseExpression();
        if (EatAssignmentOperator() is { } assignment)
        {
            var (value, newLine) = ParseValue();
            return GreenFactory.AssignmentStatement(expression, assignment, value, newLine);
        }
        return GreenFactory.ExpressionStatement(expression, ExpectNewLine());
    }

    GreenToken? EatAssignmentOperator()
    {
        if (
            CurrentKind
            is EqualsToken
                or PlusEqualsToken
                or MinusEqualsToken
                or StarEqualsToken
                or SlashEqualsToken
                or PercentEqualsToken
                or AmpersandEqualsToken
                or BarEqualsToken
                or CaretEqualsToken
                or LessThanLessThanEqualsToken
        )
            return Eat();
        return AtJoined(GreaterThanEqualsToken) ? EatJoined(GreaterThanGreaterThanEqualsToken) : null;
    }

    // Grammar `value`: an expression and its line break, or a `match`, which ends with its arms.
    (GreenNode Value, GreenToken? NewLine) ParseValue() =>
        CurrentKind == MatchKeyword ? (ParseMatch(), null) : (ParseExpression(), ExpectNewLine());

    GreenNode ParseMatch()
    {
        var match = Eat();
        var value = ParseExpression();
        var (newLine, indent, arms, dedent) = ParseIndented(ParseMatchArm);
        return GreenFactory.MatchExpression(match, value, newLine, indent, arms, dedent);
    }

    GreenNode ParseMatchArm()
    {
        var pattern = ParsePattern();
        var guard = CurrentKind == IfKeyword ? GreenFactory.MatchGuard(Eat(), ParseOr()) : null;
        if (CurrentKind == NewLineToken || CurrentKind == ColonToken && Peek(1) == NewLineToken)
            return GreenFactory.MatchArm(pattern, guard, null, null, ParseBlock());
        var arrow = Expect(
            FatArrowToken,
            "expected-arrow",
            "Expected `=>` between the pattern and its value, as in `0 => \"zero\"`."
        );
        // After `=>`: return, break, continue, pass, an assignment or an expression (an `if` there is a conditional).
        var body = CurrentKind is ReturnKeyword or BreakKeyword or ContinueKeyword or PassKeyword
            ? ParseStatement()
            : ParseExpressionStatement();
        return GreenFactory.MatchArm(pattern, guard, arrow, body, null);
    }
}
