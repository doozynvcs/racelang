using Cartable.Syntax.Green;
using static Cartable.Syntax.SyntaxKind;

namespace Cartable.Syntax;

// Tokens, line breaks, comments and blank lines.
public sealed partial class Formatter
{
    void WriteToken(GreenToken token, Role role)
    {
        switch (token.Kind)
        {
            case NewLineToken:
                EndLine();
                return;
            case IndentToken:
                level++;
                return;
            case DedentToken:
                level--;
                return;
            case EndOfFileToken:
                EndLine();
                nextBlankLines = BlankLines.Keep;
                pendingIndent = 0;
                WriteLeadingTrivia(token, 0);
                return;
        }

        if (!atLineStart && (mustBreak || HasComment(token) || lineStarts.Contains(token)))
            BreakLine(KeptBreakIndent(token, role));
        if (atLineStart)
        {
            var indent = role == Role.Close && brackets.Count > 0 ? brackets.Peek().Base : pendingIndent ?? level;
            WriteLeadingTrivia(token, indent);
            output.Append(' ', indent * IndentWidth);
            lineIndent = indent;
            if (!IsChainToken(token.Kind))
                anchor = indent;
            atLineStart = false;
            pendingIndent = null;
        }
        else if (Spaced(previous, role) || BracesTouch(token, role))
            output.Append(' ');
        // The lines of a multi-line text end with LF, as the others: CRLF is read as LF (spec 1).
        output.Append(token.Kind == StringTextToken ? token.Text.Replace("\r\n", "\n", StringComparison.Ordinal) : token.Text);
        previous = role;

        // Lines inside a bracket are indented from the line of the bracket.
        if (role is Role.Open or Role.AttachedOpen)
            brackets.Push((lineIndent, anchor));
        else if (role == Role.Close && brackets.Count > 0)
            anchor = brackets.Pop().Anchor;

        // A comment after the token ends the line, with the author's spaces before it.
        var comment = token.TrailingTrivia.FirstOrDefault(trivia =>
            trivia.Kind is CommentTrivia or DocCommentTrivia or ModuleDocCommentTrivia
        );
        if (comment is not null)
        {
            var space = token.TrailingTrivia.TakeWhile(trivia => trivia != comment).LastOrDefault();
            output.Append(space is { Kind: WhitespaceTrivia } ? space.Text.Replace('\t', ' ') : " ");
            output.Append(comment.Text.TrimEnd());
            mustBreak = true;
        }
    }

    // In a hole, `{{` and `}}` would be braces of the text: a map at the start or at the end of a hole keeps a space.
    bool BracesTouch(GreenToken token, Role role) =>
        token.Kind == OpenBraceToken && role == Role.Open && previous == Role.TextInner
        || token.Kind == CloseBraceToken && role == Role.TextInner && previous == Role.Close && output[^1] == '}';

    // A line break the author wrote inside a bracket or before a chain line: a closing bracket goes back to the
    // bracket's line, a chain line one level deeper than its expression, any other line one level inside the bracket.
    int KeptBreakIndent(GreenToken token, Role role) =>
        role == Role.Close && brackets.Count > 0 ? brackets.Peek().Base
        : IsChainToken(token.Kind) || brackets.Count == 0 ? anchor + 1
        : brackets.Peek().Base + 1;

    void BreakLine(int indent)
    {
        EndLine();
        pendingIndent = indent;
    }

    void EndLine()
    {
        if (!atLineStart)
            output.Append('\n');
        atLineStart = true;
        mustBreak = false;
        previous = Role.Layout;
    }

    // The comment lines and blank lines before a token that starts a line.
    void WriteLeadingTrivia(GreenToken token, int indent)
    {
        var policy = nextBlankLines;
        nextBlankLines = BlankLines.Keep;
        var blank = 0;
        var lineHasComment = false;
        var first = true;
        var afterModuleDoc = false;
        var run = new List<GreenTrivia>();

        foreach (var trivia in token.LeadingTrivia.Append(null))
        {
            var isComment = trivia?.Kind is CommentTrivia or DocCommentTrivia or ModuleDocCommentTrivia;
            // A run of doc lines ends at a blank line, another kind of comment, or the token.
            if (run.Count > 0 && (trivia is null || blank > 0 || isComment && trivia.Kind != run[0].Kind))
            {
                foreach (var line in run[0].Kind == CommentTrivia ? run.Select(t => t.Text) : AlignTags(run))
                    output.Append(' ', indent * IndentWidth).Append(line.TrimEnd()).Append('\n');
                afterModuleDoc = run[0].Kind == ModuleDocCommentTrivia;
                run.Clear();
            }
            if (trivia is null)
                break;
            if (trivia.Kind == EndOfLineTrivia)
            {
                if (!lineHasComment)
                    blank++;
                lineHasComment = false;
            }
            else if (isComment)
            {
                if (run.Count == 0)
                {
                    output.Append('\n', BlankLinesFor(first ? policy : BlankLines.Keep, blank));
                    first = false;
                    blank = 0;
                }
                run.Add(trivia);
                lineHasComment = true;
            }
        }
        // The module comment is a group of its own: one blank line after it.
        var last =
            first ? policy
            : afterModuleDoc ? BlankLines.One
            : BlankLines.Keep;
        output.Append('\n', BlankLinesFor(last, blank));
    }

    static int BlankLinesFor(BlankLines policy, int source) =>
        policy switch
        {
            BlankLines.None => 0,
            BlankLines.One => 1,
            _ => Math.Min(source, 1),
        };
}
