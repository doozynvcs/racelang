using System.Collections;

namespace Race.Syntax;

/// <summary>The nodes of a list, such as the statements of a block.</summary>
public readonly struct SyntaxList<T> : IReadOnlyList<T>
    where T : SyntaxNode
{
    readonly SyntaxNode? list; // null when the list is empty

    internal SyntaxList(SyntaxNode? list) => this.list = list;

    // A list that has elements has its node, `list` (null only for an empty list), and its elements are nodes.
    public int Count => list?.Green.SlotCount ?? 0;

    public T this[int index] =>
        (uint)index < (uint)Count ? (T)list!.GetNodeSlot(index)! : throw new ArgumentOutOfRangeException(nameof(index));

    public IEnumerator<T> GetEnumerator()
    {
        for (var i = 0; i < Count; i++)
            yield return this[i];
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
