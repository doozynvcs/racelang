namespace Race.Syntax;

/// <summary>The kind of a trivia, a token or a node.</summary>
public enum SyntaxKind : ushort
{
    /// <summary>No kind: the default value of the enum.</summary>
    None,

    // Trivia: the text between tokens, kept so that the tokens give back their source exactly (decision 0030).
    /// <summary>Spaces and tabs between tokens.</summary>
    WhitespaceTrivia,

    /// <summary>A line break: <c>\n</c>, or <c>\r\n</c>.</summary>
    EndOfLineTrivia,

    /// <summary>A <c>//</c> comment, to the end of its line.</summary>
    CommentTrivia,

    /// <summary>A <c>///</c> RaceDoc comment of the next item or member.</summary>
    DocCommentTrivia,

    /// <summary>A <c>//!</c> RaceDoc comment of the module of the file.</summary>
    ModuleDocCommentTrivia,

    // Tokens the parser could not place, kept as trivia of the next token so that no text is lost.
    /// <summary>A token that the parser could not place, kept as trivia of the next token.</summary>
    SkippedTokensTrivia,

    // Tokens without text: the layout of spec 3.3, added after lexing, and the end of the file.
    /// <summary>The end of a logical line (spec 3.3), added by the layout pass: it has no text.</summary>
    NewLineToken,

    /// <summary>The start of an indented block, added by the layout pass: it has no text.</summary>
    IndentToken,

    /// <summary>The end of an indented block, added by the layout pass: it has no text.</summary>
    DedentToken,

    /// <summary>The end of the file: no text, and the trivia after the last token.</summary>
    EndOfFileToken,

    // A character that starts no token. The lexer reports it.
    /// <summary>A character that starts no token, which the lexer reports.</summary>
    BadToken,

    /// <summary>A name: <c>total</c>, <c>Product</c>.</summary>
    IdentifierToken,

    /// <summary>An integer literal: <c>42</c>, <c>0xFF</c>, <c>1_000</c>.</summary>
    IntLiteralToken,

    /// <summary>A floating-point literal: <c>3.14</c>, <c>1e-9</c>.</summary>
    FloatLiteralToken,

    /// <summary>A character literal: <c>'a'</c>, <c>'\n'</c>.</summary>
    CharLiteralToken,

    /// <summary>A regular expression literal: <c>/\d+/i</c> (spec 2.4), its pattern as written.</summary>
    RegexLiteralToken,

    // A text literal is split around its holes: "a {b:>3}" is StringStart, StringText, OpenBrace, b, Colon,
    // FormatSpec, CloseBrace, StringEnd. StringStart and StringEnd are " or """.
    /// <summary>The opening <c>"</c> or <c>"""</c> of a text literal.</summary>
    StringStartToken,

    /// <summary>Text between the quotes and the holes of a text literal.</summary>
    StringTextToken,

    /// <summary>The format of a hole, after its colon: <c>.2</c> in <c>{price:.2}</c>.</summary>
    FormatSpecToken,

    /// <summary>The closing <c>"</c> or <c>"""</c> of a text literal, empty when it is missing.</summary>
    StringEndToken,

    // Operators and punctuation (spec 2.6). The lexer makes no >> or >>=: the parser joins > > and > >= into them,
    // because > also closes type arguments, as in Map<text, Map<text, int>>.
    /// <summary><c>+</c></summary>
    PlusToken,

    /// <summary><c>-</c></summary>
    MinusToken,

    /// <summary><c>*</c></summary>
    StarToken,

    /// <summary><c>/</c></summary>
    SlashToken,

    /// <summary><c>%</c></summary>
    PercentToken,

    /// <summary><c>**</c></summary>
    StarStarToken,

    /// <summary><c>==</c></summary>
    EqualsEqualsToken,

    /// <summary><c>!=</c></summary>
    BangEqualsToken,

    /// <summary><c>&lt;</c></summary>
    LessThanToken,

    /// <summary><c>&lt;=</c></summary>
    LessThanEqualsToken,

    /// <summary><c>&gt;</c></summary>
    GreaterThanToken,

    /// <summary><c>&gt;=</c></summary>
    GreaterThanEqualsToken,

