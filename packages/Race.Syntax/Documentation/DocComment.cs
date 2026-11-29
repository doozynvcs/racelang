using System.Collections.Immutable;

namespace Race.Syntax;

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
    public static DocComment? Of(MemberSyntax member) =>
        DocCommentParser.Parse(DocCommentParser.ItemLines(member.DescendantTokens().First()));

    /// <summary>The <c>//!</c> comment of a file, after its optional <c>module</c> line, or null.</summary>
    public static DocComment? OfModule(CompilationUnitSyntax root)
    {
        var first =
            root.Declarations.Count > 0 && root.Declarations[0] is ModuleDeclarationSyntax
                ? root.Declarations.Skip(1).FirstOrDefault()
                : root.Declarations.FirstOrDefault();
        var token = first?.DescendantTokens().First() ?? root.EndOfFile;
        return DocCommentParser.Parse(DocCommentParser.ModuleLines(token));
    }
}
