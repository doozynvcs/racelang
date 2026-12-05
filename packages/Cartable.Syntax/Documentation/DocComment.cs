using System.Collections.Immutable;

namespace Cartable.Syntax;

/// <summary>
/// A RaceDoc comment read into its parts (racedoc.md, section 2). Reading checks nothing: the checks of racedoc.md,
/// section 6, belong to semantic analysis (P2), which has the spans to report them.
/// </summary>
/// <param name="Summary">The first paragraph.</param>
/// <param name="Description">The Markdown between the summary and the first tag.</param>
/// <param name="Tags">The tags, in source order.</param>
/// <param name="Links">The links of the text and the tags, outside code.</param>
/// <param name="Span">The comment lines, from the first `///` or `//!` to the end of the last line.</param>
public sealed record DocComment(
    string Summary,
    string Description,
    ImmutableArray<DocTag> Tags,
    ImmutableArray<DocLink> Links,
    TextSpan Span
)
{
    /// <summary>The <c>///</c> comment on the lines just above a member, or null.</summary>
    /// <param name="member">An item or a member of a type.</param>
    /// <returns>The comment read into its parts; null when no <c>///</c> line is just above the member.</returns>
    /// <example>
    /// <code>
    /// var root = SyntaxTree.Parse("/// Says hello.\nprivate fn greet()\n    pass\n").Root;
    /// var doc = DocComment.Of((MemberSyntax)root.Declarations[0]);
    /// Console.WriteLine(doc?.Summary); // Says hello.
    /// </code>
    /// </example>
    public static DocComment? Of(MemberSyntax member) =>
        DocCommentParser.Parse(DocCommentParser.ItemLines(member.DescendantTokens().First()));

    /// <summary>The <c>//!</c> comment of a file, after its optional <c>module</c> line, or null.</summary>
    public static DocComment? OfModule(CompilationUnitSyntax root)
    {
        var declarations = root.Declarations;
        var skip = declarations.Count > 0 && declarations[0] is ModuleDeclarationSyntax ? 1 : 0;
        var first = declarations.Count > skip ? declarations[skip] : null;
        var token = first?.DescendantTokens().First() ?? root.EndOfFile;
        return DocCommentParser.Parse(DocCommentParser.ModuleLines(token));
    }
}