    /// <summary><c>&amp;</c></summary>
    AmpersandToken,

    /// <summary><c>|</c></summary>
    BarToken,

    /// <summary><c>^</c></summary>
    CaretToken,

    /// <summary><c>~</c></summary>
    TildeToken,

    /// <summary><c>&lt;&lt;</c></summary>
    LessThanLessThanToken,

    /// <summary><c>&gt;&gt;</c></summary>
    GreaterThanGreaterThanToken,

    /// <summary><c>=</c></summary>
    EqualsToken,

    /// <summary><c>+=</c></summary>
    PlusEqualsToken,

    /// <summary><c>-=</c></summary>
    MinusEqualsToken,

    /// <summary><c>*=</c></summary>
    StarEqualsToken,

    /// <summary><c>/=</c></summary>
    SlashEqualsToken,

    /// <summary><c>%=</c></summary>
    PercentEqualsToken,

    /// <summary><c>&amp;=</c></summary>
    AmpersandEqualsToken,

    /// <summary><c>|=</c></summary>
    BarEqualsToken,

    /// <summary><c>^=</c></summary>
    CaretEqualsToken,

    /// <summary><c>&lt;&lt;=</c></summary>
    LessThanLessThanEqualsToken,

    /// <summary><c>&gt;&gt;=</c></summary>
    GreaterThanGreaterThanEqualsToken,

    /// <summary><c>|&gt;</c></summary>
    PipeToken,

    /// <summary><c>||&gt;</c></summary>
    ParallelPipeToken,

    /// <summary><c>|*&gt;</c></summary>
    FanOutToken,

    /// <summary><c>-&gt;</c></summary>
    ArrowToken,

    /// <summary><c>=&gt;</c></summary>
    FatArrowToken,

    /// <summary><c>!</c></summary>
    BangToken,

    /// <summary><c>?</c></summary>
    QuestionToken,

    /// <summary><c>.</c></summary>
    DotToken,

    /// <summary><c>,</c></summary>
    CommaToken,

    /// <summary><c>:</c></summary>
    ColonToken,

    /// <summary><c>(</c></summary>
    OpenParenToken,

    /// <summary><c>)</c></summary>
    CloseParenToken,

    /// <summary><c>[</c></summary>
    OpenBracketToken,

    /// <summary><c>]</c></summary>
    CloseBracketToken,

    /// <summary><c>{</c></summary>
    OpenBraceToken,

    /// <summary><c>}</c></summary>
    CloseBraceToken,

    /// <summary><c>@</c></summary>
    AtToken,

    // Keywords (spec 2.3). A keyword's text is its name without "Keyword", in lowercase (see SyntaxFacts).
    /// <summary>The keyword <c>abstract</c>.</summary>
    AbstractKeyword,

    /// <summary>The keyword <c>and</c>.</summary>
    AndKeyword,

    /// <summary>The keyword <c>as</c>.</summary>
    AsKeyword,

    /// <summary>The keyword <c>assert</c>.</summary>
    AssertKeyword,

    /// <summary>The keyword <c>atomic</c>.</summary>
    AtomicKeyword,

    /// <summary>The keyword <c>base</c>.</summary>
    BaseKeyword,

    /// <summary>The keyword <c>break</c>.</summary>
    BreakKeyword,

    /// <summary>The keyword <c>class</c>.</summary>
    ClassKeyword,

    /// <summary>The keyword <c>cloneof</c>.</summary>
    CloneofKeyword,

    /// <summary>The keyword <c>const</c>.</summary>
    ConstKeyword,

    /// <summary>The keyword <c>continue</c>.</summary>
    ContinueKeyword,

    /// <summary>The keyword <c>copyof</c>.</summary>
    CopyofKeyword,

    /// <summary>The keyword <c>else</c>.</summary>
    ElseKeyword,

    /// <summary>The keyword <c>enum</c>.</summary>
    EnumKeyword,

    /// <summary>The keyword <c>extends</c>.</summary>
    ExtendsKeyword,

    /// <summary>The keyword <c>fail</c>.</summary>
    FailKeyword,

