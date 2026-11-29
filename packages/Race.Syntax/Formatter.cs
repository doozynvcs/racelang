using System.Text;
using Race.Syntax.Green;
using static Race.Syntax.SyntaxKind;

namespace Race.Syntax;

/// <summary>
/// <c>race fmt</c>: prints a tree in the canonical form of spec 3.5. Indentation comes from the blocks, spaces from the
/// role of each token, and line breaks inside brackets and before chain lines from the author; a bracketed list
/// written over several lines gets one element per line and a trailing comma. Comments and single blank lines are
/// kept, and RaceDoc tags are aligned (racedoc.md, section 3).
/// </summary>
public sealed class Formatter
{
    // How a token is spaced: the text it follows and the text that follows it.
    enum Role
    {
        Default,
        Open, // ( [ { of a tuple, list, map, parenthesized expression or lambda parameters: a space before
        AttachedOpen, // ( [ < of a call, index, parameters or type arguments: no space before
        Close,
        Comma,
        Dot,
        Prefix, // - and ~ before their operand
        Colon, // name: Type, key: value, name: argument
        TightColon, // slices, use selections and formats: xs[1:3], std:fs, {x:.2}
        Question,
        TextStart,
        TextInner,
        TextEnd,
        Layout,
    }

    // How many blank lines go before a line: none, exactly one, or the author's choice of zero or one.
    enum BlankLines
    {
        None,
        One,
        Keep,
    }

    const int IndentWidth = 4;

    readonly StringBuilder output = new();
    readonly HashSet<GreenToken> lineStarts = new(ReferenceEqualityComparer.Instance);
    readonly Stack<int> bracketBases = new(); // indentation of the line of each open bracket
    int level; // blocks open
    int? pendingIndent; // the indentation of the next line, when a list or a kept break sets it
    int lineIndent; // indentation of the current line
    int anchor; // indentation of the line where the current expression started, for chain lines
    bool atLineStart = true;
    bool mustBreak; // the last token ended with a comment
    Role previous = Role.Layout;
    BlankLines nextBlankLines = BlankLines.None;

    Formatter(GreenNode root)
    {
        // The tokens that start a line in the source. Layout tokens have no text and start nothing.
        GreenToken? before = null;
        foreach (var token in Tokens(root).Where(token => token.Text.Length > 0))
        {
            if (
                before is null
                || before.TrailingTrivia is [.., { Kind: EndOfLineTrivia }]
                || token.LeadingTrivia.Any(trivia => trivia.Kind == EndOfLineTrivia)
            )
                lineStarts.Add(token);
            before = token;
        }
    }

    /// <summary>The canonical text of a file, or null when it has errors: only a whole tree is formatted.</summary>
    public static string? Format(SyntaxTree tree)
    {
        if (!tree.Diagnostics.IsEmpty)
            return null;
        var formatter = new Formatter(tree.Root.Green);
        formatter.Write(tree.Root.Green, None, None);
        var text = formatter.output.ToString().TrimEnd('\n');
        return text.Length == 0 ? "" : text + "\n";
    }

    // ------------------------------------------------------------------------------------------- nodes

    void Write(GreenElement element, SyntaxKind owner, SyntaxKind ownerParent)
    {
        if (element is GreenToken token)
        {
            WriteToken(token, RoleOf(token, owner, ownerParent));
            return;
        }
        var node = (GreenNode)element;
        switch (node.Kind)
        {
            case List:
                for (var i = 0; i < node.SlotCount; i++)
                    if (node.GetSlot(i) is { } child)
                        Write(child, owner, ownerParent);
                return;
            case CompilationUnit:
                WriteDeclarations(node.GetSlot(0) as GreenNode, top: true);
                Write(node.GetSlot(1)!, node.Kind, owner);
                return;
            case MemberBlock:
                Write(node.GetSlot(0)!, node.Kind, owner);
                Write(node.GetSlot(1)!, node.Kind, owner);
                WriteDeclarations(node.GetSlot(2) as GreenNode, top: false);
                Write(node.GetSlot(3)!, node.Kind, owner);
                return;
            case Block or MatchExpression:
                var items = node.Kind == Block ? 2 : 4; // the slot of the statements or the arms
                for (var i = 0; i < node.SlotCount; i++)
                {
                    if (i == items)
                        WriteLines(node.GetSlot(i) as GreenNode, node.Kind);
                    else if (node.GetSlot(i) is { } child)
                        Write(child, node.Kind, owner);
                }
                return;
        }
        if (IsMember(node.Kind) && node.GetSlot(0) is GreenNode { Kind: List } modifiers)
        {
            WriteModifiers(modifiers);
            WriteSlots(node, 1, owner);
            return;
        }
        WriteSlots(node, 0, owner);
    }

