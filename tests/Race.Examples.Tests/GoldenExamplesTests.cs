using System.Diagnostics;
using System.Text.RegularExpressions;
using Race.Syntax;
using Race.Tests;
using Xunit;

namespace Race.Examples.Tests;

/// <summary>
/// Freezes the golden examples (spec, section 19): each source parses without errors, gives back its exact text and is
/// in canonical form, and each expected Rust crate compiles without warnings, passes its doctests and names the places
/// of its traces right. P3 adds the comparison of the emitted crate with <c>expected/</c>.
/// </summary>
public sealed class GoldenExamplesTests
{
    static readonly string ExamplesDirectory = Path.Combine(Expected.RepositoryRoot, "examples");

    public static TheoryData<string> Examples() =>
        new(
            Directory
                .GetDirectories(ExamplesDirectory)
                .Where(dir => File.Exists(Path.Combine(dir, "main.race")))
                .Select(dir => Path.GetFileName(dir))
                .Order()
        );

    [Fact]
    public void There_are_35_examples() => Assert.Equal(35, Examples().Count);

    [Theory]
    [MemberData(nameof(Examples))]
    public void Example_has_an_expected_crate(string name)
    {
        var expected = Path.Combine(ExamplesDirectory, name, "expected");
        Assert.True(File.Exists(Path.Combine(expected, "Cargo.toml")), $"{name}: missing expected/Cargo.toml");
        Assert.True(File.Exists(Path.Combine(expected, "src", "main.rs")), $"{name}: missing expected/src/main.rs");
    }

    // Spec 3.5: every example is in canonical form, so race fmt gives it back unchanged.
    [Theory]
    [MemberData(nameof(Examples))]
    public void Source_is_in_canonical_form(string name)
    {
        var text = File.ReadAllText(Path.Combine(ExamplesDirectory, name, "main.race"));
        Assert.Equal(text, Formatter.Format(SyntaxTree.Parse(text)));
    }

