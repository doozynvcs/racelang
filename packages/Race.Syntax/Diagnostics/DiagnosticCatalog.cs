using System.Collections.Immutable;
using static Race.Syntax.DiagnosticSeverity;

namespace Race.Syntax;

/// <summary>
/// The catalog of diagnostics (decision 0042): every diagnostic Race reports, those that later phases will report, and
/// those it no longer reports, each under a stable <c>RACECCSSEEE</c> code. It is the one source of the codes: the
/// compiler and the command line report these entries, <c>race explain</c> shows them, and a test writes
/// <c>docs/diagnostics.md</c> from them.
/// </summary>
/// <remarks>
/// <c>00</c> is never a category or a subcategory, and <c>000</c> never an element. A code is never renumbered nor
/// given to another diagnostic: an entry that Race stops reporting stays, <see cref="DiagnosticStatus.Removed"/>.
/// </remarks>
public static class DiagnosticCatalog
{
    /// <summary>The categories, in order; a category without entries reserves its number for a later phase.</summary>
    public static ImmutableArray<DiagnosticCategory> Categories { get; } =
    [
        new("01", "P1", ["0101", "0102"]),
        new("02", "P4", []),
        new("03", "P1", ["0301"]),
        new("04", "P1", ["0401", "0402", "0403", "0404"]),
        new("05", "P1", ["0501", "0502"]),
        new("06", "P1", ["0601", "0602", "0603", "0604", "0605"]),
        new("07", "P2", ["0701", "0702", "0703", "0704"]),
        new("08", "P1", []),
        new("09", "P2", []),
        new("10", "P2", []),
        new("11", "P2", []),
        new("12", "P2", ["1201"]),
        new("13", "P2", []),
        new("14", "P2", []),
        new("15", "P3", []),
        new("16", "P3", []),
        new("17", "P3", []),
        new("18", "P5", []),
        new("19", "P8", []),
        new("20", "later", []),
        new("21", "later", []),
        new("22", "P5", []),
        new("23", "P4", []),
        new("24", "P3", []),
        new("25", "P1", []),
        new("99", "P1", ["9901"]),
    ];

    // 01 The command line ---------------------------------------------------------------------------------- 0101

    /// <summary><c>RACE0101001</c> <c>unknown-command</c></summary>
    public static DiagnosticDescriptor UnknownCommand { get; } =
        Reported("RACE0101001", "unknown-command", "race build", "race fmt");

    /// <summary><c>RACE0101002</c> <c>unknown-option</c></summary>
    public static DiagnosticDescriptor UnknownOption { get; } =
        Reported("RACE0101002", "unknown-option", "race fmt --fix", "race fmt --check");

    /// <summary><c>RACE0101003</c> <c>unknown-language</c></summary>
    public static DiagnosticDescriptor UnknownLanguage { get; } =
        Reported("RACE0101003", "unknown-language", "race --lang de --help", "race --lang fr --help");

    /// <summary><c>RACE0101004</c> <c>invalid-command-line</c>: an error of System.CommandLine itself.</summary>
    public static DiagnosticDescriptor InvalidCommandLine { get; } =
        Reported("RACE0101004", "invalid-command-line", "race --lang", "race --lang fr --help");

    /// <summary><c>RACE0101005</c> <c>unknown-diagnostic</c></summary>
    public static DiagnosticDescriptor UnknownDiagnostic { get; } =
        Reported("RACE0101005", "unknown-diagnostic", "race explain RACE0000000", "race explain RACE0605001");

    // ------------------------------------------------------------------------------------------------------- 0102

    /// <summary><c>RACE0102001</c> <c>no-such-path</c></summary>
    public static DiagnosticDescriptor NoSuchPath { get; } =
        Reported("RACE0102001", "no-such-path", "race fmt srcs", "race fmt src");

    /// <summary><c>RACE0102002</c> <c>not-race-file</c></summary>
    public static DiagnosticDescriptor NotRaceFile { get; } =
        Reported("RACE0102002", "not-race-file", "race fmt notes.txt", "race fmt main.race");

