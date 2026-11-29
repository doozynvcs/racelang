using Race.Cli;
using Xunit;

namespace Race.Cli.Tests;

public sealed class FmtCommandTests : IDisposable
{
    readonly string folder = Directory.CreateTempSubdirectory("race-fmt-").FullName;

    public void Dispose() => Directory.Delete(folder, recursive: true);

    (int Code, string Output, string Error) Race(params string[] args)
    {
        var (output, error) = (new StringWriter(), new StringWriter());
        var code = Commands.Run(args, output, error);
        return (code, output.ToString(), error.ToString());
    }

    string Write(string name, string text)
    {
        var path = Path.Combine(folder, name);
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllText(path, text);
        return path;
    }

    [Fact]
    public void Fmt_rewrites_a_file_in_place_then_check_passes()
    {
        var file = Write("main.race", "private fn  main\n  print( 1 )\n");
        Assert.Equal(0, Race("fmt", folder).Code);
        Assert.Equal("private fn main\n    print(1)\n", File.ReadAllText(file));
        Assert.Equal((0, ""), (Race("fmt", "--check", folder).Code, Race("fmt", "--check", folder).Output));
    }

    [Fact]
    public void Check_reports_a_file_that_is_not_formatted_and_changes_nothing()
    {
        var file = Write("main.race", "private fn  main\n    pass\n");
        var (code, output, _) = Race("fmt", "--check", file);
        Assert.Equal(1, code);
        Assert.Contains("not formatted", output);
        Assert.Equal("private fn  main\n    pass\n", File.ReadAllText(file));
    }

    [Fact]
    public void A_file_with_errors_prints_them_and_is_left_alone()
    {
        var file = Write("main.race", "private fn main\n    def x = 1\n");
        var (code, _, error) = Race("fmt", file);
        Assert.Equal(1, code);
        Assert.Contains("error[def-with-equals]", error);
        Assert.Equal("private fn main\n    def x = 1\n", File.ReadAllText(file));
    }

    [Fact]
    public void Hidden_folders_are_skipped()
    {
        var generated = Write(Path.Combine(".race", "obj", "gen.race"), "broken(\n");
        Assert.Equal(0, Race("fmt", folder).Code);
        Assert.Equal("broken(\n", File.ReadAllText(generated));
    }

    [Theory]
    [InlineData]
    [InlineData("build")]
    [InlineData("fmt", "--fix")]
    [InlineData("fmt", "no-such-folder")]
    public void Wrong_arguments_print_the_usage(params string[] args) => Assert.Equal(2, Race(args).Code);
}
