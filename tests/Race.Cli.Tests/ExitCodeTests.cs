using System.Text;
using Race.Cli.Output;
using Xunit;

namespace Race.Cli.Tests;

/// <summary>The exit codes that the other tests do not reach: a bug in race, and a file that cannot be read.</summary>
public sealed class ExitCodeTests : RaceRunner
{
    // Any exception while a command runs is a bug: race says so, asks for a report, and exits with 101.
    [Fact]
    public void A_bug_in_race_exits_with_101_and_asks_for_a_report()
    {
        var file = Write("main.race", "private fn main()\n    pass\n");
        var error = new StringWriter();
        var code = RaceApp.Run(["fmt", file], Terminal.ForWriters(new BrokenWriter(), error));
        Assert.Equal(ExitCode.InternalError, code);
        Assert.Contains("error[internal-error]: race stopped on an internal error.", error.ToString());
        Assert.Contains(RaceApp.IssuesUrl, error.ToString());
        Assert.Contains("InvalidOperationException: the output is broken", error.ToString());
    }

    // Another process holds the file: race fmt reports it, changes nothing, and exits with 1.
    [Fact]
    public void A_file_that_cannot_be_read_is_reported_and_left_alone()
    {
        const string source = "private fn  main( )\n    pass\n";
        var file = Write("main.race", source);
        using (new FileStream(file, FileMode.Open, FileAccess.ReadWrite, FileShare.None))
        {
            var (code, output, error) = Race("fmt", file);
            Assert.Equal(ExitCode.Failure, code);
            Assert.StartsWith($"error[file-access]: cannot format {file}: ", error);
            Assert.Contains("1 file could not be read or written", output);
        }
        Assert.Equal(source, File.ReadAllText(file));
    }

    sealed class BrokenWriter : TextWriter
    {
        public override Encoding Encoding => Encoding.UTF8;

        public override void Write(char value) => throw new InvalidOperationException("the output is broken");
    }
}
