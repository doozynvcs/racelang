using Cartable.Syntax.Green;
using Xunit;

namespace Cartable.Syntax.Tests;

public sealed class SyntaxTreeTests
{
    // Node kinds come last in SyntaxKind, from List on. Syntax.xml without its kind does not compile; this test
    // catches the other way round, a kind left without its node in Syntax.xml.
    [Fact]
    public void Every_node_kind_has_its_typed_class() =>
        Assert.All(Enum.GetValues<SyntaxKind>().SkipWhile(kind => kind != SyntaxKind.List), kind =>
            Assert.Equal(
                kind == SyntaxKind.List ? "SyntaxListNode" : $"{kind}Syntax",
                SyntaxNode.CreateRed(new GreenNode(kind, []), null, 0).GetType().Name
            )
        );

    [Fact]
    public void A_red_tree_gives_typed_children_with_their_positions_and_parents()
    {
        const string source = "use python pandas as pd\n";
        var tokens = Layout.Apply(Lexer.Lex(source).Tokens).Tokens; // use python pandas as pd NEWLINE EOF
        var green = GreenFactory.CompilationUnit(
            GreenFactory.List(
                GreenFactory.UseDeclaration(
                    tokens[0],
                    tokens[1],
                    GreenFactory.Path(GreenFactory.List(tokens[2])),
                    GreenFactory.Alias(tokens[3], tokens[4]),
                    null,
                    tokens[5]
                )
            ),
            tokens[6]
        );
        var root = Assert.IsType<CompilationUnitSyntax>(SyntaxNode.CreateRed(green, null, 0));

        Assert.Equal(source, root.ToFullString());
        var use = Assert.IsType<UseDeclarationSyntax>(Assert.Single(root.Declarations));
        Assert.Same(use, root.Declarations[0]);
        Assert.Same(use, Assert.Single(root.ChildNodes()));
        Assert.Same(root, use.Parent);
        Assert.Equal("python", use.PythonKeyword?.Text);
        Assert.Equal("pandas", Assert.Single(use.Path.Parts).Text);
        Assert.Null(use.Selection);
        Assert.Equal(new TextSpan(18, 5), use.Alias!.Span);
        Assert.Same(use, use.Alias.Parent);
        Assert.Equal(new TextSpan(0, 23), use.Span);
        Assert.Equal(new TextSpan(0, 24), use.FullSpan);
        Assert.Equal(["use", "python", "pandas", "as", "pd", "", ""], root.DescendantTokens().Select(t => t.Text));
    }

    // A sum of 20,000 terms is a tree 20,000 deep: its walks do not recurse.
    [Fact]
    public void A_deep_tree_gives_back_its_text_and_its_tokens()
    {
        var source = $"private const X is 1{string.Concat(Enumerable.Repeat(" + 1", 20_000))}\n";
        var root = SyntaxTree.Parse(source).Root;
        Assert.Equal(source, root.ToFullString());
        Assert.Equal(source, string.Concat(root.DescendantTokens().Select(token => token.ToFullString())));
    }

    [Fact]
    public void A_separated_list_alternates_nodes_and_separators()
    {
        var tokens = Lexer.Lex("(a, b,)").Tokens; // ( a , b , ) EOF
        var green = GreenFactory.TupleExpression(
            tokens[0],
            GreenFactory.List(
                GreenFactory.NameExpression(tokens[1]),
                tokens[2],
                GreenFactory.NameExpression(tokens[3]),
                tokens[4]
            ),
            tokens[5]
        );
        var tuple = Assert.IsType<TupleExpressionSyntax>(SyntaxNode.CreateRed(green, null, 0));

        Assert.Equal(["a", "b"], tuple.Elements.Select(element => ((NameExpressionSyntax)element).Name.Text));
        Assert.Equal([2, 5], tuple.Elements.Separators.Select(comma => comma.Span.Start));
        Assert.Throws<ArgumentOutOfRangeException>(() => tuple.Elements[2]);
    }
}
