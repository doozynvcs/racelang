using System.Collections.Immutable;
using Race.Syntax.Green;
using static Race.Syntax.SyntaxKind;

namespace Race.Syntax;

/// <summary>
/// Builds the green tree of a file from its tokens after layout, by recursive descent over grammar.ebnf. It never
/// stops at an error: a missing token is created empty and reported, and a token that fits nowhere is reported and
/// kept in the trivia of the next one, so the tree always holds the whole source.
/// </summary>
internal sealed class Parser
{
    readonly ImmutableArray<GreenToken> tokens;
    readonly int[] starts; // where each token's full text starts in the source
    readonly List<Diagnostic> diagnostics = [];
    readonly List<GreenTrivia> skipped = []; // skipped tokens, waiting for the next token to carry them
    int index;

    // Grammar note 2: in the then branch of a conditional, the first `else` at its level ends the branch.
    bool elseEndsExpression;

    // Only in an interface may a function have no body: it is then a required method.
    bool inInterface;

    // Statements at the top of a file are reported once per run of lines, not once per line.
    bool strayCodeReported;

    Parser(ImmutableArray<GreenToken> tokens)
    {
        this.tokens = tokens;
        starts = new int[tokens.Length];
        for (var i = 1; i < tokens.Length; i++)
            starts[i] = starts[i - 1] + tokens[i - 1].FullWidth;
    }

    public static (GreenNode Root, ImmutableArray<Diagnostic> Diagnostics) Parse(ImmutableArray<GreenToken> tokens)
    {
        var parser = new Parser(tokens);
        var root = parser.ParseCompilationUnit();
        return (root, [.. parser.diagnostics]);
    }

    // ------------------------------------------------------------------------------------------- file and members

    GreenNode ParseCompilationUnit()
    {
        var declarations = new List<GreenElement>();
        var strayIndents = 0;
        while (CurrentKind != EndOfFileToken)
        {
            if (SkipStrayLayout(ref strayIndents))
                continue;
            var start = index;
            declarations.Add(
                CurrentKind switch
                {
                    ModuleKeyword => GreenFactory.ModuleDeclaration(Eat(), ParsePath(), ExpectNewLine()),
                    UseKeyword => ParseUse(),
                    _ => ParseMember(),
                }
            );
            if (index == start)
                Skip();
        }
        return GreenFactory.CompilationUnit(List(declarations), Eat());
    }

    GreenNode ParseUse()
    {
        var use = Eat();
        var python = Current is { Kind: IdentifierToken, Text: "python" } && Peek(1) == IdentifierToken ? Eat() : null;
        var path = ParsePath();
        var alias = CurrentKind == AsKeyword ? ParseAlias() : null;
        var selection = alias is null && CurrentKind == ColonToken ? ParseUseSelection() : null;
        return GreenFactory.UseDeclaration(use, python, path, alias, selection, ExpectNewLine());
    }

    GreenNode ParseAlias() => GreenFactory.Alias(Eat(), ExpectName());

    GreenNode ParseUseSelection()
    {
        var colon = Eat();
        if (CurrentKind != OpenBraceToken)
            return GreenFactory.UseSelection(colon, null, GreenFactory.List(ParseUseName()), null);
        return GreenFactory.UseSelection(colon, Eat(), ParseSeparated(ParseUseName, CloseBraceToken), Expect(CloseBraceToken));
    }

    GreenNode ParseUseName() => GreenFactory.UseName(ExpectName(), CurrentKind == AsKeyword ? ParseAlias() : null);

    GreenNode ParsePath()
    {
        var parts = new List<GreenElement> { ExpectName() };
        while (CurrentKind == DotToken && Peek(1) == IdentifierToken)
        {
            parts.Add(Eat());
            parts.Add(Eat());
        }
        return GreenFactory.Path(List(parts));
    }

