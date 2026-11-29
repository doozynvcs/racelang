using Race.Syntax.Green;
using static Race.Syntax.SyntaxKind;

namespace Race.Syntax;

// The file, `module` and `use` lines, and members: grammar.ebnf, "file and items" and "types you define".
internal sealed partial class Parser
{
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
        else if (Current is { Kind: IdentifierToken, Text: "def" } && Peek(1) == IdentifierToken && Peek(2) == OpenParenToken)
            ReportPythonDef();
        else if (
            CurrentKind
                is MutKeyword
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

    // A Python habit: `def greet(name):`, at the top of a file or inside a function.
    void ReportPythonDef() =>
        Report(
            "python-def",
            CurrentSpan,
            $"Functions are declared with `fn` and their visibility: write `private fn {TokenAt(index + 1).Text}`."
        );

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
}
