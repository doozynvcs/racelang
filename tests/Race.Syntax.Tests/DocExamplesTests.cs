using System.Globalization;
using Xunit;

namespace Race.Syntax.Tests;

/// <summary>
/// The examples of the XML documentation of the public API, run as tests: the compiler does not check the code of an
/// <c>&lt;example&gt;</c>, so each one is repeated here, with what its comments say it gives.
/// </summary>
public sealed class DocExamplesTests
{
    [Fact]
    public void SyntaxTree_Parse()
    {
        var tree = SyntaxTree.Parse("private fn main()\n    print(1)\n");
        var function = (FunctionDeclarationSyntax)tree.Root.Declarations[0];
        Assert.Equal("main", function.Name.Text);
    }

    [Fact]
    public void Formatter_Format()
    {
        var text = Formatter.Format(SyntaxTree.Parse("private fn  main( )\n  print( 1 )\n"));
        Assert.Equal("private fn main()\n    print(1)\n", text);
    }

    [Fact]
    public void DiagnosticFormatter_Format()
    {
        var source = "private fn main()\n    total: int = 0\n";
        var diagnostic = SyntaxTree.Parse(source).Diagnostics[0];
        var lines = DiagnosticFormatter.Format(diagnostic, source, "main.race", CultureInfo.GetCultureInfo("en")).Split('\n');
        Assert.StartsWith(
            "error[declare-with-is]: Race declares a name with `is`, not `=`: write `total: int is ...`.",
            lines[0]
        );
        Assert.Equal(" --> main.race:2:16  " + DiagnosticCatalog.DeclareWithIs.Code, lines[1]);
    }

    [Fact]
    public void DocComment_Of()
    {
        var root = SyntaxTree.Parse("/// Says hello.\nprivate fn greet()\n    pass\n").Root;
        var doc = DocComment.Of((MemberSyntax)root.Declarations[0]);
        Assert.Equal("Says hello.", doc?.Summary);
    }
}