    // Items and members share one rule: P2 checks which declarations are valid where. A local declaration (`const`
    // in a function) has no visibility.
    GreenNode ParseMember(bool local = false)
    {
        var declarationStart = CurrentSpan;
        var modifiers = new List<GreenElement>();
        while (
            CurrentKind
                is PublicKeyword
                    or InternalKeyword
                    or PrivateKeyword
                    or StaticKeyword
                    or ReadonlyKeyword
                    or LazyKeyword
                    or SharedKeyword
                    or AtomicKeyword
        )
            modifiers.Add(Eat());
        var list = List(modifiers);

        var field = CurrentKind == IdentifierToken && Peek(1) == ColonToken;
        var declaration =
            CurrentKind
            is ConstKeyword
                or TypeKeyword
                or FnKeyword
                or StructKeyword
                or RecordKeyword
                or ClassKeyword
                or EnumKeyword
                or InterfaceKeyword;
        if (declaration || field)
            strayCodeReported = false;
        // Spec 4.2: every item and member states its visibility, except interface members and enum variants.
        if (
            (declaration || field)
            && !local
            && !inInterface
            && !modifiers.Any(modifier => modifier.Kind is PublicKeyword or InternalKeyword or PrivateKeyword)
        )
            Report(
                "missing-visibility",
                declarationStart,
                $"Every declaration starts with its visibility, which has no default: write `private {Head(modifiers)}` "
                    + "to keep it to itself, or `internal` or `public` to share it."
            );

        switch (CurrentKind)
        {
            case ConstKeyword:
                return GreenFactory.ConstDeclaration(
                    list,
                    Eat(),
                    ExpectName(),
                    ParseTypeAnnotationIfAny(),
                    Expect(EqualsToken),
                    ParseExpression(),
                    ExpectNewLine()
                );
            case TypeKeyword:
                return GreenFactory.TypeAliasDeclaration(
                    list,
                    Eat(),
                    ExpectName(),
                    ParseGenericParameters(),
                    Expect(EqualsToken),
                    ParseType(),
                    ExpectNewLine()
                );
            case FnKeyword:
                return ParseFunction(list);
            case StructKeyword or RecordKeyword or ClassKeyword or EnumKeyword or InterfaceKeyword:
            {
                var keyword = Eat();
                var name = ExpectName();
                var generics = ParseGenericParameters();
                if (CurrentKind == OpenParenToken)
                {
                    Report(
                        "inheritance",
                        CurrentSpan,
                        $"Race has no inheritance: types share behavior through interfaces, as in `{keyword.Text} "
                            + $"{name.Text} implements {(Peek(1) == IdentifierToken ? TokenAt(index + 1).Text : "Shape")}`."
                    );
                    SkipParenthesized();
                }
                var implements =
                    CurrentKind == ImplementsKeyword
                        ? GreenFactory.ImplementsClause(Eat(), ParseSeparatedNamedTypes(CommaToken))
                        : null;
                var outer = inInterface;
                inInterface = keyword.Kind == InterfaceKeyword;
                var body = ParseMemberBlock();
                inInterface = outer;
                return GreenFactory.TypeDeclaration(list, keyword, name, generics, implements, body);
            }
            case PassKeyword:
                return GreenFactory.PassMember(list, Eat(), ExpectNewLine());
            case IdentifierToken when Peek(1) == ColonToken:
                return ParseFieldOrProperty(list);
            // Spec 2.2: a variant starts with an uppercase letter.
            case IdentifierToken when char.IsUpper(Current.Text[0]):
                return GreenFactory.EnumVariant(
                    list,
                    Eat(),
                    CurrentKind == OpenParenToken ? ParseParameterList() : null,
                    ExpectNewLine()
                );
            default:
                ReportMisplacedLine();
                var incomplete = GreenFactory.IncompleteMember(list, SkipRestOfLine());
                SkipBlock();
                return incomplete;
        }
    }

