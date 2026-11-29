using System.CommandLine;
using System.CommandLine.Invocation;
using System.Reflection;

namespace Race.Cli.Output;

/// <summary><c>race --version</c>: the version, and the commit it was built from when the build knows it.</summary>
public sealed class VersionView(Terminal terminal) : SynchronousCommandLineAction
{
    /// <summary><c>0.1.0-dev</c>, or <c>0.1.0-dev (1a2b3c4)</c> when the build records its commit.</summary>
    public static string Version { get; } =
        Describe(
            typeof(VersionView).Assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion
                ?? "0.0.0"
        );

    public override int Invoke(ParseResult parseResult)
    {
        terminal.Out.WriteParts(("race ", Theme.Strong), (Version, Theme.Plain));
        return ExitCode.Success;
    }

    // The SDK writes the commit after a `+`: `0.1.0-dev+1a2b3c4d...`.
    static string Describe(string informational) =>
        informational.Split('+', 2) is [var version, var commit]
            ? $"{version} ({commit[..Math.Min(7, commit.Length)]})"
            : informational;
}