    void WriteSlots(GreenNode node, int from, SyntaxKind parent)
    {
        for (var i = from; i < node.SlotCount; i++)
        {
            if (node.GetSlot(i) is not { } slot)
                continue;
            // A bracket, a list and its closing bracket: the list may be written over several lines.
            if (
                slot is GreenToken open
                && IsOpener(open, node.Kind)
                && i + 2 < node.SlotCount
                && node.GetSlot(i + 1) is null or GreenNode { Kind: List }
                && node.GetSlot(i + 2) is GreenToken close
            )
            {
                WriteBracketedList(open, node.GetSlot(i + 1) as GreenNode, close, node.Kind, parent);
                i += 2;
                continue;
            }
            Write(slot, node.Kind, parent);
        }
    }

    void WriteBracketedList(GreenToken open, GreenNode? list, GreenToken close, SyntaxKind owner, SyntaxKind parent)
    {
        WriteToken(open, RoleOf(open, owner, parent));
        var children = list is null ? [] : Enumerable.Range(0, list.SlotCount).Select(i => list.GetSlot(i)!).ToList();
        var multiLine =
            children.Count > 0 && (lineStarts.Contains(close) || children.SelectMany(Tokens).Any(lineStarts.Contains));
        var bracketBase = bracketBases.Peek();
        for (var i = 0; i < children.Count; i++)
        {
            if (i % 2 == 1) // a separator
            {
                if (multiLine || i < children.Count - 1)
                    Write(children[i], owner, parent);
                continue;
            }
            if (multiLine)
                BreakLine(bracketBase + 1);
            Write(children[i], owner, parent);
            if (multiLine && i == children.Count - 1)
                WriteToken(new GreenToken(CommaToken, ",", [], []), Role.Comma);
        }
        if (multiLine)
            BreakLine(bracketBase);
        WriteToken(close, Role.Close);
    }

    // Declarations at the top of a file or in a type (spec 3.5): one blank line between them, none between two
    // `use` lines, fields, variants, required methods or one-line constants written without a doc comment.
    void WriteDeclarations(GreenNode? list, bool top)
    {
        GreenNode? before = null;
        for (var i = 0; list is not null && i < list.SlotCount; i++)
        {
            var declaration = (GreenNode)list.GetSlot(i)!;
            nextBlankLines =
                before is null ? BlankLines.None
                : Compact(before) is { } kind && Compact(declaration) == kind ? BlankLines.None
                : BlankLines.One;
            Write(declaration, top ? CompilationUnit : MemberBlock, None);
            before = declaration;
        }
    }

    SyntaxKind? Compact(GreenNode declaration)
    {
        if (Tokens(declaration).First().LeadingTrivia.Any(trivia => trivia.Kind == DocCommentTrivia))
            return null;
        var oneLine = !Tokens(declaration)
            .Skip(1)
            .Any(token => lineStarts.Contains(token) || token.Kind == StringTextToken && token.Text.Contains('\n'));
        return declaration.Kind switch
        {
            UseDeclaration or FieldDeclaration or EnumVariant => declaration.Kind,
            FunctionDeclaration when declaration.GetSlot(7) is null => declaration.Kind, // no body
            ConstDeclaration when oneLine => declaration.Kind,
            _ => null,
        };
    }