    // 03 Files --------------------------------------------------------------------------------------------- 0301

    /// <summary><c>RACE0301001</c> <c>file-access</c></summary>
    public static DiagnosticDescriptor FileAccess { get; } = Reported("RACE0301001", "file-access");

    /// <summary><c>RACE0301002</c> <c>file-not-utf8</c></summary>
    public static DiagnosticDescriptor FileNotUtf8 { get; } = Reported("RACE0301002", "file-not-utf8");

    // 04 Lexical structure: names -------------------------------------------------------------------------- 0401

    /// <summary><c>RACE0401001</c> <c>non-ascii-name</c></summary>
    public static DiagnosticDescriptor NonAsciiName { get; } =
        Reported("RACE0401001", "non-ascii-name", "café is 1", "cafe is 1");

    // Numbers ---------------------------------------------------------------------------------------------- 0402

    /// <summary><c>RACE0402001</c> <c>invalid-number</c></summary>
    public static DiagnosticDescriptor InvalidNumber { get; } =
        Reported("RACE0402001", "invalid-number", "limit is 1__000", "limit is 1_000");

    /// <summary><c>RACE0402002</c> <c>float-without-fraction</c></summary>
    public static DiagnosticDescriptor FloatWithoutFraction { get; } =
        Reported("RACE0402002", "float-without-fraction", "rate is 1.", "rate is 1.0");

    /// <summary><c>RACE0402003</c> <c>number-suffix</c></summary>
    public static DiagnosticDescriptor NumberSuffix { get; } =
        Reported("RACE0402003", "number-suffix", "size is 10u8", "size is u8(10)");

    // Characters and text ---------------------------------------------------------------------------------- 0403

    /// <summary><c>RACE0403001</c> <c>unterminated-char</c></summary>
    public static DiagnosticDescriptor UnterminatedChar { get; } =
        Reported("RACE0403001", "unterminated-char", "letter is 'a", "letter is 'a'");

    /// <summary><c>RACE0403002</c> <c>invalid-char</c></summary>
    public static DiagnosticDescriptor InvalidChar { get; } =
        Reported("RACE0403002", "invalid-char", "word is 'ab'", "word is \"ab\"");

    /// <summary><c>RACE0403003</c> <c>invalid-escape</c></summary>
    public static DiagnosticDescriptor InvalidEscape { get; } =
        Reported("RACE0403003", "invalid-escape", "path is \"\\q\"", "path is \"\\\\q\"");

    /// <summary><c>RACE0403004</c> <c>unterminated-text</c></summary>
    public static DiagnosticDescriptor UnterminatedText { get; } =
        Reported("RACE0403004", "unterminated-text", "print(\"Hello)", "print(\"Hello\")");

    /// <summary><c>RACE0403005</c> <c>multiline-text-opening</c></summary>
    public static DiagnosticDescriptor MultilineTextOpening { get; } =
        Reported(
            "RACE0403005",
            "multiline-text-opening",
            "report is \"\"\"Total\n    \"\"\"",
            "report is \"\"\"\n    Total\n    \"\"\""
        );

    /// <summary><c>RACE0403006</c> <c>multiline-text-closing</c></summary>
    public static DiagnosticDescriptor MultilineTextClosing { get; } =
        Reported(
            "RACE0403006",
            "multiline-text-closing",
            "report is \"\"\"\n    Total\"\"\"",
            "report is \"\"\"\n    Total\n    \"\"\""
        );

    /// <summary><c>RACE0403007</c> <c>multiline-text-indentation</c></summary>
    public static DiagnosticDescriptor MultilineTextIndentation { get; } =
        Reported(
            "RACE0403007",
            "multiline-text-indentation",
            "report is \"\"\"\n  Total\n    \"\"\"",
            "report is \"\"\"\n    Total\n    \"\"\""
        );

