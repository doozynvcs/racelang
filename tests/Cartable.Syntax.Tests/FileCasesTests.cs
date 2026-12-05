using System.Text;
using Cartable.Syntax.Green;
using Cartable.Tests;
using Xunit;

namespace Cartable.Syntax.Tests;

/// <summary>
/// The cases kept as files, beside tests/errors: adding a case is adding a <c>.race</c> file, and
/// <c>just update-expected</c> writes its expected output beside it, to review with <c>git diff</c>.
/// tests/syntax holds sources with their tokens and their tree, tests/format messy sources with their canonical form.
/// </summary>
public sealed class FileCasesTests
{
    public static TheoryData<string> SyntaxCases() => Cases("syntax");

    public static TheoryData<string> FormatCases() => Cases("format");

    [Theory]
    [MemberData(nameof(SyntaxCases))]
    public void A_source_gives_its_tokens_and_its_tree(string name)
    {
        var tree = SyntaxTree.Parse(Read("syntax", name));
        Assert.Empty(tree.Diagnostics.Select(diagnostic => $"{diagnostic.Slug} at {diagnostic.Span.Start}"));
        var text = new StringBuilder();
        Write(text, tree.Root.Green, 0);
        Expected.Match(Path.Combine("tests", "syntax", Path.ChangeExtension(name, ".txt")), text.ToString());
    }

    [Theory]
    [MemberData(nameof(FormatCases))]
    public void A_source_formats_to_its_canonical_form(string name)
    {
        var formatted = Formatter.Format(SyntaxTree.Parse(Read("format", name)));
        Assert.NotNull(formatted);
        Expected.Match(Path.Combine("tests", "format", Path.ChangeExtension(name, ".txt")), formatted);
        Assert.Equal(formatted, Formatter.Format(SyntaxTree.Parse(formatted)));
    }

    static TheoryData<string> Cases(string folder) =>
        new(
            Directory
                .GetFiles(Path.Combine(Expected.RepositoryRoot, "tests", folder), "*.race")
                .Select(Path.GetFileName)
                .OfType<string>()
                .Order(StringComparer.Ordinal)
        );

    static string Read(string folder, string name) =>
        File.ReadAllText(Path.Combine(Expected.RepositoryRoot, "tests", folder, name));

    // One node per line, its children indented below it; a token as its kind and its text, without its trivia. The
    // lists of the tree add no line of their own.
    static void Write(StringBuilder text, GreenNode node, int depth)
    {
        if (node.Kind != SyntaxKind.List)
        {
            text.Append(' ', depth * 2).Append(node.Kind).Append('\n');
            depth++;
        }
        for (var i = 0; i < node.SlotCount; i++)
        {
            switch (node.GetSlot(i))
            {
                case GreenNode child:
                    Write(text, child, depth);
                    break;
                case GreenToken token:
                    text.Append(' ', depth * 2).Append(token.Kind);
                    if (token.Text.Length > 0)
                        text.Append(' ').Append(token.Text);
                    text.Append('\n');
                    break;
            }
        }
    }
}
