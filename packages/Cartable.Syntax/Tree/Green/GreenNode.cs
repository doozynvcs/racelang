using System.Collections.Immutable;
using System.Text;

namespace Cartable.Syntax.Green;

/// <summary>
/// A node of the green tree: its kind and its children in source order, an absent optional child being null. Nodes
/// share this one class; their typed red classes are generated from Syntax.xml, with a typed factory each in
/// <see cref="GreenFactory"/>.
/// </summary>
internal sealed class GreenNode(SyntaxKind kind, ImmutableArray<GreenElement?> slots) : GreenElement(kind)
{
    public int SlotCount => slots.Length;

    public GreenElement? GetSlot(int index) => slots[index];

    public override int FullWidth { get; } = Width(slots);

    // A loop, not Enumerable.Sum, which boxes the array and allocates an enumerator for every node.
    static int Width(ImmutableArray<GreenElement?> slots)
    {
        var width = 0;
        foreach (var slot in slots)
            width += slot?.FullWidth ?? 0;
        return width;
    }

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