    /// <summary><c>RACE0403008</c> <c>lone-brace</c></summary>
    public static DiagnosticDescriptor LoneBrace { get; } =
        Reported("RACE0403008", "lone-brace", "print(\"a } b\")", "print(\"a }} b\")");

    /// <summary><c>RACE0403009</c> <c>unclosed-hole</c></summary>
    public static DiagnosticDescriptor UnclosedHole { get; } =
        Reported("RACE0403009", "unclosed-hole", "print(\"Total: {total\")", "print(\"Total: {total}\")");

    /// <summary><c>RACE0403010</c> <c>invalid-format-spec</c></summary>
    public static DiagnosticDescriptor InvalidFormatSpec { get; } =
        Reported("RACE0403010", "invalid-format-spec", "print(\"{price:.2f}\")", "print(\"{price:.2}\")");

    // Characters that start nothing ------------------------------------------------------------------------ 0404

    /// <summary><c>RACE0404001</c> <c>unexpected-character</c></summary>
    public static DiagnosticDescriptor UnexpectedCharacter { get; } =
        Reported("RACE0404001", "unexpected-character", "total is 1;", "total is 1");

    /// <summary><c>RACE0404002</c> <c>text-direction</c> (decision 0041). Its wrong example would hide itself.</summary>
    public static DiagnosticDescriptor TextDirection { get; } =
        Reported("RACE0404002", "text-direction", right: "mark is \"\\u{202E}\"");

    // 05 Indentation and line joining: indentation --------------------------------------------------------- 0501

    /// <summary><c>RACE0501001</c> <c>tab-indentation</c>. A tab in its example would be invisible.</summary>
    public static DiagnosticDescriptor TabIndentation { get; } = Reported("RACE0501001", "tab-indentation");

    /// <summary><c>RACE0501002</c> <c>misaligned-dedent</c></summary>
    public static DiagnosticDescriptor MisalignedDedent { get; } =
        Reported("RACE0501002", "misaligned-dedent", "if ready\n    go()\n  stop()", "if ready\n    go()\nstop()");

    /// <summary><c>RACE0501003</c> <c>unexpected-indentation</c></summary>
    public static DiagnosticDescriptor UnexpectedIndentation { get; } =
        Reported("RACE0501003", "unexpected-indentation", "total is 1\n    print(total)", "total is 1\nprint(total)");

    /// <summary><c>RACE0501004</c> <c>expected-block</c></summary>
    public static DiagnosticDescriptor ExpectedBlock { get; } =
        Reported("RACE0501004", "expected-block", "if ready\ngo()", "if ready\n    go()");

    // Line joining ----------------------------------------------------------------------------------------- 0502

    /// <summary><c>RACE0502001</c> <c>continuation-indentation</c></summary>
    public static DiagnosticDescriptor ContinuationIndentation { get; } =
        Reported(
            "RACE0502001",
            "continuation-indentation",
            "names is people\n|> map(p => p.name)",
            "names is people\n    |> map(p => p.name)"
        );

    /// <summary><c>RACE0502002</c> <c>unclosed-bracket</c></summary>
    public static DiagnosticDescriptor UnclosedBracket { get; } =
        Reported("RACE0502002", "unclosed-bracket", "print(max(1, 2)", "print(max(1, 2))");

    // 06 Syntax: tokens and separators --------------------------------------------------------------------- 0601

    /// <summary><c>RACE0601001</c> <c>expected-token</c></summary>
    public static DiagnosticDescriptor ExpectedToken { get; } =
        Reported("RACE0601001", "expected-token", "for x\n    pass", "for x in xs\n    pass");

    /// <summary><c>RACE0601002</c> <c>unexpected-token</c></summary>
    public static DiagnosticDescriptor UnexpectedToken { get; } =
        Reported("RACE0601002", "unexpected-token", "total is 1 2", "total is 1 + 2");

    /// <summary><c>RACE0601003</c> <c>missing-comma</c></summary>
    public static DiagnosticDescriptor MissingComma { get; } =
        Reported("RACE0601003", "missing-comma", "print(a b)", "print(a, b)");

