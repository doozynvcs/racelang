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
    readonly record struct OpenBracket(GreenToken Token, int Position, int LineIndentation);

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
                var indentation = token.LeadingTrivia is [.., { Kind: WhitespaceTrivia } whitespace] ? whitespace.Text : "";
                var width = indentation.Length;
                if (indentation.Contains('\t'))
                    Report(
                        "tab-indentation",
                        start - width,
                        width,
                        "This line is indented with a tab: Race indents with spaces only, 4 per level."
                    );

                if (brackets.Count > 0 && StartsStatement(token.Kind) && width <= brackets[0].LineIndentation)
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
                    for (; width < indents.Peek(); indents.Pop())
                        Add(DedentToken);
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
                brackets.Add(new OpenBracket(token, start, physicalIndentation));
            else if (token.Kind is CloseParenToken or CloseBracketToken or CloseBraceToken && brackets.Count > 0)
                brackets.RemoveAt(brackets.Count - 1);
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
                Add(
                    brackets[j].Token.Kind switch
                    {
                        OpenParenToken => CloseParenToken,
                        OpenBracketToken => CloseBracketToken,
                        _ => CloseBraceToken,
                    }
                );
            brackets.Clear();
        }
    }

    static bool StartsLine(GreenToken previous, GreenToken token) =>
        previous.TrailingTrivia is [.., { Kind: EndOfLineTrivia }]
        || token.LeadingTrivia.Any(trivia => trivia.Kind == EndOfLineTrivia);

    static bool IsContinuation(SyntaxKind kind) => kind is DotToken or PipeToken or ParallelPipeToken or FanOutToken;

    // Words that only start a statement or an item, never an expression. Met at the start of a line inside brackets,
    // no deeper than the line that opened them, they show that a bracket was never closed.
    static bool StartsStatement(SyntaxKind kind) =>
        kind
            is DefKeyword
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
                or TypeKeyword;
}
