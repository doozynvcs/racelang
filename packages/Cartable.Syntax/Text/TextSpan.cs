namespace Cartable.Syntax;

/// <summary>
/// A range of characters in a source text. Positions count the UTF-16 code units of the C# string, the default
/// encoding of positions in the Language Server Protocol: a character outside the Basic Multilingual Plane counts two.
/// </summary>
/// <param name="Start">Where the range starts, from the start of the text.</param>
/// <param name="Length">How many code units it covers; 0 for a place between two characters.</param>
public readonly record struct TextSpan(int Start, int Length)
{
    /// <summary>Where the range ends: the first position after it.</summary>
    public int End => Start + Length;
}
