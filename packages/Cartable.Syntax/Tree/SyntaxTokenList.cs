using System.Collections;

namespace Cartable.Syntax;

/// <summary>The tokens of a list, such as the modifiers of a member.</summary>
public readonly struct SyntaxTokenList : IReadOnlyList<SyntaxToken>
{
    readonly SyntaxNode? list; // null when the list is empty

    internal SyntaxTokenList(SyntaxNode? list) => this.list = list;

    // A list that has elements has its node, `list` (null only for an empty list).
    /// <summary>How many elements the list has.</summary>
    public int Count => list?.Green.SlotCount ?? 0;

    /// <summary>The element at <paramref name="index"/>, from 0.</summary>
    /// <param name="index">The position of the element in the list.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="index"/> is negative, or not less than <see cref="Count"/>.</exception>
    public SyntaxToken this[int index] =>
        (uint)index < (uint)Count ? list!.GetTokenSlot(index) : throw new ArgumentOutOfRangeException(nameof(index));

    /// <summary>The elements in source order.</summary>
    public IEnumerator<SyntaxToken> GetEnumerator()
    {
        for (var i = 0; i < Count; i++)
            yield return this[i];
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
