using Race.Syntax.Green;
using static Race.Syntax.SyntaxKind;

namespace Race.Syntax;

// The spacing role of each token.
public sealed partial class Formatter
{
    // How a token is spaced: the text it follows and the text that follows it.
    enum Role
    {
        Default,
        Open, // ( [ { of a tuple, list, map or parenthesized expression: a space before
        AttachedOpen, // ( [ < of a call, index, parameters or type arguments: no space before
        Close,
        Comma,
        Dot,
        Prefix, // - and ~ before their operand
        Colon, // name: Type, key: value, name: argument
        TightColon, // slices and formats: xs[1:3], {x:.2}
        Question,
        TextStart,
        TextInner,
        TextEnd,
        Layout,
    }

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

    static Role RoleOf(GreenToken token, SyntaxKind owner) =>
        token.Kind switch
        {
            StringStartToken => Role.TextStart,
            StringTextToken or FormatSpecToken => Role.TextInner,
            StringEndToken => Role.TextEnd,
            OpenBraceToken or CloseBraceToken when owner == Interpolation => Role.TextInner,
            CommaToken => Role.Comma,
            DotToken => Role.Dot,
            QuestionToken => Role.Question,
            ColonToken when owner is SliceExpression or FormatClause => Role.TightColon,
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
            || owner == ParameterList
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
                or InitDeclaration
                or TypeDeclaration
                or ExtendDeclaration
                or FieldDeclaration
                or EnumVariant
                or PassMember
                or IncompleteMember;

    static bool HasComment(GreenToken token) =>
        token.LeadingTrivia.Any(trivia => trivia.Kind is CommentTrivia or DocCommentTrivia or ModuleDocCommentTrivia);

    // The tokens of an element, with or without those of the blocks of its lambdas. The elements left to read are on a
    // stack, not in a recursion: a long chain is a deep tree.
    static IEnumerable<GreenToken> Tokens(GreenElement element, bool blocks = true)
    {
        var stack = new Stack<GreenElement>([element]);
        while (stack.TryPop(out var top))
        {
            if (top is GreenToken token)
                yield return token;
            else if (top is GreenNode node && (blocks || node.Kind != Block))
                for (var i = node.SlotCount - 1; i >= 0; i--)
                    if (node.GetSlot(i) is { } child)
                        stack.Push(child);
        }
    }
}