    /// <summary>The keyword <c>false</c>.</summary>
    FalseKeyword,

    /// <summary>The keyword <c>fn</c>.</summary>
    FnKeyword,

    /// <summary>The keyword <c>for</c>.</summary>
    ForKeyword,

    /// <summary>The keyword <c>if</c>.</summary>
    IfKeyword,

    /// <summary>The keyword <c>implements</c>.</summary>
    ImplementsKeyword,

    /// <summary>The keyword <c>in</c>.</summary>
    InKeyword,

    /// <summary>The keyword <c>interface</c>.</summary>
    InterfaceKeyword,

    /// <summary>The keyword <c>internal</c>.</summary>
    InternalKeyword,

    /// <summary>The keyword <c>is</c>.</summary>
    IsKeyword,

    /// <summary>The keyword <c>lambda</c>.</summary>
    LambdaKeyword,

    /// <summary>The keyword <c>lazy</c>.</summary>
    LazyKeyword,

    /// <summary>The keyword <c>lock</c>.</summary>
    LockKeyword,

    /// <summary>The keyword <c>match</c>.</summary>
    MatchKeyword,

    /// <summary>The keyword <c>module</c>.</summary>
    ModuleKeyword,

    /// <summary>The keyword <c>mut</c>.</summary>
    MutKeyword,

    /// <summary>The keyword <c>none</c>.</summary>
    NoneKeyword,

    /// <summary>The keyword <c>not</c>.</summary>
    NotKeyword,

    /// <summary>The keyword <c>or</c>.</summary>
    OrKeyword,

    /// <summary>The keyword <c>original</c>.</summary>
    OriginalKeyword,

    /// <summary>The keyword <c>override</c>.</summary>
    OverrideKeyword,

    /// <summary>The keyword <c>parallel</c>.</summary>
    ParallelKeyword,

    /// <summary>The keyword <c>partial</c>.</summary>
    PartialKeyword,

    /// <summary>The keyword <c>pass</c>.</summary>
    PassKeyword,

    /// <summary>The keyword <c>private</c>.</summary>
    PrivateKeyword,

    /// <summary>The keyword <c>protected</c>.</summary>
    ProtectedKeyword,

    /// <summary>The keyword <c>public</c>.</summary>
    PublicKeyword,

    /// <summary>The keyword <c>readonly</c>.</summary>
    ReadonlyKeyword,

    /// <summary>The keyword <c>record</c>.</summary>
    RecordKeyword,

    /// <summary>The keyword <c>return</c>.</summary>
    ReturnKeyword,

    /// <summary>The keyword <c>sealed</c>.</summary>
    SealedKeyword,

    /// <summary>The keyword <c>self</c>.</summary>
    SelfKeyword,

    /// <summary>The keyword <c>shared</c>.</summary>
    SharedKeyword,

    /// <summary>The keyword <c>static</c>.</summary>
    StaticKeyword,

    /// <summary>The keyword <c>struct</c>.</summary>
    StructKeyword,

    /// <summary>The keyword <c>true</c>.</summary>
    TrueKeyword,

    /// <summary>The keyword <c>try</c>.</summary>
    TryKeyword,

    /// <summary>The keyword <c>type</c>.</summary>
    TypeKeyword,

    /// <summary>The keyword <c>use</c>.</summary>
    UseKeyword,

    /// <summary>The keyword <c>virtual</c>.</summary>
    VirtualKeyword,

    /// <summary>The keyword <c>while</c>.</summary>
    WhileKeyword,

    /// <summary>The keyword <c>xor</c>: true when exactly one of two booleans is.</summary>
    XorKeyword,

    /// <summary>The keyword <c>yield</c>.</summary>
    YieldKeyword,

    // The names of the built-in types are reserved too.
    /// <summary>The built-in type <c>int</c>.</summary>
    IntKeyword,

    /// <summary>The built-in type <c>float</c>.</summary>
    FloatKeyword,

    /// <summary>The built-in type <c>decimal</c>.</summary>
    DecimalKeyword,

    /// <summary>The built-in type <c>bool</c>.</summary>
    BoolKeyword,