    // Expressions ------------------------------------------------------------------------------------------ 0602

    /// <summary><c>RACE0602001</c> <c>expected-expression</c></summary>
    public static DiagnosticDescriptor ExpectedExpression { get; } =
        Reported("RACE0602001", "expected-expression", "total is 1 +", "total is 1 + 2");

    /// <summary><c>RACE0602002</c> <c>conditional-without-then</c></summary>
    public static DiagnosticDescriptor ConditionalWithoutThen { get; } =
        Reported("RACE0602002", "conditional-without-then", "size is if big 2 else 1", "size is if big then 2 else 1");

    /// <summary><c>RACE0602003</c> <c>conditional-without-else</c></summary>
    public static DiagnosticDescriptor ConditionalWithoutElse { get; } =
        Reported("RACE0602003", "conditional-without-else", "size is if big then 2", "size is if big then 2 else 1");

    /// <summary><c>RACE0602004</c> <c>chained-comparison</c></summary>
    public static DiagnosticDescriptor ChainedComparison { get; } =
        Reported("RACE0602004", "chained-comparison", "if 0 <= x < 10\n    pass", "if 0 <= x and x < 10\n    pass");

    // Declarations and types ------------------------------------------------------------------------------- 0603

    /// <summary><c>RACE0603001</c> <c>expected-declaration</c></summary>
    public static DiagnosticDescriptor ExpectedDeclaration { get; } =
        Reported("RACE0603001", "expected-declaration", "1 + 2", "private const THREE = 1 + 2");

    /// <summary><c>RACE0603002</c> <c>missing-visibility</c></summary>
    public static DiagnosticDescriptor MissingVisibility { get; } =
        Reported("RACE0603002", "missing-visibility", "fn main\n    pass", "private fn main\n    pass");

    /// <summary><c>RACE0603003</c> <c>code-outside-function</c></summary>
    public static DiagnosticDescriptor CodeOutsideFunction { get; } =
        Reported("RACE0603003", "code-outside-function", "print(1)", "private fn main\n    print(1)");

    /// <summary><c>RACE0603004</c> <c>expected-type</c></summary>
    public static DiagnosticDescriptor ExpectedType { get; } =
        Reported(
            "RACE0603004",
            "expected-type",
            "private fn square(x: ) -> int\n    return x * x",
            "private fn square(x: int) -> int\n    return x * x"
        );

    /// <summary><c>RACE0603005</c> <c>reserved-word</c></summary>
    public static DiagnosticDescriptor ReservedWord { get; } =
        Reported("RACE0603005", "reserved-word", "spawn is 1", "spawned is 1");

    // Statements and patterns ------------------------------------------------------------------------------ 0604

    /// <summary><c>RACE0604001</c> <c>expected-pattern</c></summary>
    public static DiagnosticDescriptor ExpectedPattern { get; } =
        Reported("RACE0604001", "expected-pattern", "match code\n    => print(code)", "match code\n    _ => print(code)");

    /// <summary><c>RACE0604002</c> <c>expected-arrow</c></summary>
    public static DiagnosticDescriptor ExpectedArrow { get; } =
        Reported(
            "RACE0604002",
            "expected-arrow",
            "match code\n    404 print(\"lost\")",
            "match code\n    404 => print(\"lost\")"
        );

    /// <summary><c>RACE0604003</c> <c>else-without-if</c></summary>
    public static DiagnosticDescriptor ElseWithoutIf { get; } =
        Reported(
            "RACE0604003",
            "else-without-if",
            "print(0)\nelse\n    print(1)",
            "if ready\n    print(0)\nelse\n    print(1)"
        );

    // Habits of other languages ---------------------------------------------------------------------------- 0605

    /// <summary><c>RACE0605001</c> <c>declare-with-is</c></summary>
    public static DiagnosticDescriptor DeclareWithIs { get; } =
        Reported("RACE0605001", "declare-with-is", "total: float = 0.0", "total: float is 0.0");

