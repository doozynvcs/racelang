using Xunit;

namespace Race.Syntax.Tests;

public sealed class DocCommentTests
{
    static (DocComment? Doc, string Source) FirstMemberDoc(string source)
    {
        var tree = SyntaxTree.Parse(source);
        Assert.Empty(tree.Diagnostics);
        return (DocComment.Of(tree.Root.Declarations.OfType<MemberSyntax>().First()), source);
    }

    static string At(string source, TextSpan span) => source.Substring(span.Start, span.Length);

    [Fact]
    public void Summary_description_and_tags()
    {
        var (doc, source) = FirstMemberDoc(
            """
            /// Removes units from stock.
            /// The summary can take two lines.
            ///
            /// Products are indexed by [Product.name], not by `names[0]`.
            ///
            /// @param name      Name of the product,
            ///                  as registered.
            /// @returns  A copy.
            /// @fails NotFound  If no product is named `name`.
            /// @see Inventory.add
            public fn take(name: text) -> Product ! StockError
                pass

            """
        );
        Assert.Equal("Removes units from stock.\nThe summary can take two lines.", doc!.Summary);
        Assert.Equal("Products are indexed by [Product.name], not by `names[0]`.", doc.Description);
        Assert.Equal(["param", "returns", "fails", "see"], doc.Tags.Select(tag => tag.Name));
        Assert.Equal(["name", null, "NotFound", "Inventory.add"], doc.Tags.Select(tag => tag.Argument));
        Assert.Equal("Name of the product,\nas registered.", doc.Tags[0].Text);
        Assert.Equal("A copy.", doc.Tags[1].Text);
        Assert.Equal("@param", At(source, doc.Tags[0].Span));
        Assert.Equal("[Product.name]", At(source, Assert.Single(doc.Links).Span));
        Assert.StartsWith("/// Removes", At(source, doc.Span));
    }

    [Fact]
    public void Examples_with_their_options_code_and_output()
    {
        var (doc, source) = FirstMemberDoc(
            """
            /// Adds a product.
            ///
            /// @example bad compile_fail(use-after-move) Using it after a move
            /// ```race
            /// def backup as shop
            /// // An `@` in code starts no tag:
            /// @not_a_tag
            /// ```
            ///
            /// @example Printing
            /// ```
            /// print(1)
            /// ```
            /// ```output
            /// 1
            /// ```
            /// @example no_run ignore("sketch") Without code
            public fn add
                pass

            """
        );
        var examples = doc!.Tags.Select(tag => tag.Example!).ToList();
        Assert.Equal(3, examples.Count);
        Assert.Equal(["bad", "compile_fail(use-after-move)"], examples[0].Options);
        Assert.Equal("Using it after a move", examples[0].Title);
        Assert.Equal("def backup as shop\n// An `@` in code starts no tag:\n@not_a_tag", examples[0].Code);
        Assert.Equal(examples[0].Code, At(source, examples[0].CodeSpan).Replace("/// ", ""));
        Assert.Null(examples[0].Output);
        Assert.Equal(("print(1)", "1"), (examples[1].Code, examples[1].Output));
        Assert.Equal(["no_run", "ignore(\"sketch\")"], examples[2].Options);
        Assert.Null(examples[2].Code);
    }

    [Theory]
    [InlineData("/// Detached by a blank line.\n\npublic const X = 1\n")]
    [InlineData("/// Detached by a comment.\n// A plain comment.\npublic const X = 1\n")]
    [InlineData("//! A module comment.\npublic const X = 1\n")]
    [InlineData("public const X = 1\n")]
    public void Only_the_lines_just_above_a_member_document_it(string source) => Assert.Null(FirstMemberDoc(source).Doc);

    [Fact]
    public void The_module_comment_follows_the_module_line()
    {
        var tree = SyntaxTree.Parse(
            "module Shop\n\n//! The shop.\n//!\n//! @example setup\n//! ```race\n//! def shop as 1\n//! ```\n\n"
                + "/// A constant.\npublic const X = 1\n"
        );
        var module = DocComment.OfModule(tree.Root)!;
        Assert.Equal("The shop.", module.Summary);
        Assert.Equal(["setup"], Assert.Single(module.Tags).Example!.Options);
        Assert.Equal("def shop as 1", module.Tags[0].Example!.Code);
        Assert.Equal("A constant.", DocComment.Of((MemberSyntax)tree.Root.Declarations[1])!.Summary);
    }

    [Fact]
    public void Links_with_a_label_and_web_links()
    {
        var (doc, _) = FirstMemberDoc(
            "/// See [the take method](Inventory.take), [docs](https://example.com) and `[not a link]`.\n"
                + "public const X = 1\n"
        );
        Assert.Equal(
            [("the take method", "Inventory.take"), ("docs", "https://example.com")],
            doc!.Links.Select(link => (link.Label, link.Target))
        );
    }
}