    /// <summary>The built-in type <c>char</c>.</summary>
    CharKeyword,

    /// <summary>The built-in type <c>text</c>.</summary>
    TextKeyword,

    /// <summary>The built-in type <c>never</c>.</summary>
    NeverKeyword,

    /// <summary>The built-in type <c>i8</c>.</summary>
    I8Keyword,

    /// <summary>The built-in type <c>i16</c>.</summary>
    I16Keyword,

    /// <summary>The built-in type <c>i32</c>.</summary>
    I32Keyword,

    /// <summary>The built-in type <c>i64</c>.</summary>
    I64Keyword,

    /// <summary>The built-in type <c>i128</c>.</summary>
    I128Keyword,

    /// <summary>The built-in type <c>u8</c>.</summary>
    U8Keyword,

    /// <summary>The built-in type <c>u16</c>.</summary>
    U16Keyword,

    /// <summary>The built-in type <c>u32</c>.</summary>
    U32Keyword,

    /// <summary>The built-in type <c>u64</c>.</summary>
    U64Keyword,

    /// <summary>The built-in type <c>u128</c>.</summary>
    U128Keyword,

    /// <summary>The built-in type <c>f32</c>.</summary>
    F32Keyword,

    /// <summary>The built-in type <c>f64</c>.</summary>
    F64Keyword,

    // Reserved for later phases: the parser reports them.
    /// <summary><c>async</c>, reserved for a later phase: the parser reports it, then reads it as a name.</summary>
    AsyncKeyword,

    /// <summary><c>await</c>, reserved for a later phase: the parser reports it, then reads it as a name.</summary>
    AwaitKeyword,

    /// <summary><c>spawn</c>, reserved for a later phase: the parser reports it, then reads it as a name.</summary>
    SpawnKeyword,

    /// <summary><c>unsafe</c>, reserved for a later phase: the parser reports it, then reads it as a name.</summary>
    UnsafeKeyword,

    // Nodes, in the order of Syntax.xml: each kind has its generated class (UseDeclaration is UseDeclarationSyntax).
    // List is the node of a list of children. Node kinds come last.
    /// <summary>A list of children: in the red tree, its elements take its place.</summary>
    List,

    /// <summary>The node <see cref="CompilationUnitSyntax"/>.</summary>
    CompilationUnit,

    /// <summary>The node <see cref="ModuleDeclarationSyntax"/>.</summary>
    ModuleDeclaration,

    /// <summary>The node <see cref="UseDeclarationSyntax"/>.</summary>
    UseDeclaration,

    /// <summary>The node <see cref="AliasSyntax"/>.</summary>
    Alias,

    /// <summary>The node <see cref="UseSelectionSyntax"/>.</summary>
    UseSelection,

    /// <summary>The node <see cref="UseNameSyntax"/>.</summary>
    UseName,

    /// <summary>The node <see cref="PathSyntax"/>.</summary>
    Path,

    /// <summary>The node <see cref="ConstDeclarationSyntax"/>.</summary>
    ConstDeclaration,

    /// <summary>The node <see cref="TypeAliasDeclarationSyntax"/>.</summary>
    TypeAliasDeclaration,

    /// <summary>The node <see cref="FunctionDeclarationSyntax"/>.</summary>
    FunctionDeclaration,

    /// <summary>The node <see cref="InitDeclarationSyntax"/>.</summary>
    InitDeclaration,

    /// <summary>The node <see cref="ReturnClauseSyntax"/>.</summary>
    ReturnClause,

    /// <summary>The node <see cref="ErrorClauseSyntax"/>.</summary>
    ErrorClause,

    /// <summary>The node <see cref="TypeDeclarationSyntax"/>.</summary>
    TypeDeclaration,

    /// <summary>The node <see cref="ExtendDeclarationSyntax"/>.</summary>
    ExtendDeclaration,

    /// <summary>The node <see cref="MemberBlockSyntax"/>.</summary>
    MemberBlock,

    /// <summary>The node <see cref="ExtendsClauseSyntax"/>.</summary>
    ExtendsClause,

    /// <summary>The node <see cref="ImplementsClauseSyntax"/>.</summary>
    ImplementsClause,

