using System.Collections;

namespace Cartable.Syntax;

/// <summary>The nodes of a list, such as the statements of a block.</summary>
public readonly struct SyntaxList<T> : IReadOnlyList<T>
    where T : SyntaxNode
{
    readonly SyntaxNode? list; // null when the list is empty

    internal SyntaxList(SyntaxNode? list) => this.list = list;

    // A list that has elements has its node, `list` (null only for an empty list), and its elements are nodes.
    /// <summary>How many elements the list has.</summary>
    public int Count => list?.Green.SlotCount ?? 0;

    /// <summary>The element at <paramref name="index"/>, from 0.</summary>
    /// <param name="index">The position of the element in the list.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="index"/> is negative, or not less than <see cref="Count"/>.</exception>
    public T this[int index] =>
        (uint)index < (uint)Count ? (T)list!.GetNodeSlot(index)! : throw new ArgumentOutOfRangeException(nameof(index));

    /// <summary>The elements in source order.</summary>
    public IEnumerator<T> GetEnumerator()
    {
        for (var i = 0; i < Count; i++)
            yield return this[i];
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
