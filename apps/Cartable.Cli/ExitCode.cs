namespace Cartable.Cli;

/// <summary>The exit codes of the <c>cartable</c> command, the same for every command.</summary>
internal static class ExitCode
{
    /// <summary>The command did what was asked.</summary>
    public const int Success = 0;

    /// <summary>The command ran and found a problem: an error in a file, or a file to format with <c>--check</c>.</summary>
    public const int Failure = 1;

    /// <summary>The command line is wrong: an unknown command or option, or a path that does not exist.</summary>
    public const int Usage = 2;

    /// <summary>A bug in cartable itself. The code of a Rust panic, which Race users meet in cargo too.</summary>
    public const int InternalError = 101;
}
