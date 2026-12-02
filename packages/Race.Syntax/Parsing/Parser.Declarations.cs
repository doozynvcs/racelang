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

    // `.` is the only separator (decision 0056); the last segment of the path is what is imported. A `:` of earlier
    // Race is reported once, then read as the `.`, so that the line still gives a whole tree.
    GreenNode ParseUse()
    {
        var use = Eat();
        var python = Current is { Kind: IdentifierToken, Text: "python" } && AtName(1) ? Eat() : null;
        var reported = false;
        var parts = new List<GreenElement> { ExpectName() };
        while (CurrentKind is DotToken or ColonToken && AtName(1))
        {
            parts.Add(ReadUseSeparator(ref reported));
            parts.Add(ExpectName());
        }
        var path = GreenFactory.Path(List(parts));
        var alias = CurrentKind == AsKeyword ? ParseAlias() : null;
        var selection =
            alias is null && CurrentKind is DotToken or ColonToken && Peek(1) == OpenBraceToken
                ? ParseUseSelection(ref reported)
                : null;
        return GreenFactory.UseDeclaration(use, python, path, alias, selection, ExpectNewLine());
    }

    GreenNode ParseAlias() => GreenFactory.Alias(Eat(), ExpectName());

    GreenNode ParseUseSelection(ref bool reported) =>
        GreenFactory.UseSelection(
            ReadUseSeparator(ref reported),
            Eat(),
            ParseSeparated(ParseUseName, CloseBraceToken),
            Expect(CloseBraceToken)
        );

    GreenToken ReadUseSeparator(ref bool reported)
    {
        if (CurrentKind == DotToken)
            return Eat();
        if (!reported)
            Report(DiagnosticCatalog.ImportColon, CurrentSpan, MessageId.ImportColon);
        reported = true;
        Skip();
        return Missing(DotToken);
    }

    GreenNode ParseUseName() => GreenFactory.UseName(ExpectName(), CurrentKind == AsKeyword ? ParseAlias() : null);

    GreenNode ParsePath()
    {
        var parts = new List<GreenElement> { ExpectName() };
        while (CurrentKind == DotToken && AtName(1))
        {
            parts.Add(Eat());
            parts.Add(ExpectName());
        }
        return GreenFactory.Path(List(parts));
    }

    // A name, or a keyword in its place, which ExpectName reports; `as` is the one that follows a path.
    bool AtName(int offset) =>
        Peek(offset) == IdentifierToken || SyntaxFacts.IsKeyword(Peek(offset)) && Peek(offset) != AsKeyword;

    // What a declaration may start with (decision 0063): P2 checks which modifiers go together, and where.
    static bool IsModifier(SyntaxKind kind) =>
        IsVisibility(kind)
        || kind
            is StaticKeyword
                or AbstractKeyword
                or SealedKeyword
                or VirtualKeyword
                or OverrideKeyword
                or PartialKeyword
                or ReadonlyKeyword
                or LazyKeyword
                or SharedKeyword
                or AtomicKeyword;

    static bool IsVisibility(SyntaxKind kind) => kind is PublicKeyword or InternalKeyword or ProtectedKeyword or PrivateKeyword;

    static bool StartsDeclaration(SyntaxKind kind) =>
        kind
            is ConstKeyword
                or TypeKeyword
                or FnKeyword
                or StructKeyword
                or RecordKeyword
                or ClassKeyword
                or EnumKeyword
                or InterfaceKeyword;

    // `name: Type`; a keyword in the place of the name is reported by ParseField.
    bool AtField() => Peek(1) == ColonToken && (CurrentKind == IdentifierToken || AtKeywordName() && StartsType(Peek(2)));

    // Items and members share one rule: P2 checks which declarations are valid where. A local declaration (`const`
    // in a function) has no visibility.
    GreenNode ParseMember(bool local = false)
    {
        var declarationStart = CurrentSpan;
        var modifiers = new List<GreenElement>();
        while (IsModifier(CurrentKind) && !AtField())
            modifiers.Add(Eat());
        var list = List(modifiers);

        var field = AtField();
        // `extend` is a name elsewhere. Without a modifier, `extend (` is a call that strayed out of a function, and
        // `extend fn` starts a type only as `extend fn(`.
        var extend =
            Current is { Kind: IdentifierToken, Text: "extend" }
            && StartsType(Peek(1))
            && (list is not null || Peek(1) != OpenParenToken)
            && (Peek(1) != FnKeyword || Peek(2) == OpenParenToken);
        var declaration = field || extend || StartsDeclaration(CurrentKind);
        if (declaration)
            strayCodeReported = false;
        // Spec 4.2: every item and member states its visibility, except interface members and enum variants.
        if (declaration && !local && !inInterface && !modifiers.Any(modifier => IsVisibility(modifier.Kind)))
            Report(
                DiagnosticCatalog.MissingVisibility,
                declarationStart,
                MessageId.MissingVisibility,
                ("head", Head(modifiers))
            );

        if (field)
            return ParseField(list);
        if (extend)
            return GreenFactory.ExtendDeclaration(
                list,
                Eat(),
                ParseValueType(),
                ParseImplementsIfAny(),
                ParseTypeBody(isInterface: false)
            );
        switch (CurrentKind)
        {
            case ConstKeyword:
                return GreenFactory.ConstDeclaration(
                    list,
                    Eat(),
                    ExpectName(),
                    ParseTypeAnnotationIfAny(),
                    ExpectIs(),
                    ParseExpression(),
                    ExpectNewLine()
                );
            case TypeKeyword:
                return GreenFactory.TypeAliasDeclaration(
                    list,
                    Eat(),
                    ExpectName(),
                    ParseGenericParameters(),
                    ExpectIs(),
                    ParseType(),
                    ExpectNewLine()
                );
            case FnKeyword:
                return ParseFunction(list, modifiers.Any(modifier => modifier.Kind == AbstractKeyword));
            case StructKeyword or RecordKeyword or ClassKeyword or EnumKeyword or InterfaceKeyword:
            {
                var keyword = Eat();
                var name = ExpectName();
                var generics = ParseGenericParameters();
                SkipOtherInheritance(keyword, name);
                var extends =
                    CurrentKind == ExtendsKeyword
                        ? GreenFactory.ExtendsClause(Eat(), ParseSeparatedNamedTypes(CommaToken))
                        : null;
                var implements = ParseImplementsIfAny();
                // The parent comes first: after the interfaces, it is reported once and skipped.
                if (CurrentKind == ExtendsKeyword && extends is null)
                {
                    Report(DiagnosticCatalog.UnexpectedToken, CurrentSpan, MessageId.ExtendsFirst);
                    while (CurrentKind is not (NewLineToken or EndOfFileToken))
                        Skip();
                }
                var body = ParseTypeBody(isInterface: keyword.Kind == InterfaceKeyword);
                return GreenFactory.TypeDeclaration(list, keyword, name, generics, extends, implements, body);
            }
            case PassKeyword:
                return GreenFactory.PassMember(list, Eat(), ExpectNewLine());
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

    // `class Dog(Animal)` of Python and `class Dog : Animal` of C#: reported once, then skipped. A colon with nothing
    // after it is the Python habit of a block header.
    void SkipOtherInheritance(GreenToken keyword, GreenToken name)
    {
        var colon = CurrentKind == ColonToken && Peek(1) == IdentifierToken;
        if (!colon && CurrentKind != OpenParenToken)
            return;
        var last = index + 1;
        while (TokenAt(last + 1).Kind == DotToken && TokenAt(last + 2).Kind == IdentifierToken)
            last += 2;
        Report(
            DiagnosticCatalog.Inheritance,
            CurrentSpan,
            MessageId.Inheritance,
            MessageArgument.Key("keyword", keyword.Text),
            ("name", name.Text),
            (
                "parent",
                Peek(1) == IdentifierToken ? string.Concat(tokens[(index + 1)..(last + 1)].Select(t => t.Text)) : "Shape"
            )
        );
        if (!colon)
        {
            SkipParenthesized();
            return;
        }
        while (CurrentKind is not (ImplementsKeyword or OpenBraceToken or NewLineToken or EndOfFileToken))
            Skip();
    }

    GreenNode? ParseImplementsIfAny() =>
        CurrentKind == ImplementsKeyword ? GreenFactory.ImplementsClause(Eat(), ParseSeparatedNamedTypes(CommaToken)) : null;

    // The members of a type or an extension.
    GreenNode ParseTypeBody(bool isInterface)
    {
        var outer = inInterface;
        inInterface = isInterface;
        var body = ParseMemberBlock();
        inInterface = outer;
        return body;
    }

    // A line that is not a declaration, at the top of a file or in a type: explain the habit it most likely comes from.
    void ReportMisplacedLine()
    {
        if (Current is { Kind: IdentifierToken, Text: "import" or "from" })
        {
            var module = TokenAt(index + 1).Text;
            if (Current.Text == "from" && TokenAt(index + 3) is { Kind: IdentifierToken } name)
                Report(
                    DiagnosticCatalog.PythonImport,
                    CurrentSpan,
                    MessageId.PythonFromImport,
                    ("module", module),
                    ("name", name.Text)
                );
            else
                Report(DiagnosticCatalog.PythonImport, CurrentSpan, MessageId.PythonImport, ("module", module));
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
                    or BaseKeyword
            || CurrentKind == IdentifierToken && char.IsLower(Current.Text[0])
        )
        {
            if (!strayCodeReported)
                Report(DiagnosticCatalog.CodeOutsideFunction, CurrentSpan, MessageId.CodeOutsideFunction);
            strayCodeReported = true;
        }
        else
            Report(
                DiagnosticCatalog.ExpectedDeclaration,
                CurrentSpan,
                MessageId.ExpectedDeclaration,
                Describe("found", Current)
            );
    }

    // A Python habit: `def greet(name):`, at the top of a file or inside a function.
    void ReportPythonDef() =>
        Report(DiagnosticCatalog.PythonDef, CurrentSpan, MessageId.PythonDef, ("name", TokenAt(index + 1).Text));

    // The start of a declaration, to show it with its visibility: `fn main()`, `extend text`, `debug: ...`.
    string Head(List<GreenElement> modifiers)
    {
        var words = modifiers.Select(modifier => ((GreenToken)modifier).Text).Append(Current.Text);
        if (Peek(1) == IdentifierToken || SyntaxFacts.IsPredefinedType(Peek(1)))
            words = words.Append(TokenAt(index + 1).Text);
        return string.Join(" ", words)
            + (
                CurrentKind == FnKeyword ? "()"
                : Peek(1) == ColonToken ? ": ..."
                : ""
            );
    }

    GreenNode ParseFunction(GreenNode? modifiers, bool isAbstract)
    {
        var fn = Eat();
        var name = ExpectName();
        var generics = ParseGenericParameters();
        var parameters = ParseFunctionParameters();
        var returnType = ParseReturnClause(ParseValueType);
        var errorType = CurrentKind == BangToken ? GreenFactory.ErrorClause(Eat(), ParseValueType()) : null;
        // A body is an indented block; a required interface method and an `abstract` one end with their line. P2
        // reports an `abstract` method with a body.
        var body = !inInterface && !isAbstract || CurrentKind == NewLineToken && Peek(1) == IndentToken ? ParseBlock() : null;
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

    // Parentheses are always written (decision 0055): a missing list is reported, then read as an empty one.
    GreenNode ParseFunctionParameters()
    {
        if (CurrentKind == OpenParenToken)
            return ParseParameterList();
        Report(DiagnosticCatalog.FunctionParentheses, new TextSpan(PreviousEnd(), 0), MessageId.FunctionParentheses);
        return GreenFactory.ParameterList(Missing(OpenParenToken), List([]), Missing(CloseParenToken));
    }

    // `: Product`, the result of a function or of a function type. A Rust `->` is reported once, then read as the `:`.
    GreenNode? ParseReturnClause(Func<GreenNode> parseType)
    {
        // `fn main():` at the end of a line is the header colon of a block, not a result.
        if (CurrentKind == ColonToken && Peek(1) != NewLineToken)
            return GreenFactory.ReturnClause(Eat(), parseType());
        if (CurrentKind != ArrowToken)
            return null;
        Report(DiagnosticCatalog.ResultArrow, CurrentSpan, MessageId.ResultArrow);
        Skip();
        return GreenFactory.ReturnClause(Missing(ColonToken), parseType());
    }

    // A stored field and a computed property have one shape (decision 0058): P2 tells them apart by what the value
    // reads. A `match` value ends with its arms, so the line break is optional.
    GreenNode ParseField(GreenNode? modifiers)
    {
        var name = ExpectName();
        var type = GreenFactory.TypeAnnotation(Eat(), ParseType());
        if (CurrentKind == FatArrowToken)
        {
            // The old `total: int => e` is reported once, then read as `is`, so that the value is still read.
            Report(DiagnosticCatalog.PropertyArrow, CurrentSpan, MessageId.PropertyArrow);
            Skip();
            return ParseFieldValue(modifiers, name, type, Missing(IsKeyword));
        }
        if (CurrentKind is IsKeyword or EqualsToken)
            return ParseFieldValue(modifiers, name, type, ExpectIs());
        return GreenFactory.FieldDeclaration(modifiers, name, type, null, ExpectNewLine());
    }

    GreenNode ParseFieldValue(GreenNode? modifiers, GreenToken name, GreenNode type, GreenToken isKeyword)
    {
        var (value, newLine) = ParseValue();
        return GreenFactory.FieldDeclaration(modifiers, name, type, GreenFactory.DefaultValueClause(isKeyword, value), newLine);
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

    GreenNode ParseParameter() => GreenFactory.Parameter(ExpectName(), ParseTypeAnnotationIfAny(), ParseDefaultValue());

    // `is 1`, the default value of a parameter or a field, if any.
    GreenNode? ParseDefaultValue() =>
        CurrentKind is IsKeyword or EqualsToken ? GreenFactory.DefaultValueClause(ExpectIs(), ParseExpression()) : null;

    GreenNode? ParseTypeAnnotationIfAny() => CurrentKind == ColonToken ? GreenFactory.TypeAnnotation(Eat(), ParseType()) : null;
}