    // A line that is not a declaration, at the top of a file or in a type: explain the habit it most likely comes from.
    void ReportMisplacedLine()
    {
        if (Current is { Kind: IdentifierToken, Text: "import" or "from" })
        {
            var module = TokenAt(index + 1).Text;
            Report(
                "python-import",
                CurrentSpan,
                Current.Text == "from" && TokenAt(index + 3) is { Kind: IdentifierToken } name
                    ? $"Race imports with `use`: write `use python {module}:{name.Text}` to take a name from a Python "
                        + "package. The standard library is under `std`, as in `use std.time:now`."
                    : $"Race imports with `use`: write `use python {module}` for a Python package. The standard "
                        + "library is under `std`, as in `use std:math`."
            );
        }
        else if (CurrentKind == DefKeyword && Peek(1) == IdentifierToken && Peek(2) == OpenParenToken)
            Report(
                "python-def",
                CurrentSpan,
                $"Functions are declared with `fn` and their visibility: write `private fn {TokenAt(index + 1).Text}`. "
                    + "Inside a function, `def` gives a value to a name."
            );
        else if (
            CurrentKind
                is DefKeyword
                    or IfKeyword
                    or ForKeyword
                    or WhileKeyword
                    or MatchKeyword
                    or ReturnKeyword
                    or AssertKeyword
                    or ParallelKeyword
                    or LockKeyword
                    or TryKeyword
                    or YieldKeyword
            || CurrentKind == IdentifierToken && char.IsLower(Current.Text[0])
        )
        {
            if (!strayCodeReported)
                Report(
                    "code-outside-function",
                    CurrentSpan,
                    "Statements belong inside a function: move this line into `private fn main`, which runs when the "
                        + "program starts."
                );
            strayCodeReported = true;
        }
        else
            Report(
                "expected-declaration",
                CurrentSpan,
                $"Expected a declaration, found {Describe(Current)}. A file holds `use` lines, then declarations such "
                    + "as `private fn main`, `private const LIMIT = 10` or `private struct Point`."
            );
    }

    // The start of a declaration, to show it with its visibility: `fn main`, `static lazy table`, `debug:`.
    string Head(List<GreenElement> modifiers)
    {
        var words = modifiers.Select(modifier => ((GreenToken)modifier).Text).Append(Current.Text);
        if (Peek(1) == IdentifierToken)
            words = words.Append(TokenAt(index + 1).Text);
        return string.Join(" ", words) + (Peek(1) == ColonToken ? ": ..." : "");
    }

    GreenNode ParseFunction(GreenNode? modifiers)
    {
        var fn = Eat();
        var name = ExpectName();
        var generics = ParseGenericParameters();
        var parameters = CurrentKind == OpenParenToken ? ParseParameterList() : null;
        var returnType = CurrentKind == ArrowToken ? GreenFactory.ReturnClause(Eat(), ParseValueType()) : null;
        var errorType = CurrentKind == BangToken ? GreenFactory.ErrorClause(Eat(), ParseValueType()) : null;
        // A body is an indented block; a required interface method ends with its line.
        var body = !inInterface || CurrentKind == NewLineToken && Peek(1) == IndentToken ? ParseBlock() : null;
        var newLine = body is null ? ExpectNewLine() : null;
        return GreenFactory.FunctionDeclaration(
            modifiers,
            fn,
            name,
            generics,
            parameters,
            returnType,
            errorType,
            body,
            newLine
        );
    }

    GreenNode ParseFieldOrProperty(GreenNode? modifiers)
    {
        var name = Eat();
        var type = GreenFactory.TypeAnnotation(Eat(), ParseType());
        if (CurrentKind == FatArrowToken)
        {
            var arrow = Eat();
            var (value, newLine) = ParseValue();
            return GreenFactory.PropertyDeclaration(modifiers, name, type, arrow, value, newLine);
        }
        var defaultValue = CurrentKind == EqualsToken ? GreenFactory.EqualsValueClause(Eat(), ParseExpression()) : null;
        return GreenFactory.FieldDeclaration(modifiers, name, type, defaultValue, ExpectNewLine());
    }

