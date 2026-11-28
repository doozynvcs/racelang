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
    public void Source_lexes_without_errors_and_gives_back_its_text(string name)
    {
        var text = File.ReadAllText(Path.Combine(ExamplesDirectory, name, "main.race"));
        var (lexed, lexerDiagnostics) = Lexer.Lex(text);
        var (tokens, layoutDiagnostics) = Layout.Apply(lexed);
        Assert.Empty(lexerDiagnostics);
        Assert.Empty(layoutDiagnostics);
        Assert.Equal(text, string.Concat(tokens.Select(token => token.ToFullString())));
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