    /// <summary>The node <see cref="GenericParameterListSyntax"/>.</summary>
    GenericParameterList,

    /// <summary>The node <see cref="GenericParameterSyntax"/>.</summary>
    GenericParameter,

    /// <summary>The node <see cref="GenericConstraintSyntax"/>.</summary>
    GenericConstraint,

    /// <summary>The node <see cref="ParameterListSyntax"/>.</summary>
    ParameterList,

    /// <summary>The node <see cref="ParameterSyntax"/>.</summary>
    Parameter,

    /// <summary>The node <see cref="TypeAnnotationSyntax"/>.</summary>
    TypeAnnotation,

    /// <summary>The node <see cref="DefaultValueClauseSyntax"/>.</summary>
    DefaultValueClause,

    /// <summary>The node <see cref="FieldDeclarationSyntax"/>.</summary>
    FieldDeclaration,

    /// <summary>The node <see cref="AccessorBlockSyntax"/>.</summary>
    AccessorBlock,

    /// <summary>The node <see cref="AccessorDeclarationSyntax"/>.</summary>
    AccessorDeclaration,

    /// <summary>The node <see cref="EnumVariantSyntax"/>.</summary>
    EnumVariant,

    /// <summary>The node <see cref="PassMemberSyntax"/>.</summary>
    PassMember,

    /// <summary>The node <see cref="IncompleteMemberSyntax"/>.</summary>
    IncompleteMember,

    /// <summary>The node <see cref="PredefinedTypeSyntax"/>.</summary>
    PredefinedType,

    /// <summary>The node <see cref="NamedTypeSyntax"/>.</summary>
    NamedType,

    /// <summary>The node <see cref="TypeArgumentListSyntax"/>.</summary>
    TypeArgumentList,

    /// <summary>The node <see cref="LiteralTypeSyntax"/>.</summary>
    LiteralType,

    /// <summary>The node <see cref="ArrayTypeSyntax"/>.</summary>
    ArrayType,

    /// <summary>The node <see cref="OptionalTypeSyntax"/>.</summary>
    OptionalType,

    /// <summary>The node <see cref="ResultTypeSyntax"/>.</summary>
    ResultType,

    /// <summary>The node <see cref="TupleTypeSyntax"/>.</summary>
    TupleType,

    /// <summary>The node <see cref="FunctionTypeSyntax"/>.</summary>
    FunctionType,

    /// <summary>The node <see cref="BlockSyntax"/>.</summary>
    Block,

    /// <summary>The node <see cref="VariableStatementSyntax"/>.</summary>
    VariableStatement,

    /// <summary>The node <see cref="DeclarationStatementSyntax"/>.</summary>
    DeclarationStatement,

    /// <summary>The node <see cref="AssignmentStatementSyntax"/>.</summary>
    AssignmentStatement,

    /// <summary>The node <see cref="ReturnStatementSyntax"/>.</summary>
    ReturnStatement,

    /// <summary>The node <see cref="IfStatementSyntax"/>.</summary>
    IfStatement,

    /// <summary>The node <see cref="ElseClauseSyntax"/>.</summary>
    ElseClause,

    /// <summary>The node <see cref="WhileStatementSyntax"/>.</summary>
    WhileStatement,

    /// <summary>The node <see cref="ForStatementSyntax"/>.</summary>
    ForStatement,

    /// <summary>The node <see cref="ParallelStatementSyntax"/>.</summary>
    ParallelStatement,

    /// <summary>The node <see cref="LockStatementSyntax"/>.</summary>
    LockStatement,

    /// <summary>The node <see cref="SimpleStatementSyntax"/>.</summary>
    SimpleStatement,

    /// <summary>The node <see cref="AssertStatementSyntax"/>.</summary>
    AssertStatement,

    /// <summary>The node <see cref="YieldStatementSyntax"/>.</summary>
    YieldStatement,

    /// <summary>The node <see cref="IncompleteStatementSyntax"/>.</summary>
    IncompleteStatement,

    /// <summary>The node <see cref="ExpressionStatementSyntax"/>.</summary>
    ExpressionStatement,

