using System.Diagnostics;
using Race.Syntax;
using Xunit;

namespace Race.Examples.Tests;

/// <summary>
/// Freezes the P0 golden examples: each one has a source in canonical form and an expected Rust crate that compiles.
/// P1 adds parsing and formatting checks, P3 compares the emitted crate with <c>expected/</c>.
/// </summary>
public sealed class GoldenExamplesTests
{
    static readonly string ExamplesDirectory = FindExamplesDirectory();

    public static TheoryData<string> Examples() =>
        new(
            Directory
                .GetDirectories(ExamplesDirectory)
                .Where(dir => File.Exists(Path.Combine(dir, "main.race")))
                .Select(dir => Path.GetFileName(dir))
                .Order()
        );

    [Fact]
    public void There_are_thirty_examples() => Assert.Equal(30, Examples().Count);

    [Theory]
    [MemberData(nameof(Examples))]
    public void Example_has_an_expected_crate(string name)
    {
        var expected = Path.Combine(ExamplesDirectory, name, "expected");
        Assert.True(File.Exists(Path.Combine(expected, "Cargo.toml")), $"{name}: missing expected/Cargo.toml");
        Assert.True(File.Exists(Path.Combine(expected, "src", "main.rs")), $"{name}: missing expected/src/main.rs");
    }

    // The checks race fmt (P1) will enforce, until it exists: spec section 3.5.
    [Theory]
    [MemberData(nameof(Examples))]
    public void Source_is_in_canonical_form(string name)
    {
        var text = File.ReadAllText(Path.Combine(ExamplesDirectory, name, "main.race"));
        var problems = new List<string>();
        if (text.Contains('\r'))
            problems.Add("CRLF line endings");
        if (!text.EndsWith('\n') || text.EndsWith("\n\n"))
            problems.Add("the file must end with exactly one line break");

        var lines = text.Split('\n');
        for (var i = 0; i < lines.Length; i++)
        {
            var line = lines[i];
            var indentation = line[..(line.Length - line.TrimStart().Length)];
            if (indentation.Contains('\t'))
                problems.Add($"line {i + 1}: tab in indentation");
            else if (indentation.Length % 4 != 0)
                problems.Add($"line {i + 1}: indentation is not a multiple of 4 spaces");
            if (line.Length > 0 && char.IsWhiteSpace(line[^1]))
                problems.Add($"line {i + 1}: trailing whitespace");
            if (i > 0 && i < lines.Length - 1 && line.Length == 0 && lines[i - 1].Length == 0)
                problems.Add($"line {i + 1}: two blank lines in a row");
        }

        Assert.Empty(problems);
    }

    [Theory]
    [MemberData(nameof(Examples))]
    public void Source_parses_without_errors_and_gives_back_its_text(string name)
    {
        var text = File.ReadAllText(Path.Combine(ExamplesDirectory, name, "main.race"));
        var tree = SyntaxTree.Parse(text);
        Assert.Empty(
            tree.Diagnostics.Select(diagnostic =>
                $"line {text[..diagnostic.Span.Start].Count(c => c == '\n') + 1}: {diagnostic.Code}: {diagnostic.Message}"
            )
        );
        Assert.Equal(text, tree.Root.ToFullString());
        ReadEveryProperty(tree.Root);
    }

    // Every doc comment of the examples reads, and every one of their examples has its code.
    [Theory]
    [MemberData(nameof(Examples))]
    public void Doc_comments_read_with_the_code_of_their_examples(string name)
    {
        var root = SyntaxTree.Parse(File.ReadAllText(Path.Combine(ExamplesDirectory, name, "main.race"))).Root;
        var docs = Members(root).Select(DocComment.Of).Append(DocComment.OfModule(root)).OfType<DocComment>();
        Assert.All(docs.SelectMany(doc => doc.Tags), tag => Assert.True(tag.Example is null or { Code: not null }));
    }

    // Example 12 uses every RaceDoc feature (racedoc.md).
    [Fact]
    public void Example_12_doc_comments_read_into_their_parts()
    {
        var root = SyntaxTree.Parse(File.ReadAllText(Path.Combine(ExamplesDirectory, "12-inventory", "main.race"))).Root;

        var module = DocComment.OfModule(root)!;
        Assert.Equal("Product catalog and stock management for the shop.", module.Summary);
        Assert.Equal(["Inventory", "Inventory.add", "Inventory.take", "StockError"], module.Links.Select(link => link.Target));
        Assert.Equal(
            ["setup", "", "ignore(\"sketch: `...` stands for your own code\")"],
            module.Tags.Select(tag => string.Join(" ", tag.Example!.Options))
        );
        Assert.Equal("Stock value: 99.80", module.Tags[1].Example!.Output);

        var take = DocComment.Of(Members(root).OfType<FunctionDeclarationSyntax>().Single(f => f.Name.Text == "take"))!;
        Assert.Equal(
            ["param name", "param quantity", "returns ", "fails NotFound", "fails OutOfStock"],
            take.Tags.Where(tag => tag.Example is null).Select(tag => $"{tag.Name} {tag.Argument}")
        );
        Assert.Equal(
            ["", "", "fails(OutOfStock)", "no_run"],
            take.Tags.Where(tag => tag.Example is not null).Select(tag => string.Join(" ", tag.Example!.Options))
        );
        Assert.Equal("If fewer than `quantity` units are in stock. The stock is left unchanged.", take.Tags[4].Text);
    }

    static IEnumerable<MemberSyntax> Members(SyntaxNode node) =>
        node.ChildNodes().SelectMany(child => child is MemberSyntax member ? Members(child).Prepend(member) : Members(child));

    // Reading every property of every node checks that each child has the type Syntax.xml gives it: a wrong one
    // fails its cast.
    static void ReadEveryProperty(SyntaxNode node)
    {
        foreach (var property in node.GetType().GetProperties())
            if (property.GetValue(node) is System.Collections.IEnumerable children and not string)
                foreach (var _ in children) { }
        foreach (var child in node.ChildNodes())
            ReadEveryProperty(child);
    }

    [Fact]
    public Task Expected_crates_compile_without_warnings() => RunCargo("check", "--workspace", "--quiet");

    // RaceDoc examples are emitted as rustdoc doctests (racedoc.md, section 7).
    [Fact]
    public Task Expected_doc_examples_pass() => RunCargo("test", "--workspace", "--doc", "--quiet");

    static async Task RunCargo(params string[] arguments)
    {
        var token = TestContext.Current.CancellationToken;
        var start = new ProcessStartInfo("cargo")
        {
            WorkingDirectory = ExamplesDirectory,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
        };
        foreach (var argument in arguments)
            start.ArgumentList.Add(argument);
        start.Environment["RUSTFLAGS"] = "-D warnings";

        using var cargo = Process.Start(start) ?? throw new InvalidOperationException("cannot start cargo");
        var output = cargo.StandardOutput.ReadToEndAsync(token);
        var errors = cargo.StandardError.ReadToEndAsync(token);
        await cargo.WaitForExitAsync(token);

        Assert.True(cargo.ExitCode == 0, await output + await errors);
    }

    static string FindExamplesDirectory()
    {
        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir is not null; dir = dir.Parent)
        {
            if (File.Exists(Path.Combine(dir.FullName, "RaceLang.slnx")))
                return Path.Combine(dir.FullName, "examples");
        }
        throw new InvalidOperationException($"RaceLang.slnx not found above {AppContext.BaseDirectory}");
    }
}
