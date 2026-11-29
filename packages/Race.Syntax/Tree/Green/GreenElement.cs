using System.Text;

namespace Race.Syntax.Green;

/// <summary>A token or a node of the green tree: immutable, without a position or a parent (decision 0030).</summary>
internal abstract class GreenElement(SyntaxKind kind)
{
    public SyntaxKind Kind => kind;

    /// <summary>The length of the element's text, trivia included.</summary>
    public abstract int FullWidth { get; }

    public abstract void WriteTo(StringBuilder builder);

    /// <summary>The exact source the element was built from.</summary>
    public string ToFullString()
    {
        var builder = new StringBuilder(FullWidth);
        WriteTo(builder);
        return builder.ToString();
    }
}