    /// <summary>The node <see cref="MatchArmSyntax"/>.</summary>
    MatchArm,

    /// <summary>The node <see cref="MatchGuardSyntax"/>.</summary>
    MatchGuard,

    /// <summary>The node <see cref="LiteralExpressionSyntax"/>.</summary>
    LiteralExpression,

    /// <summary>The node <see cref="TextExpressionSyntax"/>.</summary>
    TextExpression,

    /// <summary>The node <see cref="TextPartSyntax"/>.</summary>
    TextPart,

    /// <summary>The node <see cref="InterpolationSyntax"/>.</summary>
    Interpolation,

    /// <summary>The node <see cref="FormatClauseSyntax"/>.</summary>
    FormatClause,

    /// <summary>The node <see cref="NameExpressionSyntax"/>.</summary>
    NameExpression,

    /// <summary>The node <see cref="ParenthesizedExpressionSyntax"/>.</summary>
    ParenthesizedExpression,

    /// <summary>The node <see cref="TupleExpressionSyntax"/>.</summary>
    TupleExpression,

    /// <summary>The node <see cref="ListExpressionSyntax"/>.</summary>
    ListExpression,

    /// <summary>The node <see cref="MapExpressionSyntax"/>.</summary>
    MapExpression,

    /// <summary>The node <see cref="MapEntrySyntax"/>.</summary>
    MapEntry,

    /// <summary>The node <see cref="CallExpressionSyntax"/>.</summary>
    CallExpression,

    /// <summary>The node <see cref="ArgumentListSyntax"/>.</summary>
    ArgumentList,

    /// <summary>The node <see cref="ArgumentSyntax"/>.</summary>
    Argument,

    /// <summary>The node <see cref="IndexExpressionSyntax"/>.</summary>
    IndexExpression,

    /// <summary>The node <see cref="SliceExpressionSyntax"/>.</summary>
    SliceExpression,

    /// <summary>The node <see cref="MemberAccessExpressionSyntax"/>.</summary>
    MemberAccessExpression,

    /// <summary>The node <see cref="PipeExpressionSyntax"/>.</summary>
    PipeExpression,

    /// <summary>The node <see cref="UnaryExpressionSyntax"/>.</summary>
    UnaryExpression,

    /// <summary>The node <see cref="CastExpressionSyntax"/>.</summary>
    CastExpression,

    /// <summary>The node <see cref="BinaryExpressionSyntax"/>.</summary>
    BinaryExpression,

    /// <summary>The node <see cref="IsExpressionSyntax"/>.</summary>
    IsExpression,

    /// <summary>The node <see cref="ConditionalExpressionSyntax"/>.</summary>
    ConditionalExpression,

    /// <summary>The node <see cref="LambdaExpressionSyntax"/>.</summary>
    LambdaExpression,

    /// <summary>The node <see cref="TryExpressionSyntax"/>.</summary>
    TryExpression,

    /// <summary>The node <see cref="FailExpressionSyntax"/>.</summary>
    FailExpression,

    /// <summary>The node <see cref="JumpExpressionSyntax"/>.</summary>
    JumpExpression,

    /// <summary>The node <see cref="MatchExpressionSyntax"/>.</summary>
    MatchExpression,

    /// <summary>The node <see cref="NamePatternSyntax"/>.</summary>
    NamePattern,

    /// <summary>The node <see cref="VariantPatternSyntax"/>.</summary>
    VariantPattern,

    /// <summary>The node <see cref="FieldPatternSyntax"/>.</summary>
    FieldPattern,

    /// <summary>The node <see cref="TypedPatternSyntax"/>.</summary>
    TypedPattern,

    /// <summary>The node <see cref="LiteralPatternSyntax"/>.</summary>
    LiteralPattern,

    /// <summary>The node <see cref="WrappedPatternSyntax"/>.</summary>
    WrappedPattern,

    /// <summary>The node <see cref="RangePatternSyntax"/>.</summary>
    RangePattern,

    /// <summary>The node <see cref="TuplePatternSyntax"/>.</summary>
    TuplePattern,

    /// <summary>The node <see cref="OrPatternSyntax"/>.</summary>
    OrPattern,
}