    [Theory]
    [MemberData(nameof(Examples))]
    public void Source_parses_without_errors_and_gives_back_its_text(string name)
    {
        var text = File.ReadAllText(Path.Combine(ExamplesDirectory, name, "main.race"));
        var tree = SyntaxTree.Parse(text);
        Assert.Empty(
            tree.Diagnostics.Select(diagnostic =>
                $"line {text[..diagnostic.Span.Start].Count(c => c == '\n') + 1}: {diagnostic.Code}: {diagnostic.GetMessage()}"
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

    // Spec 17, rule 43: in an expected crate, every `?` follows a place, a statement has one place, and the places are
    // the function and the line of each `try`, `fail` and `use python` of the source, in their order. Not caught: a
    // place left out where no `?` follows, at the end of a function, when another call of that line has it. An example
    // whose `try` is on an optional (its `?` has no place), or whose one statement tries on two lines, needs more here.
    [Theory]
    [MemberData(nameof(Examples))]
    public void Places_of_traces_are_those_of_the_source(string name)
    {
        var race = File.ReadAllText(Path.Combine(ExamplesDirectory, name, "main.race"));
        var files = Directory.GetFiles(Path.Combine(ExamplesDirectory, name, "expected", "src"));
        var rust = Regex.Replace(string.Concat(files.Select(File.ReadAllText)), @"(?m)^\s*//.*$", "");
        // The place of a `fail` is inside the closure that builds the error.
        const string place = """\.at\(\s*"([^"]+)",?\s*\)""";
        Assert.Empty(
            Regex
                .Matches(rust, $@".*[\w)\]](?<!{place}(\s*\}}\))?)\?[;,.)\s]")
                .Select(match => $"no place: {match.Value.Trim()}")
        );
        var statements = Regex
            .Split(rust, "[;{}]|=>")
            .Select(statement => Regex.Matches(statement, place).Select(match => match.Groups[1].Value).Distinct().ToList())
            .Where(places => places.Count > 0)
            .ToList();
        Assert.All(statements, places => Assert.Single(places));
        Assert.Equal(
            WithoutRepeats(Places(SyntaxTree.Parse(race).Root, "", "", race)),
            WithoutRepeats(statements.SelectMany(places => places))
        );
    }

    // The names that rule 43 gives to each kind of member; a lambda is in the function around it.
    [Fact]
    public void A_place_names_its_member()
    {
        var source = """
            use python numpy as np
            private fn main() ! Error
                try run(lambda x => try f(x))
            public class Dog<T> extends Pet
                public init(name: text) ! Error
                    try base.init(name)
                static init
                    try load()
                public label: text is try read()
                public age: int
                    get
                        return try stored()
                    private set(value)
                        try store(value)
                public static fn find(name: text): Dog ! Error
                    fail "no {name}"
            public extend Map<text, int>
                public fn total(): int ! Error
                    return try sum()
            public extend int[]
                public fn total(): int ! Error
                    return try sum()

            """;
        var tree = SyntaxTree.Parse(source);
        Assert.Empty(tree.Diagnostics);
        Assert.Equal(
            [
                "use numpy (main.race:1)",
                "main (main.race:3)",
                "main (main.race:3)",
                "Dog.init (main.race:6)",
                "Dog.init (main.race:8)",
                "Dog.label (main.race:9)",
                "Dog.age (main.race:12)",
                "Dog.age (main.race:14)",
                "Dog.find (main.race:16)",
                "Map.total (main.race:19)",
                "int[].total (main.race:22)",
            ],
            Places(tree.Root, "", "", source)
        );
    }

    static IEnumerable<string> Places(SyntaxNode node, string owner, string function, string text)
    {
        (owner, function) = node switch
        {
            TypeDeclarationSyntax type => ($"{type.Name.Text}.", function),
            ExtendDeclarationSyntax extend => ($"{Regex.Replace(extend.Type.ToString().Trim(), "<.*>", "")}.", function),
            FunctionDeclarationSyntax declaration => (owner, owner + declaration.Name.Text),
            InitDeclarationSyntax => (owner, $"{owner}init"),
            FieldDeclarationSyntax field => (owner, owner + field.Name.Text),
            _ => (owner, function),
        };
        var place = node switch
        {
            TryExpressionSyntax or FailExpressionSyntax => function,
            UseDeclarationSyntax { PythonKeyword: not null } use => $"use {use.Path}".Trim(),
            _ => null,
        };
        var inner = node.ChildNodes().SelectMany(child => Places(child, owner, function, text));
        return place is null
            ? inner
            : inner.Prepend($"{place} (main.race:{text[..node.Span.Start].Count(c => c == '\n') + 1})");
    }

    // Two calls of one line have the same place.
    static IEnumerable<string> WithoutRepeats(IEnumerable<string> places)
    {
        string? previous = null;
        foreach (var place in places)
        {
            if (place != previous)
                yield return place;
            previous = place;
        }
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
    [Trait("Requires", "cargo")]
    public Task Expected_crates_compile_without_warnings() => RunCargo("check", "--workspace", "--quiet");

    // RaceDoc examples are emitted as rustdoc doctests (racedoc.md, section 7). The programs that call Python have none,
    // and would turn on the feature `python` of race-std: every doctest would then need a Python library to link.
    [Fact]
    [Trait("Requires", "cargo")]
    public Task Expected_doc_examples_pass() =>
        RunCargo(
            "test",
            "--workspace",
            "--doc",
            "--quiet",
            "--exclude=pandas-best-trade",
            "--exclude=numpy-fft",
            "--exclude=matplotlib-chart"
        );

    // The crate that the expected crates with errors depend on (spec, section 17, rule 41).
    [Fact]
    [Trait("Requires", "cargo")]
    public Task Race_std_passes_its_tests() => RunCargo("test", "--package=race-std", "--tests", "--quiet");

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

        Process? started = null;
        try
        {
            started = Process.Start(start);
        }
        catch (System.ComponentModel.Win32Exception)
        {
            // No cargo on the PATH: the crates cannot be checked here; CI and the dev container have it.
        }
        if (started is null)
            Assert.Skip("cargo is not installed: install Rust with rustup (rust-toolchain.toml) to check the expected crates.");
        using var cargo = started;
        var output = cargo.StandardOutput.ReadToEndAsync(token);
        var errors = cargo.StandardError.ReadToEndAsync(token);
        await cargo.WaitForExitAsync(token);

        Assert.True(cargo.ExitCode == 0, await output + await errors);
    }
}
