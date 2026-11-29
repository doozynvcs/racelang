using Race.Cli.Output;
using Xunit;

namespace Race.Cli.Tests;

public sealed class CommandLineTests : RaceRunner
{
    [Fact]
    public void Help_lists_the_commands_and_the_exit_codes()
    {
        var (code, output, _) = Race("--help");
        Assert.Equal(ExitCode.Success, code);
        Assert.StartsWith($"race {VersionView.Version}: The Race compiler", output);
        Assert.Contains("Commands:", output);
        Assert.Matches(@"\n  fmt +Formats \.race files", output);
        Assert.Contains("-h, --help", output);
        Assert.Contains("Exit codes:", output);
    }

    [Fact]
    public void A_command_has_its_own_help()
    {
        var (code, output, _) = Race("fmt", "--help");
        Assert.Equal(ExitCode.Success, code);
        Assert.Contains("race fmt [<paths>...] [options]", output);
        Assert.Contains("--check", output);
        Assert.Contains("-h, --help", output);
    }

    [Fact]
    public void Version_starts_with_the_version_of_the_build()
    {
        var (code, output, _) = Race("--version");
        Assert.Equal(ExitCode.Success, code);
        Assert.StartsWith("race 0.1.0-dev", output);
    }

    [Fact]
    public void Race_alone_shows_the_help_as_a_usage_error()
    {
        var (code, output, error) = Race();
        Assert.Equal(ExitCode.Usage, code);
        Assert.Empty(output);
        Assert.Contains("Commands:", error);
    }

    [Fact]
    public void An_unknown_command_is_a_usage_error()
    {
        var (code, _, error) = Race("build");
        Assert.Equal(ExitCode.Usage, code);
        Assert.StartsWith("error: 'build' is not a race command.\n", error);
        Assert.Contains("Run race --help to see what it accepts.", error);
    }
}
