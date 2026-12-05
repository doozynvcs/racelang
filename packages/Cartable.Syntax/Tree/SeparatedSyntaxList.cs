using System.Collections;

namespace Cartable.Syntax;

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
    /// <summary>How many elements the list has.</summary>
    public int Count => ((list?.Green.SlotCount ?? 0) + 1) / 2;

    /// <summary>The element at <paramref name="index"/>, from 0.</summary>
    /// <param name="index">The position of the element in the list.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="index"/> is negative, or not less than <see cref="Count"/>.</exception>
    public T this[int index] =>
        (uint)index < (uint)Count ? (T)list!.GetNodeSlot(2 * index)! : throw new ArgumentOutOfRangeException(nameof(index));

    /// <summary>The separators between the elements, usually commas, and the trailing one if any.</summary>
    public IEnumerable<SyntaxToken> Separators
    {
        get
        {
            for (var slot = 1; slot < (list?.Green.SlotCount ?? 0); slot += 2)
                yield return list!.GetTokenSlot(slot);
        }
    }

    /// <summary>The elements in source order.</summary>
    public IEnumerator<T> GetEnumerator()
    {
        for (var i = 0; i < Count; i++)
            yield return this[i];
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
