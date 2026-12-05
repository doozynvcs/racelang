using Race.Syntax.Green;

namespace Race.Syntax;

/// <summary>
/// A node of the red tree: a green node with its parent and its position, created on demand (decision 0030). Each
/// kind of node has a typed subclass generated from Syntax.xml, with one property per child.
/// </summary>
public abstract partial class SyntaxNode
{
    // Child nodes are created on first access and kept, so that reading a child twice gives the same object.
    readonly SyntaxNode?[] children;

    // Where each slot of a node with many slots, a long list, starts: built on its first read, as adding up the widths
    // before a slot at each read made reading every element quadratic. Two threads may both build it, equal.
    int[]? slotPositions;

    private protected SyntaxNode(GreenNode green, SyntaxNode? parent, int position)
    {
        Green = green;
        Parent = parent;
        Position = position;
        children = new SyntaxNode?[green.SlotCount];
    }

    internal GreenNode Green { get; }

    /// <summary>The node that holds this one; null for the root, a <see cref="CompilationUnitSyntax"/>.</summary>
    public SyntaxNode? Parent { get; }

    /// <summary>Where the node's full text starts, leading trivia included.</summary>
    public int Position { get; }

    /// <summary>What the node is: each kind has its class, such as <see cref="SyntaxKind.Block"/> and <see cref="BlockSyntax"/>.</summary>
    public SyntaxKind Kind => Green.Kind;

    /// <summary>The node's text with the trivia around it.</summary>
    public TextSpan FullSpan => new(Position, Green.FullWidth);

    /// <summary>The node's text without the trivia around it, from its first to its last token that has text.</summary>
    public TextSpan Span =>
        TextEdge(Green, last: false) is { } start
            ? new(Position + start, TextEdge(Green, last: true)!.Value - start)
            : new(Position, 0);

    // From the start of a node: where its first token with text starts, or where its last one ends; null when no token
    // has text. The walk goes down from one end and stops at that token, rather than read the whole node.
    static int? TextEdge(GreenNode node, bool last)
    {
        var offset = last ? node.FullWidth : 0;
        var stack = new Stack<GreenElement>([node]);
        while (stack.TryPop(out var element))
        {
            if (element is GreenNode inner)
            {
                // The slot at the end the walk starts from goes on the stack last, to come off first.
                for (var i = 0; i < inner.SlotCount; i++)
                    if (inner.GetSlot(last ? i : inner.SlotCount - 1 - i) is { FullWidth: > 0 } slot)
                        stack.Push(slot);
                continue;
            }
            var token = (GreenToken)element;
            if (token.Text.Length > 0)
                return last ? offset - (token.FullWidth - token.LeadingWidth - token.Text.Length) : offset + token.LeadingWidth;
            offset += last ? -token.FullWidth : token.FullWidth;
        }
        return null;
    }

    /// <summary>The exact source of the node, trivia included.</summary>
    public string ToFullString() => Green.ToFullString();

    /// <summary>The exact source of the node, as <see cref="ToFullString"/>.</summary>
    public override string ToString() => ToFullString();

    /// <summary>The child nodes in source order, the elements of a list taking the list's place.</summary>
    public IEnumerable<SyntaxNode> ChildNodes()
    {
        for (var slot = 0; slot < Green.SlotCount; slot++)
        {
            if (GetNodeSlot(slot) is SyntaxListNode list)
                foreach (var element in list.ChildNodes())
                    yield return element;
            else if (GetNodeSlot(slot) is { } child)
                yield return child;
        }
    }

    /// <summary>Every token of the node, in source order, layout tokens and tokens missing from the source included.</summary>
    public IEnumerable<SyntaxToken> DescendantTokens()
    {
        // Each node being read and its next slot are on a stack, not in a recursion: a long chain is a deep tree.
        var stack = new Stack<(SyntaxNode Node, int Slot)>([(this, 0)]);
        while (stack.TryPop(out var top))
        {
            var (node, slot) = top;
            if (slot == node.Green.SlotCount)
                continue;
            stack.Push((node, slot + 1));
            if (node.Green.GetSlot(slot) is GreenToken)
                yield return node.GetTokenSlot(slot);
            else if (node.GetNodeSlot(slot) is { } child)
                stack.Push((child, 0));
        }
    }

    internal SyntaxNode? GetNodeSlot(int slot)
    {
        if (children[slot] is { } cached)
            return cached;
        if (Green.GetSlot(slot) is not GreenNode green)
            return null;
        var child = CreateRed(green, ChildParent, SlotPosition(slot));
        return Interlocked.CompareExchange(ref children[slot], child, null) ?? child;
    }

    // Called for the slots of tokens only, which a green node never leaves null: a missing token is empty.
    internal SyntaxToken GetTokenSlot(int slot) => new(ChildParent, (GreenToken)Green.GetSlot(slot)!, SlotPosition(slot));

    // A list is invisible to its elements: their parent is the node that holds the list.
    SyntaxNode ChildParent => this is SyntaxListNode ? Parent ?? this : this;

    // A child starts after the full text of the children before it.
    int SlotPosition(int slot)
    {
        if (Green.SlotCount > 16)
            return (slotPositions ??= SlotPositions())[slot];
        var position = Position;
        for (var i = 0; i < slot; i++)
            position += Green.GetSlot(i)?.FullWidth ?? 0;
        return position;
    }

    int[] SlotPositions()
    {
        var positions = new int[Green.SlotCount];
        var position = Position;
        for (var i = 0; i < positions.Length; i++)
        {
            positions[i] = position;
            position += Green.GetSlot(i)?.FullWidth ?? 0;
        }
        return positions;
    }

    // Accessors of the generated properties.
    private protected T? GetNode<T>(int slot)
        where T : SyntaxNode => (T?)GetNodeSlot(slot);

    private protected SyntaxToken GetToken(int slot) => GetTokenSlot(slot);

    private protected SyntaxToken? GetOptionalToken(int slot) => Green.GetSlot(slot) is null ? null : GetTokenSlot(slot);

    private protected SyntaxList<T> GetList<T>(int slot)
        where T : SyntaxNode => new(GetNodeSlot(slot));

    private protected SeparatedSyntaxList<T> GetSeparatedList<T>(int slot)
        where T : SyntaxNode => new(GetNodeSlot(slot));

    private protected SyntaxTokenList GetTokenList(int slot) => new(GetNodeSlot(slot));
}
