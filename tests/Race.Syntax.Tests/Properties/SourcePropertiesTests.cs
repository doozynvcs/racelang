using System.Text;
using Race.Tests;
using Xunit;

namespace Race.Syntax.Tests;

/// <summary>
/// Properties that hold for any source, checked on the golden examples, the broken files of tests/errors, and
/// variations of them made from a fixed seed, so that every run checks the same texts. Reading never throws and
/// always gives back the source; every error can be shown in every language; formatting gives a source without errors
/// that formatting leaves alone, with the same tokens and comments; and the spaces of a source do not change its
/// canonical form.
/// </summary>
public sealed class SourcePropertiesTests
{
    const int VariantsPerSource = 25;

    // The folders of tests/ whose .race files are cases: broken files, syntax trees, sources to format.
    static readonly string[] CaseFolders = ["errors", "syntax", "format"];

    // Characters and words that open, close or split the constructs of Race.
    static readonly string[] Insertions =
    [
        "(",
        ")",
        "[",
        "]",
        "{",
        "}",
        "\"",
        "'",
        "\\",
        ":",
        "=",
        "<",
        ">",
        "|",
        "!",
        "?",
        ".",
        ",",
        "#",
        "@",
        "$",
        " ",
        "\t",
        "\n",
        "\r\n",
        "    ",
        "is ",
        "if ",
        "else ",
        "xor ",
        "fn ",
        "\"\"\"",
        "//",
        "///",
        "{{",
        "é",
        "日",
        "\u202E",
    ];

    static IEnumerable<(string Name, string Text)> Sources()
    {
        var root = Expected.RepositoryRoot;
        var examples = Directory.GetFiles(Path.Combine(root, "examples"), "main.race", SearchOption.AllDirectories);
        var cases = CaseFolders.SelectMany(folder => Directory.GetFiles(Path.Combine(root, "tests", folder), "*.race"));
        return examples
            .Concat(cases)
            .Order(StringComparer.Ordinal)
            .Select(path => (Path.GetRelativePath(root, path), File.ReadAllText(path)));
    }

    public static TheoryData<string> SourceNames() => new(Sources().Select(source => source.Name));

    public static TheoryData<string> ExampleNames() =>
        new(Sources().Select(source => source.Name).Where(name => name.StartsWith("examples", StringComparison.Ordinal)));

    [Theory]
    [MemberData(nameof(SourceNames))]
    public void Any_variation_of_a_source_reads_shows_its_errors_and_formats(string name)
    {
        var (_, text) = Sources().Single(source => source.Name == name);
        var random = new Random(StableSeed(name));
        Check(text);
        for (var i = 0; i < VariantsPerSource; i++)
            Check(Mutate(text, random));
    }

    // Wider spaces between tokens, and spaces at the end of lines, give back the canonical file.
    [Theory]
    [MemberData(nameof(ExampleNames))]
    public void Spaces_do_not_change_the_canonical_form_of_an_example(string name)
    {
        var (_, text) = Sources().Single(source => source.Name == name);
        Assert.Equal(text, Formatter.Format(SyntaxTree.Parse(WidenSpaces(text))));
    }

    static void Check(string text)
    {
        var tree = SyntaxTree.Parse(text);
        Assert.Equal(text, tree.Root.ToFullString());
        foreach (var diagnostic in tree.Diagnostics)
        foreach (var language in Languages.Supported)
            Assert.NotEmpty(DiagnosticFormatter.Format(diagnostic, text, "main.race", language));

        if (Formatter.Format(tree) is not { } formatted)
            return;
        var again = SyntaxTree.Parse(formatted);
        Assert.Empty(again.Diagnostics.Select(diagnostic => $"{diagnostic.Code} at {diagnostic.Span.Start}"));
        Assert.Equal(formatted, Formatter.Format(again));
        Assert.Equal(Significant(tree), Significant(again));
        Assert.Equal(Comments(tree), Comments(again));
    }

    // The comments, doc comments aside: the formatter aligns their tags.
    static IEnumerable<string> Comments(SyntaxTree tree) =>
        tree
            .Root.DescendantTokens()
            .SelectMany(token => token.Green.LeadingTrivia.Concat(token.Green.TrailingTrivia))
            .Where(trivia => trivia.Kind == SyntaxKind.CommentTrivia)
            .Select(trivia => trivia.Text.TrimEnd());

