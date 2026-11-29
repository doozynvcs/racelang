using System.Collections.Immutable;
using Race.Syntax.Green;
using static Race.Syntax.SyntaxKind;

namespace Race.Syntax;

/// <summary>
/// Adds the NEWLINE, INDENT and DEDENT tokens of spec 3.3 to lexed tokens, from the line breaks in their trivia, and
/// checks indentation (decision 0030). Inside brackets and before a line that starts with ".", "|>", "||>" or "|*>",
/// line breaks are ignored (spec 3.4). The added tokens are empty, so the tokens still give back their source.
/// </summary>
internal static class Layout
{
    readonly record struct OpenBracket(GreenToken Token, int Position, int Line, int LineIndentation);

    public static (ImmutableArray<GreenToken> Tokens, ImmutableArray<Diagnostic> Diagnostics) Apply(
        ImmutableArray<GreenToken> tokens
    )
    {
        var output = ImmutableArray.CreateBuilder<GreenToken>(tokens.Length + tokens.Length / 4);
        var diagnostics = ImmutableArray.CreateBuilder<Diagnostic>();
        var indents = new Stack<int>([0]);
        var brackets = new List<OpenBracket>();
        var lineOpen = false; // tokens were added since the last NEWLINE
        var lineIndentation = 0; // of the first line of the current logical line
        var physicalIndentation = 0; // of the current line
        var line = 0;
        var brokenTextLine = -1; // a line whose text the lexer found without its closing quote
        var position = 0;

        for (var i = 0; i < tokens.Length; i++)
        {
            var token = tokens[i];
            var start = position + token.LeadingWidth;
            position += token.FullWidth;

            if (token.Kind == EndOfFileToken)
            {
                CloseBrackets();
                if (lineOpen)
                    Add(NewLineToken);
                for (; indents.Count > 1; indents.Pop())
                    Add(DedentToken);
                output.Add(token);
                break;
            }

            if (i == 0 || StartsLine(tokens[i - 1], token))
            {
                line++;
                // A text left open swallowed the end of its line, closing brackets included: close the brackets of
                // that line, without a second error.
                for (; brackets is [.., var last] && last.Line == brokenTextLine; brackets.RemoveAt(brackets.Count - 1))
                    Add(Closer(last.Token.Kind));

                var indentation = token.LeadingTrivia is [.., { Kind: WhitespaceTrivia } whitespace] ? whitespace.Text : "";
                var width = indentation.Length;
                if (indentation.Contains('\t'))
                    Report(
                        "tab-indentation",
                        start - width,
                        width,
                        "This line is indented with a tab: Race indents with spaces only, 4 per level."
                    );

                if (brackets.Count > 0 && StartsStatement(tokens, i) && width <= brackets[0].LineIndentation)
                    CloseBrackets();

                if (brackets.Count == 0 && IsContinuation(token.Kind) && lineOpen)
                {
                    if (width <= lineIndentation)
                        Report(
                            "continuation-indentation",
                            start,
                            token.Text.Length,
                            $"A line that starts with `{token.Text}` continues the line above, so it must be indented "
                                + "deeper than it."
                        );
                }
                else if (brackets.Count == 0)
                {
                    if (lineOpen)
                        Add(NewLineToken);
                    if (width > indents.Peek())
                    {
                        indents.Push(width);
                        Add(IndentToken);
                    }
                    while (width < indents.Peek())
                    {
                        var inner = indents.Pop();
                        // Between two levels: the line stays in the inner block rather than leaving the outer one.
                        if (width > indents.Peek())
                        {
                            indents.Push(inner);
                            break;
                        }
                        Add(DedentToken);
                    }
                    if (width != indents.Peek())
                        Report(
                            "misaligned-dedent",
                            start,
                            token.Text.Length,
                            "This line does not line up with any enclosing block: give it the indentation of the "
                                + "block it belongs to."
                        );
                    lineIndentation = width;
                }
                physicalIndentation = width;
            }

            output.Add(token);
            lineOpen = true;
            if (token.Kind is OpenParenToken or OpenBracketToken or OpenBraceToken)
                brackets.Add(new OpenBracket(token, start, line, physicalIndentation));
            else if (token.Kind is CloseParenToken or CloseBracketToken or CloseBraceToken && brackets.Count > 0)
                brackets.RemoveAt(brackets.Count - 1);
            else if (token is { Kind: StringEndToken, Text: "" })
                brokenTextLine = line;
        }
        return (output.ToImmutable(), diagnostics.ToImmutable());

        void Add(SyntaxKind kind) => output.Add(new GreenToken(kind, "", [], []));

        void Report(string code, int start, int length, string message) =>
            diagnostics.Add(new Diagnostic(code, message, new TextSpan(start, length)));

        // The brackets still open when a statement starts, or at the end of the file, were never closed: report them
        // and close them with empty tokens, so that the parser sees whole expressions.
        void CloseBrackets()
        {
            foreach (var open in brackets)
            {
                var close = open.Token.Kind switch
                {
                    OpenParenToken => ")",
                    OpenBracketToken => "]",
                    _ => "}",
                };
                Report(
                    "unclosed-bracket",
                    open.Position,
                    1,
                    $"This `{open.Token.Text}` is never closed: add `{close}` at the end of the expression."
                );
            }
            for (var j = brackets.Count - 1; j >= 0; j--)
                Add(Closer(brackets[j].Token.Kind));
            brackets.Clear();
        }
    }

    static SyntaxKind Closer(SyntaxKind open) =>
        open switch
        {
            OpenParenToken => CloseParenToken,
            OpenBracketToken => CloseBracketToken,
            _ => CloseBraceToken,
        };

    static bool StartsLine(GreenToken previous, GreenToken token) =>
        previous.TrailingTrivia is [.., { Kind: EndOfLineTrivia }]
        || token.LeadingTrivia.Any(trivia => trivia.Kind == EndOfLineTrivia);

    static bool IsContinuation(SyntaxKind kind) => kind is DotToken or PipeToken or ParallelPipeToken or FanOutToken;

    // Words that only start a statement or an item, never an expression, and `name is`, which starts a variable. Met
    // at the start of a line inside brackets, no deeper than the line that opened them, they show that a bracket was
    // never closed.
    static bool StartsStatement(ImmutableArray<GreenToken> tokens, int i) =>
        tokens[i].Kind == IdentifierToken && i + 1 < tokens.Length && tokens[i + 1].Kind == IsKeyword
        || tokens[i].Kind
            is MutKeyword
                or ConstKeyword
                or ReturnKeyword
                or ForKeyword
                or WhileKeyword
                or BreakKeyword
                or ContinueKeyword
                or PassKeyword
                or AssertKeyword
                or LockKeyword
                or ParallelKeyword
                or MatchKeyword
                or UseKeyword
                or ModuleKeyword
                or FnKeyword
                or PublicKeyword
                or InternalKeyword
                or PrivateKeyword
                or StructKeyword
                or RecordKeyword
                or ClassKeyword
                or EnumKeyword
                or InterfaceKeyword
                or TypeKeyword
                or YieldKeyword;
}