    // Statements and match arms keep the author's single blank lines, except before the first one.
    void WriteLines(GreenNode? list, SyntaxKind owner)
    {
        for (var i = 0; list is not null && i < list.SlotCount; i++)
        {
            nextBlankLines = i == 0 ? BlankLines.None : BlankLines.Keep;
            Write(list.GetSlot(i)!, owner, None);
        }
    }

    // Spec 3.5: visibility, then `static`, then one of `readonly`, `lazy`, `shared`, `atomic`. The comments above
    // the declaration stay first.
    void WriteModifiers(GreenNode list)
    {
        var modifiers = Enumerable.Range(0, list.SlotCount).Select(i => (GreenToken)list.GetSlot(i)!).ToList();
        var ordered = modifiers
            .OrderBy(token =>
                token.Kind switch
                {
                    PublicKeyword or InternalKeyword or PrivateKeyword => 0,
                    StaticKeyword => 1,
                    _ => 2,
                }
            )
            .ToList();
        for (var i = 0; i < ordered.Count; i++)
            WriteToken(
                ordered.SequenceEqual(modifiers)
                    ? ordered[i]
                    : new GreenToken(ordered[i].Kind, ordered[i].Text, i == 0 ? modifiers[0].LeadingTrivia : [], []),
                Role.Default
            );
    }