    GreenNode ParseMemberBlock()
    {
        var (newLine, indent, members, dedent) = ParseIndented(() => ParseMember());
        return GreenFactory.MemberBlock(newLine, indent, members, dedent);
    }

    GreenNode? ParseGenericParameters() =>
        CurrentKind == LessThanToken
            ? GreenFactory.GenericParameterList(
                Eat(),
                ParseSeparated(ParseGenericParameter, GreaterThanToken),
                Expect(GreaterThanToken)
            )
            : null;

    GreenNode ParseGenericParameter() =>
        GreenFactory.GenericParameter(
            ExpectName(),
            CurrentKind == ColonToken ? GreenFactory.GenericConstraint(Eat(), ParseSeparatedNamedTypes(PlusToken)) : null
        );

    GreenNode ParseParameterList() =>
        GreenFactory.ParameterList(
            Eat(),
            InBrackets(() => ParseSeparated(ParseParameter, CloseParenToken)),
            Expect(CloseParenToken)
        );

    GreenNode ParseParameter() =>
        GreenFactory.Parameter(
            ExpectName(),
            ParseTypeAnnotationIfAny(),
            CurrentKind == EqualsToken ? GreenFactory.EqualsValueClause(Eat(), ParseExpression()) : null
        );

    GreenNode? ParseTypeAnnotationIfAny() => CurrentKind == ColonToken ? GreenFactory.TypeAnnotation(Eat(), ParseType()) : null;

