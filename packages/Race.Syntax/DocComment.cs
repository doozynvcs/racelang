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

/// <summary>
/// A tag: <c>@param name  text</c>. <see cref="Argument"/> is the parameter of <c>@param</c>, the variant of
/// <c>@fails</c> and the target of <c>@see</c>; <see cref="Span"/> covers the <c>@</c> and the tag's name.
/// </summary>
public sealed record DocTag(string Name, string? Argument, string Text, TextSpan Span, DocExample? Example);

/// <summary>
/// An <c>@example</c> (racedoc.md, section 4): its options (<c>no_run</c>, <c>fails(OutOfStock)</c>...), its title,
/// the code of its fence, and the text of its <c>output</c> fence. <see cref="Code"/> is null when no fence follows
/// the tag; <see cref="CodeSpan"/> then is the tag's span.
/// </summary>
public sealed record DocExample(ImmutableArray<string> Options, string Title, string? Code, TextSpan CodeSpan, string? Output);

/// <summary><c>[Inventory.take]</c>, or <c>[label](target)</c>; the label of the first form is its target.</summary>
public sealed record DocLink(string Label, string Target, TextSpan Span);
