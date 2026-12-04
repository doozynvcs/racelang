using System.Collections.Immutable;
using System.Text;

namespace Race.Syntax.Green;

/// <summary>
/// A node of the green tree: its kind and its children in source order, an absent optional child being null. Nodes
/// share this one class; their typed red classes are generated from Syntax.xml, with a typed factory each in
/// <see cref="GreenFactory"/>.
/// </summary>
internal sealed class GreenNode(SyntaxKind kind, ImmutableArray<GreenElement?> slots) : GreenElement(kind)
{
    public int SlotCount => slots.Length;

    public GreenElement? GetSlot(int index) => slots[index];

    public override int FullWidth { get; } = slots.Sum(slot => slot?.FullWidth ?? 0);

    // The elements left to write are on a stack, not in a recursion: a long chain is a deep tree.
    public override void WriteTo(StringBuilder builder)
    {
        var stack = new Stack<GreenElement>([this]);
        while (stack.TryPop(out var element))
        {
            if (element is not GreenNode node)
                element.WriteTo(builder);
            else
                for (var i = node.SlotCount - 1; i >= 0; i--)
                    if (node.GetSlot(i) is { } slot)
                        stack.Push(slot);
        }
    }
}
