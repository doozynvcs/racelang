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

    public override void WriteTo(StringBuilder builder)
    {
        foreach (var slot in slots)
            slot?.WriteTo(builder);
    }
}