    /// <summary><c>RACE0605002</c> <c>let-and-var</c></summary>
    public static DiagnosticDescriptor LetAndVar { get; } =
        Reported("RACE0605002", "let-and-var", "let total = 0", "total is 0");

    /// <summary><c>RACE0605003</c> <c>no-def</c></summary>
    public static DiagnosticDescriptor NoDef { get; } = Reported("RACE0605003", "no-def", "def total as 0", "total is 0");

    /// <summary><c>RACE0605004</c> <c>python-def</c></summary>
    public static DiagnosticDescriptor PythonDef { get; } =
        Reported("RACE0605004", "python-def", "def greet(name):\n    pass", "private fn greet(name: text)\n    pass");

    /// <summary><c>RACE0605005</c> <c>python-import</c></summary>
    public static DiagnosticDescriptor PythonImport { get; } =
        Reported("RACE0605005", "python-import", "import pandas as pd", "use python pandas as pd");

    /// <summary><c>RACE0605006</c> <c>python-lambda</c></summary>
    public static DiagnosticDescriptor PythonLambda { get; } =
        Reported("RACE0605006", "python-lambda", "xs |> map(lambda x: x * 2)", "xs |> map(x => x * 2)");

    /// <summary><c>RACE0605007</c> <c>f-string</c></summary>
    public static DiagnosticDescriptor FString { get; } =
        Reported("RACE0605007", "f-string", "print(f\"Total: {total}\")", "print(\"Total: {total}\")");

    /// <summary><c>RACE0605008</c> <c>elif</c></summary>
    public static DiagnosticDescriptor Elif { get; } =
        Reported(
            "RACE0605008",
            "elif",
            "if x < 0\n    print(1)\nelif x > 0\n    print(2)",
            "if x < 0\n    print(1)\nelse if x > 0\n    print(2)"
        );

    /// <summary><c>RACE0605009</c> <c>use-and</c></summary>
    public static DiagnosticDescriptor UseAnd { get; } =
        Reported("RACE0605009", "use-and", "if a && b\n    pass", "if a and b\n    pass");

    /// <summary><c>RACE0605010</c> <c>use-or</c></summary>
    public static DiagnosticDescriptor UseOr { get; } =
        Reported("RACE0605010", "use-or", "if a || b\n    pass", "if a or b\n    pass");

    /// <summary><c>RACE0605011</c> <c>use-not</c></summary>
    public static DiagnosticDescriptor UseNot { get; } =
        Reported("RACE0605011", "use-not", "if !done\n    pass", "if not done\n    pass");

    /// <summary><c>RACE0605012</c> <c>named-argument-equals</c></summary>
    public static DiagnosticDescriptor NamedArgumentEquals { get; } =
        Reported("RACE0605012", "named-argument-equals", "connect(port=9000)", "connect(port: 9000)");

    /// <summary><c>RACE0605013</c> <c>header-colon</c></summary>
    public static DiagnosticDescriptor HeaderColon { get; } =
        Reported("RACE0605013", "header-colon", "for n in range(3):\n    print(n)", "for n in range(3)\n    print(n)");

    /// <summary><c>RACE0605014</c> <c>braces-block</c></summary>
    public static DiagnosticDescriptor BracesBlock { get; } =
        Reported("RACE0605014", "braces-block", "if ready {\n    go()\n}", "if ready\n    go()");

    /// <summary><c>RACE0605015</c> <c>equals-in-condition</c></summary>
    public static DiagnosticDescriptor EqualsInCondition { get; } =
        Reported("RACE0605015", "equals-in-condition", "if x = 1\n    pass", "if x == 1\n    pass");

    /// <summary><c>RACE0605016</c> <c>inheritance</c></summary>
    public static DiagnosticDescriptor Inheritance { get; } =
        Reported(
            "RACE0605016",
            "inheritance",
            "private class Circle(Shape)\n    pass",
            "private class Circle implements Shape\n    pass"
        );

