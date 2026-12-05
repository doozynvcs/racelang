namespace Cartable.Syntax.Green;

/// <summary>Builds green nodes. The factory of each node kind is generated from Syntax.xml.</summary>
internal static partial class GreenFactory
{
    /// <summary>A list node, or null for an empty list: red lists read null as empty.</summary>
    public static GreenNode? List(params ReadOnlySpan<GreenElement> elements) =>
        elements.IsEmpty ? null : new GreenNode(SyntaxKind.List, [.. elements]);
}
