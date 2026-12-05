using System.CommandLine;
using System.CommandLine.Invocation;
using System.Reflection;

namespace Cartable.Cli.Output;

/// <summary><c>cartable --version</c>: the version, then the configuration and the commit of the build.</summary>
internal sealed class VersionView(Terminal terminal) : SynchronousCommandLineAction
{
    /// <summary><c>0.1.0-alpha.1 (release, 1a2b3c4)</c>; a build outside git has no commit.</summary>
    public static string Version { get; } =
        Describe(
            typeof(VersionView).Assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion
                ?? "0.0.0"
        );

    public override int Invoke(ParseResult parseResult)
    {
        terminal.Out.WriteParts(("cartable ", Theme.Strong), (Version, Theme.Plain));
        return ExitCode.Success;
    }

    // Directory.Build.targets writes the configuration after a `+`, then the SDK adds the commit after a dot:
    // `0.1.0-alpha.1+debug.1a2b3c4d...`.
    static string Describe(string informational)
    {
        if (informational.Split('+', 2) is not [var version, var metadata])
            return informational;
        var details = metadata.Split('.', 2) is [var configuration, var commit]
            ? $"{configuration}, {commit[..Math.Min(7, commit.Length)]}"
            : metadata;
        return $"{version} ({details})";
    }
}