    // ------------------------------------------------------------------------------------------- tokens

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
            var indent = pendingIndent ?? level;
            WriteLeadingTrivia(token, indent);
            output.Append(' ', indent * IndentWidth);
            lineIndent = indent;
            if (!IsChainToken(token.Kind))
                anchor = indent;
            atLineStart = false;
            pendingIndent = null;
        }
        else if (Spaced(previous, role))
            output.Append(' ');
        output.Append(token.Text);
        previous = role;

        // Lines inside a bracket are indented from the line of the bracket.
        if (role is Role.Open or Role.AttachedOpen)
            bracketBases.Push(lineIndent);
        else if (role == Role.Close && bracketBases.Count > 0)
            bracketBases.Pop();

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

    // A line break the author wrote inside a bracket or before a chain line: a closing bracket goes back to the
    // bracket's line, a chain line one level deeper than its expression, any other line one level inside the bracket.
    int KeptBreakIndent(GreenToken token, Role role) =>
        role == Role.Close && bracketBases.Count > 0 ? bracketBases.Peek()
        : IsChainToken(token.Kind) || bracketBases.Count == 0 ? anchor + 1
        : bracketBases.Peek() + 1;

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
            if (run.Count > 0 && (trivia is null || blank > 0 || isComment && trivia!.Kind != run[0].Kind))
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

    // racedoc.md, section 3: the texts of consecutive tags line up, two spaces after the longest tag. `@param` and
    // `@returns` line up together; the other tags with their own kind. Lines inside code fences are left as they are.
    static List<string> AlignTags(List<GreenTrivia> run)
    {
        var prefix = run[0].Text[..3];
        var bodies = run.Select(trivia => trivia.Text.Length > 3 && trivia.Text[3] == ' ' ? trivia.Text[4..] : trivia.Text[3..])
            .ToList();
        var heads = new (string Key, string Head, string Text)?[bodies.Count];
        var inFence = false;
        for (var i = 0; i < bodies.Count; i++)
        {
            var body = bodies[i];
            if (body.TrimStart().StartsWith("```", StringComparison.Ordinal))
                inFence = !inFence;
            else if (!inFence && body.StartsWith('@') && !body.StartsWith("@example", StringComparison.Ordinal))
            {
                var parts = body.Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
                var name = parts[0];
                var rest = parts.Length > 1 ? parts[1].Trim() : "";
                if (name is "@param" or "@fails" or "@see" && rest.Length > 0)
                {
                    var argument = rest.Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
                    name += " " + argument[0];
                    rest = argument.Length > 1 ? argument[1].Trim() : "";
                }
                heads[i] = (parts[0] == "@returns" ? "@param" : parts[0], name, rest);
            }
        }

        var lines = new List<string>();
        for (var i = 0; i < bodies.Count; i++)
        {
            if (heads[i] is not { } head)
            {
                lines.Add(bodies[i].Length == 0 ? prefix : $"{prefix} {bodies[i]}");
                continue;
            }
            // The group: the consecutive tag lines with the same key around this one.
            var (start, end) = (i, i);
            while (start > 0 && heads[start - 1]?.Key == head.Key)
                start--;
            while (end < bodies.Count - 1 && heads[end + 1]?.Key == head.Key)
                end++;
            var column = Enumerable.Range(start, end - start + 1).Max(j => heads[j]!.Value.Head.Length) + 2;
            lines.Add(head.Text.Length == 0 ? $"{prefix} {head.Head}" : $"{prefix} {head.Head.PadRight(column)}{head.Text}");
        }
        return lines;
    }

    // ------------------------------------------------------------------------------------------- roles

    static bool Spaced(Role before, Role token) =>
        before
            is not (
                Role.Layout
                or Role.Open
                or Role.AttachedOpen
                or Role.Dot
                or Role.Prefix
                or Role.TightColon
                or Role.TextStart
                or Role.TextInner
            )
        && token
            is not (
                Role.Close
                or Role.Comma
                or Role.Dot
                or Role.Question
                or Role.Colon
                or Role.TightColon
                or Role.TextInner
                or Role.TextEnd
                or Role.AttachedOpen
            );

    static Role RoleOf(GreenToken token, SyntaxKind owner, SyntaxKind ownerParent) =>
        token.Kind switch
        {
            StringStartToken => Role.TextStart,
            StringTextToken or FormatSpecToken => Role.TextInner,
            StringEndToken => Role.TextEnd,
            OpenBraceToken or CloseBraceToken when owner == Interpolation => Role.TextInner,
            CommaToken => Role.Comma,
            DotToken => Role.Dot,
            QuestionToken => Role.Question,
            ColonToken when owner is SliceExpression or UseSelection or FormatClause => Role.TightColon,
            ColonToken => Role.Colon,
            MinusToken or TildeToken when owner == UnaryExpression => Role.Prefix,
            OpenParenToken or OpenBracketToken or OpenBraceToken or LessThanToken when IsOpener(token, owner) => owner
                is ArgumentList
                    or TypeArgumentList
                    or GenericParameterList
                    or VariantPattern
                    or RangePattern
                    or ArrayType
                    or IndexExpression
                    or FunctionType
            || owner == ParameterList && ownerParent != LambdaExpression
                ? Role.AttachedOpen
                : Role.Open,
            CloseParenToken or CloseBracketToken or CloseBraceToken => Role.Close,
            GreaterThanToken when owner is TypeArgumentList or GenericParameterList => Role.Close,
            _ => Role.Default,
        };

    static bool IsOpener(GreenToken token, SyntaxKind owner) =>
        token.Kind is OpenParenToken or OpenBracketToken or OpenBraceToken
        || token.Kind == LessThanToken && owner is TypeArgumentList or GenericParameterList;

    static bool IsChainToken(SyntaxKind kind) => kind is DotToken or PipeToken or ParallelPipeToken or FanOutToken;

    static bool IsMember(SyntaxKind kind) =>
        kind
            is ConstDeclaration
                or TypeAliasDeclaration
                or FunctionDeclaration
                or TypeDeclaration
                or FieldDeclaration
                or PropertyDeclaration
                or EnumVariant
                or PassMember
                or IncompleteMember;

    static bool HasComment(GreenToken token) =>
        token.LeadingTrivia.Any(trivia => trivia.Kind is CommentTrivia or DocCommentTrivia or ModuleDocCommentTrivia);

    static IEnumerable<GreenToken> Tokens(GreenElement element)
    {
        if (element is GreenToken token)
        {
            yield return token;
            yield break;
        }
        var node = (GreenNode)element;
        for (var i = 0; i < node.SlotCount; i++)
            if (node.GetSlot(i) is { } child)
                foreach (var descendant in Tokens(child))
                    yield return descendant;
    }
}