    // 07 RaceDoc (racedoc.md, section 6): presence --------------------------------------------------------- 0701

    /// <summary><c>RACE0701001</c> <c>missing-doc</c></summary>
    public static DiagnosticDescriptor MissingDoc { get; } = Planned("RACE0701001", "missing-doc", Warning);

    /// <summary><c>RACE0701002</c> <c>misplaced-doc</c></summary>
    public static DiagnosticDescriptor MisplacedDoc { get; } = Planned("RACE0701002", "misplaced-doc", Error);

    /// <summary><c>RACE0701003</c> <c>empty-summary</c></summary>
    public static DiagnosticDescriptor EmptySummary { get; } = Planned("RACE0701003", "empty-summary", Warning);

    // Tags ------------------------------------------------------------------------------------------------- 0702

    /// <summary><c>RACE0702001</c> <c>missing-param-doc</c></summary>
    public static DiagnosticDescriptor MissingParamDoc { get; } = Planned("RACE0702001", "missing-param-doc", Error);

    /// <summary><c>RACE0702002</c> <c>unknown-param</c></summary>
    public static DiagnosticDescriptor UnknownParam { get; } = Planned("RACE0702002", "unknown-param", Error);

    /// <summary><c>RACE0702003</c> <c>duplicate-tag</c></summary>
    public static DiagnosticDescriptor DuplicateTag { get; } = Planned("RACE0702003", "duplicate-tag", Error);

    /// <summary><c>RACE0702004</c> <c>tag-order</c></summary>
    public static DiagnosticDescriptor TagOrder { get; } = Planned("RACE0702004", "tag-order", Warning);

    /// <summary><c>RACE0702005</c> <c>returns-without-result</c></summary>
    public static DiagnosticDescriptor ReturnsWithoutResult { get; } = Planned("RACE0702005", "returns-without-result", Error);

    /// <summary><c>RACE0702006</c> <c>unknown-fails</c></summary>
    public static DiagnosticDescriptor UnknownFails { get; } = Planned("RACE0702006", "unknown-fails", Error);

    /// <summary><c>RACE0702007</c> <c>missing-fails-doc</c></summary>
    public static DiagnosticDescriptor MissingFailsDoc { get; } = Planned("RACE0702007", "missing-fails-doc", Warning);

    /// <summary><c>RACE0702008</c> <c>deprecated-use</c></summary>
    public static DiagnosticDescriptor DeprecatedUse { get; } = Planned("RACE0702008", "deprecated-use", Warning);

    // Links ------------------------------------------------------------------------------------------------ 0703

    /// <summary><c>RACE0703001</c> <c>broken-doc-link</c></summary>
    public static DiagnosticDescriptor BrokenDocLink { get; } = Planned("RACE0703001", "broken-doc-link", Error);

    // Examples --------------------------------------------------------------------------------------------- 0704

    /// <summary><c>RACE0704001</c> <c>example-without-code</c></summary>
    public static DiagnosticDescriptor ExampleWithoutCode { get; } = Planned("RACE0704001", "example-without-code", Error);

    /// <summary><c>RACE0704002</c> <c>example-uses-non-public</c></summary>
    public static DiagnosticDescriptor ExampleUsesNonPublic { get; } = Planned("RACE0704002", "example-uses-non-public", Error);

    /// <summary><c>RACE0704003</c> <c>example-without-library</c></summary>
    public static DiagnosticDescriptor ExampleWithoutLibrary { get; } =
        Planned("RACE0704003", "example-without-library", Error);

    /// <summary><c>RACE0704004</c> <c>unknown-example-option</c></summary>
    public static DiagnosticDescriptor UnknownExampleOption { get; } = Planned("RACE0704004", "unknown-example-option", Error);

    /// <summary><c>RACE0704005</c> <c>bad-without-good</c></summary>
    public static DiagnosticDescriptor BadWithoutGood { get; } = Planned("RACE0704005", "bad-without-good", Warning);

