using System.Collections;

namespace Race.Syntax;

/// <summary>
/// The nodes of a list with separators, such as the arguments of a call. The list's children alternate: node,
/// separator, node...; a trailing separator is allowed.
/// </summary>
public readonly struct SeparatedSyntaxList<T> : IReadOnlyList<T>
    where T : SyntaxNode
{
    readonly SyntaxNode? list; // null when the list is empty

    internal SeparatedSyntaxList(SyntaxNode? list) => this.list = list;

    // A list that has elements has its node, `list` (null only for an empty list), and its elements are nodes.
    public int Count => ((list?.Green.SlotCount ?? 0) + 1) / 2;

    public T this[int index] =>
        (uint)index < (uint)Count ? (T)list!.GetNodeSlot(2 * index)! : throw new ArgumentOutOfRangeException(nameof(index));

    public IEnumerable<SyntaxToken> Separators
    {
        get
        {
            for (var slot = 1; slot < (list?.Green.SlotCount ?? 0); slot += 2)
                yield return list!.GetTokenSlot(slot);
        }
    }

    public IEnumerator<T> GetEnumerator()
    {
        for (var i = 0; i < Count; i++)
            yield return this[i];
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