    // ------------------------------------------------------------------------------------------- types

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
            GreenNode? size = CurrentKind switch
            {
                IntLiteralToken => GreenFactory.LiteralType(Eat()),
                IdentifierToken => GreenFactory.NamedType(ParsePath(), null),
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
            case IdentifierToken:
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
                    CurrentKind == ArrowToken ? GreenFactory.ReturnClause(Eat(), ParseType()) : null
                );
            default:
                Report(
                    "expected-type",
                    CurrentSpan,
                    $"Expected a type, found {Describe(Current)}: `int`, `text`, `Product`, `int[]`, `text?`..."
                );
                return GreenFactory.NamedType(GreenFactory.Path(GreenFactory.List(Missing(IdentifierToken))), null);
        }
    }

    GreenNode ParseTypeArgument() => CurrentKind == IntLiteralToken ? GreenFactory.LiteralType(Eat()) : ParseType();

    // ------------------------------------------------------------------------------------------- statements

    GreenNode ParseBlock()
    {
        var (newLine, indent, statements, dedent) = ParseIndented(ParseStatement);
        return GreenFactory.Block(newLine, indent, statements, dedent);
    }

    GreenNode ParseStatement()
    {
        switch (CurrentKind)
        {
            case DefKeyword:
                return ParseDef(Eat(), equalsReported: false);
            // Rust, C# and JavaScript habits: `let x = 1`, `let mut x = 1`, `var x = 1`.
            case IdentifierToken when Current.Text is "let" or "var" && Peek(1) is IdentifierToken or MutKeyword:
            {
                var mutable = Peek(1) == MutKeyword;
                Report(
                    "use-def",
                    CurrentSpan,
                    $"Race gives a value to a name with `def`: write `def {(mutable ? "mut " : "")}"
                        + $"{TokenAt(index + (mutable ? 2 : 1)).Text} as ...`."
                );
                Skip();
                return ParseDef(Missing(DefKeyword), equalsReported: true);
            }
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

    GreenNode ParseDef(GreenToken def, bool equalsReported)
    {
        var modifier = CurrentKind is MutKeyword or SharedKeyword or AtomicKeyword ? Eat() : null;
        var binding = ParseSinglePattern();
        var type = ParseTypeAnnotationIfAny();
        GreenToken asKeyword;
        if (CurrentKind == EqualsToken)
        {
            // A Python and JavaScript habit: `def total = 0`.
            if (!equalsReported)
                Report(
                    "def-with-equals",
                    CurrentSpan,
                    $"Race gives a value to a name with `as`, not `=`: write `def {Text(binding)} as ...`."
                );
            Skip();
            asKeyword = Missing(AsKeyword);
        }
        else
            asKeyword = Expect(AsKeyword);
        var (value, newLine) = ParseValue();
        return GreenFactory.DefStatement(def, modifier, binding, type, asKeyword, value, newLine);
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

    // ------------------------------------------------------------------------------------------- expressions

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
    bool AtLambda()
    {
        if (CurrentKind == IdentifierToken)
            return Peek(1) == FatArrowToken;
        if (CurrentKind != OpenParenToken)
            return false;
        var depth = 0;
        for (var i = index; i < tokens.Length; i++)
        {
            switch (tokens[i].Kind)
            {
                case OpenParenToken or OpenBracketToken or OpenBraceToken:
                    depth++;
                    break;
                case CloseParenToken or CloseBracketToken or CloseBraceToken when --depth == 0:
                    return i + 1 < tokens.Length && tokens[i + 1].Kind == FatArrowToken;
                case NewLineToken or EndOfFileToken:
                    return false;
            }
        }
        return false;
    }

    // ------------------------------------------------------------------------------------------- patterns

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

    // ------------------------------------------------------------------------------------------- lists and blocks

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

    // ------------------------------------------------------------------------------------------- tokens

    GreenToken Current => tokens[index];

    SyntaxKind CurrentKind => tokens[index].Kind;

    SyntaxKind Peek(int offset) => TokenAt(index + offset).Kind;

    GreenToken TokenAt(int i) => tokens[Math.Min(i, tokens.Length - 1)];

    // The end of the file is eaten once, by the compilation unit; until then the parser stays on it.
    GreenToken Eat()
    {
        var token = tokens[index];
        if (token.Kind != EndOfFileToken)
            index++;
        if (skipped.Count == 0)
            return token;
        var carrier = new GreenToken(token.Kind, token.Text, [.. skipped, .. token.LeadingTrivia], token.TrailingTrivia);
        skipped.Clear();
        return carrier;
    }

    GreenToken? Accept(SyntaxKind kind) => CurrentKind == kind ? Eat() : null;

    GreenToken Expect(SyntaxKind kind) =>
        Expect(kind, "expected-token", $"Expected {Describe(kind)}, found {Describe(Current)}.");

    // A token the grammar requires here: when it is missing, it is created empty and reported where it belongs.
    GreenToken Expect(SyntaxKind kind, string code, string message)
    {
        if (CurrentKind == kind)
            return Eat();
        Report(code, new TextSpan(PreviousEnd(), 0), message);
        return Missing(kind);
    }

    // The rest of a line that cannot be read, already reported: skipped, up to and including its line break.
    GreenToken SkipRestOfLine()
    {
        while (CurrentKind is not (NewLineToken or EndOfFileToken))
            Skip();
        return Expect(NewLineToken);
    }

    // The indented block of a line that could not be read, if any: skipped too, since the error is on the line.
    void SkipBlock()
    {
        if (CurrentKind != IndentToken)
            return;
        var depth = 0;
        do
        {
            if (CurrentKind == IndentToken)
                depth++;
            else if (CurrentKind == DedentToken)
                depth--;
            Skip();
        } while (depth > 0 && CurrentKind != EndOfFileToken);
    }

    void SkipParenthesized()
    {
        var depth = 0;
        do
        {
            if (CurrentKind == OpenParenToken)
                depth++;
            else if (CurrentKind == CloseParenToken)
                depth--;
            Skip();
        } while (depth > 0 && CurrentKind is not (NewLineToken or EndOfFileToken));
    }

    // The current token and the next one touch, with no space between them.
    bool AtAdjacent() => Current.TrailingTrivia.IsEmpty && TokenAt(index + 1).LeadingTrivia.IsEmpty;

    // `&&` or `||`: the symbol twice, touching.
    bool AtDoubled(SyntaxKind kind) => CurrentKind == kind && Peek(1) == kind && AtAdjacent();

    // The source of a node, to quote it in a message.
    static string Text(GreenElement element) => element.ToFullString().Trim();

    // A name. Words reserved for later phases are reported, then read as names.
    GreenToken ExpectName()
    {
        if (CurrentKind is not (AsyncKeyword or AwaitKeyword or PartialKeyword or SpawnKeyword or UnsafeKeyword))
            return Expect(IdentifierToken);
        Report(
            "reserved-word",
            CurrentSpan,
            $"`{Current.Text}` is reserved for a later version of Race and cannot be a name: choose another one."
        );
        var token = Eat();
        return new GreenToken(IdentifierToken, token.Text, token.LeadingTrivia, token.TrailingTrivia);
    }

    // A statement or a declaration ends with its line: what is left on it is reported once and skipped.
    GreenToken ExpectNewLine()
    {
        if (CurrentKind is not (NewLineToken or EndOfFileToken))
        {
            Report("unexpected-token", CurrentSpan, $"Unexpected {Describe(Current)}: the line should end here.");
            while (CurrentKind is not (NewLineToken or EndOfFileToken))
                Skip();
        }
        return Expect(NewLineToken);
    }

    // `>` directly followed by `kind`, with nothing between them: the parser joins them into `>>` or `>>=`.
    bool AtJoined(SyntaxKind kind) => CurrentKind == GreaterThanToken && Peek(1) == kind && AtAdjacent();

    GreenToken EatJoined(SyntaxKind kind)
    {
        var first = Eat();
        var second = Eat();
        return new GreenToken(kind, first.Text + second.Text, first.LeadingTrivia, second.TrailingTrivia);
    }

    static GreenToken Missing(SyntaxKind kind) => new(kind, "", [], []);

    // Moves the current token into the trivia of the next token eaten, so that the tree keeps every character.
    void Skip()
    {
        var token = tokens[index];
        if (token.Kind == EndOfFileToken)
            return;
        skipped.AddRange(token.LeadingTrivia);
        if (token.Text.Length > 0)
            skipped.Add(new GreenTrivia(SkippedTokensTrivia, token.Text));
        skipped.AddRange(token.TrailingTrivia);
        index++;
    }

    // ------------------------------------------------------------------------------------------- diagnostics

    // A token without text, such as the end of a line, is shown where the text before it ends.
    TextSpan CurrentSpan => Current.Text.Length == 0 ? new TextSpan(PreviousEnd(), 0) : SpanOf(index);

    TextSpan SpanOf(int i)
    {
        var token = tokens[Math.Min(i, tokens.Length - 1)];
        return new TextSpan(starts[Math.Min(i, tokens.Length - 1)] + token.LeadingWidth, token.Text.Length);
    }

    // Where a missing token goes: right after the last token that has text.
    int PreviousEnd()
    {
        for (var i = index - 1; i >= 0; i--)
            if (tokens[i].Text.Length > 0)
                return SpanOf(i).End;
        return 0;
    }

    // One error per place: the first one explains the others.
    void Report(string code, TextSpan span, string message)
    {
        if (diagnostics is [.., var last] && last.Span.Start == span.Start)
            return;
        diagnostics.Add(new Diagnostic(code, message, span));
    }

    static string Describe(GreenToken token) =>
        token.Text.Length > 0 && token.Kind != StringStartToken ? $"`{token.Text}`" : Describe(token.Kind);

    static string Describe(SyntaxKind kind) =>
        kind switch
        {
            NewLineToken => "the end of the line",
            IndentToken => "an indented block",
            DedentToken => "the end of the block",
            EndOfFileToken => "the end of the file",
            IdentifierToken => "a name",
            StringStartToken => "text",
            StringEndToken => "the end of the text",
            IntLiteralToken or FloatLiteralToken => "a number",
            _ => $"`{SyntaxFacts.GetText(kind)}`",
        };
}