    // 12 Ownership (spec 12.2): moves ---------------------------------------------------------------------- 1201

    /// <summary><c>RACE1201001</c> <c>use-after-move</c></summary>
    public static DiagnosticDescriptor UseAfterMove { get; } = Planned("RACE1201001", "use-after-move", Error);

    // 99 Bugs in race -------------------------------------------------------------------------------------- 9901

    /// <summary><c>RACE9901001</c> <c>internal-error</c></summary>
    public static DiagnosticDescriptor InternalError { get; } = Reported("RACE9901001", "internal-error");

    /// <summary>Every entry, in the order of their codes.</summary>
    public static ImmutableArray<DiagnosticDescriptor> All { get; } =
    [
        UnknownCommand,
        UnknownOption,
        UnknownLanguage,
        InvalidCommandLine,
        UnknownDiagnostic,
        NoSuchPath,
        NotRaceFile,
        FileAccess,
        FileNotUtf8,
        NonAsciiName,
        InvalidNumber,
        FloatWithoutFraction,
        NumberSuffix,
        UnterminatedChar,
        InvalidChar,
        InvalidEscape,
        UnterminatedText,
        MultilineTextOpening,
        MultilineTextClosing,
        MultilineTextIndentation,
        LoneBrace,
        UnclosedHole,
        InvalidFormatSpec,
        UnexpectedCharacter,
        TextDirection,
        TabIndentation,
        MisalignedDedent,
        UnexpectedIndentation,
        ExpectedBlock,
        ContinuationIndentation,
        UnclosedBracket,
        ExpectedToken,
        UnexpectedToken,
        MissingComma,
        ExpectedExpression,
        ConditionalWithoutThen,
        ConditionalWithoutElse,
        ChainedComparison,
        ExpectedDeclaration,
        MissingVisibility,
        CodeOutsideFunction,
        ExpectedType,
        ReservedWord,
        ExpectedPattern,
        ExpectedArrow,
        ElseWithoutIf,
        DeclareWithIs,
        LetAndVar,
        NoDef,
        PythonDef,
        PythonImport,
        PythonLambda,
        FString,
        Elif,
        UseAnd,
        UseOr,
        UseNot,
        NamedArgumentEquals,
        HeaderColon,
        BracesBlock,
        EqualsInCondition,
        Inheritance,
        MissingDoc,
        MisplacedDoc,
        EmptySummary,
        MissingParamDoc,
        UnknownParam,
        DuplicateTag,
        TagOrder,
        ReturnsWithoutResult,
        UnknownFails,
        MissingFailsDoc,
        DeprecatedUse,
        BrokenDocLink,
        ExampleWithoutCode,
        ExampleUsesNonPublic,
        ExampleWithoutLibrary,
        UnknownExampleOption,
        BadWithoutGood,
        UseAfterMove,
        InternalError,
    ];

    /// <summary>The entry of a code or a slug, in any case: <c>RACE0605001</c>, <c>race0605001</c>, <c>declare-with-is</c>.</summary>
    /// <param name="codeOrSlug">What the user typed.</param>
    /// <returns>The entry, or null when no entry has that code or slug.</returns>
    public static DiagnosticDescriptor? Find(string codeOrSlug) =>
        All.FirstOrDefault(entry =>
            string.Equals(entry.Code, codeOrSlug, StringComparison.OrdinalIgnoreCase)
            || string.Equals(entry.Slug, codeOrSlug, StringComparison.OrdinalIgnoreCase)
        );

    static DiagnosticDescriptor Reported(string code, string slug, string? wrong = null, string? right = null) =>
        new(code, slug, DiagnosticSeverity.Error, "P1", DiagnosticStatus.Implemented, wrong, right);

    static DiagnosticDescriptor Planned(string code, string slug, DiagnosticSeverity severity) =>
        new(code, slug, severity, "P2", DiagnosticStatus.Planned);
}
