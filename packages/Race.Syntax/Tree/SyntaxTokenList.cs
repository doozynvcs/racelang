using System.Collections;

namespace Race.Syntax;

/// <summary>The tokens of a list, such as the modifiers of a member.</summary>
public readonly struct SyntaxTokenList : IReadOnlyList<SyntaxToken>
{
    readonly SyntaxNode? list; // null when the list is empty

    internal SyntaxTokenList(SyntaxNode? list) => this.list = list;

    // A list that has elements has its node, `list` (null only for an empty list).
    public int Count => list?.Green.SlotCount ?? 0;

    public SyntaxToken this[int index] =>
        (uint)index < (uint)Count ? list!.GetTokenSlot(index) : throw new ArgumentOutOfRangeException(nameof(index));

    public IEnumerator<SyntaxToken> GetEnumerator()
    {
        for (var i = 0; i < Count; i++)
            yield return this[i];
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
