using Race.Syntax;
using Xunit;

namespace Race.Cli.Tests;

public sealed class FmtCommandTests : RaceRunner
{
    [Fact]
    public void Fmt_rewrites_a_file_in_place_then_check_passes()
    {
        var file = Write("main.race", "private fn  main\n  print( 1 )\n");
        var (code, output, _) = Race("fmt", Folder);
        Assert.Equal(ExitCode.Success, code);
        Assert.Equal("private fn main\n    print(1)\n", File.ReadAllText(file));
        Assert.Equal([file], Directory.GetFiles(Folder)); // the temporary file of the rewrite is gone
        Assert.Contains("formatted      " + file, output);
        Assert.Contains("Formatted 1 file", output);

        (code, output, _) = Race("fmt", "--check", Folder);
        Assert.Equal(ExitCode.Success, code);
        Assert.Contains("ok: 1 file already formatted", output);
    }

    [Fact]
    public void Check_reports_a_file_that_is_not_formatted_and_changes_nothing()
    {
        var file = Write("main.race", "private fn  main\n    pass\n");
        var (code, output, _) = Race("fmt", "--check", file);
        Assert.Equal(ExitCode.Failure, code);
        Assert.Contains("not formatted  " + file, output);
        Assert.Contains("Run race fmt to format it.", output);
        Assert.Equal("private fn  main\n    pass\n", File.ReadAllText(file));
    }

    // The command line prints exactly the layout that tests/errors freezes.
    [Fact]
    public void A_file_with_errors_prints_them_and_is_left_alone()
    {
        const string source = "private fn main\n    x: int = 1\n";
        var file = Write("main.race", source);
        var (code, output, error) = Race("fmt", file);
        Assert.Equal(ExitCode.Failure, code);
        var diagnostic = Assert.Single(SyntaxTree.Parse(source).Diagnostics);
        Assert.Equal("declare-with-is", diagnostic.Code);
        Assert.Equal(DiagnosticFormatter.Format(diagnostic, source, file) + "\n", error);
        Assert.Contains("1 file with errors left unchanged", output);
        Assert.Equal(source, File.ReadAllText(file));
    }

    [Fact]
    public void Hidden_folders_are_skipped()
    {
        var generated = Write(Path.Combine(".race", "obj", "gen.race"), "broken(\n");
        var (code, output, _) = Race("fmt", Folder);
        Assert.Equal(ExitCode.Success, code);
        Assert.Contains("No .race file to format.", output);
        Assert.Equal("broken(\n", File.ReadAllText(generated));
    }

    [Theory]
    [InlineData("fmt", "--fix")]
    [InlineData("fmt", "no-such-folder")]
    public void Wrong_arguments_are_usage_errors(params string[] args)
    {
        var (code, _, error) = Race(args);
        Assert.Equal(ExitCode.Usage, code);
        Assert.StartsWith("error: ", error);
        Assert.Contains("Run race fmt --help to see what it accepts.", error);
    }

    // A file named on the command line is read, and maybe rewritten, as Race: anything else is refused.
    [Fact]
    public void A_file_that_is_not_a_race_file_is_refused()
    {
        var notes = Write("notes.txt", "// not Race\n");
        var (code, _, error) = Race("fmt", notes);
        Assert.Equal(ExitCode.Usage, code);
        Assert.StartsWith($"error: {notes}: not a .race file.", error);
        Assert.Equal("// not Race\n", File.ReadAllText(notes));
    }
}