    // The tokens the formatter keeps: all but line breaks, indentation, and the comma before a closing bracket, which
    // it adds or removes with the line breaks of a list; spec 3.5 orders the modifiers of a declaration.
    static List<(SyntaxKind Kind, string Text)> Significant(SyntaxTree tree)
    {
        var tokens = tree
            .Root.DescendantTokens()
            .Where(token => token.Text.Length > 0 && token.Kind is not (SyntaxKind.NewLineToken or SyntaxKind.IndentToken))
            .ToList();
        var kept = tokens
            .Where(
                (token, i) =>
                    !(
                        token.Kind == SyntaxKind.CommaToken
                        && i + 1 < tokens.Count
                        && tokens[i + 1].Kind
                            is SyntaxKind.CloseParenToken
                                or SyntaxKind.CloseBracketToken
                                or SyntaxKind.CloseBraceToken
                                or SyntaxKind.GreaterThanToken
                    )
            )
            .Select(token => (token.Kind, token.Text))
            .ToList();
        // A run of modifiers, sorted: `static private` and `private static` are the same declaration.
        for (var start = 0; start < kept.Count; start++)
        {
            var end = start;
            while (end < kept.Count && Modifiers.Contains(kept[end].Kind))
                end++;
            if (end - start > 1)
                kept.Sort(
                    start,
                    end - start,
                    Comparer<(SyntaxKind Kind, string Text)>.Create((a, b) => a.Kind.CompareTo(b.Kind))
                );
            start = end;
        }
        return kept;
    }

    static readonly HashSet<SyntaxKind> Modifiers =
    [
        SyntaxKind.PublicKeyword,
        SyntaxKind.PrivateKeyword,
        SyntaxKind.InternalKeyword,
        SyntaxKind.ProtectedKeyword,
        SyntaxKind.StaticKeyword,
        SyntaxKind.AbstractKeyword,
        SyntaxKind.SealedKeyword,
        SyntaxKind.VirtualKeyword,
        SyntaxKind.OverrideKeyword,
        SyntaxKind.PartialKeyword,
        SyntaxKind.ReadonlyKeyword,
        SyntaxKind.LazyKeyword,
        SyntaxKind.SharedKeyword,
        SyntaxKind.AtomicKeyword,
    ];

    // One to three edits: a cut, an insertion, or a copy of a piece of the text elsewhere.
    static string Mutate(string text, Random random)
    {
        var builder = new StringBuilder(text);
        for (var edits = random.Next(1, 4); edits > 0; edits--)
        {
            var at = random.Next(builder.Length + 1);
            switch (random.Next(3))
            {
                case 0 when builder.Length > 0:
                    var start = Math.Min(at, builder.Length - 1);
                    builder.Remove(start, Math.Min(random.Next(1, 9), builder.Length - start));
                    break;
                case 1:
                    builder.Insert(at, Insertions[random.Next(Insertions.Length)]);
                    break;
                default:
                    var from = random.Next(builder.Length + 1);
                    var piece = builder.ToString(from, Math.Min(random.Next(1, 30), builder.Length - from));
                    builder.Insert(at, piece);
                    break;
            }
        }
        return builder.ToString();
    }

    static string WidenSpaces(string text)
    {
        var builder = new StringBuilder();
        var end = 0;
        foreach (var token in SyntaxTree.Parse(text).Root.DescendantTokens().Where(token => token.Text.Length > 0))
        {
            builder.Append(Widen(text[end..token.Span.Start])).Append(token.Text);
            end = token.Span.End;
        }
        return builder.Append(Widen(text[end..])).ToString();
    }

    // A space more inside a line, or at the end of a line; comments keep the spaces before them.
    static string Widen(string gap) =>
        gap.Length == 0 || gap.Contains("//", StringComparison.Ordinal) ? gap
        : gap.Contains('\n') ? " " + gap
        : gap + " ";

    // string.GetHashCode changes with every process: the seed must not.
    static int StableSeed(string name) => name.Aggregate(17, (hash, c) => unchecked(hash * 31 + c));
}
