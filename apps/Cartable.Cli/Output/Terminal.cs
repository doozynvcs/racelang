using Spectre.Console;

namespace Cartable.Cli.Output;

/// <summary>
/// Where a command writes: <see cref="Out"/> for its results, <see cref="Error"/> for diagnostics and failures. Each
/// is a Spectre console: colored and wrapped to the window in a terminal, plain and never wrapped in a file or a pipe.
/// </summary>
internal sealed record Terminal(IAnsiConsole Out, IAnsiConsole Error)
{
    // A file or a pipe has no width: lines are not wrapped there, so that logs keep one diagnostic line per line. Lines
    // there are always aligned on the left (Theme.RightToLeft), so nothing is padded up to this width.
    const int UnlimitedWidth = int.MaxValue;

    /// <summary>The process's standard output and error. Colors follow the terminal and <c>NO_COLOR</c>.</summary>
    public static Terminal ForConsole() =>
        new(Create(Console.Out, !Console.IsOutputRedirected), Create(Console.Error, !Console.IsErrorRedirected));

    /// <summary>Plain text into two writers, as in a pipe: for tests and tools.</summary>
    public static Terminal ForWriters(TextWriter output, TextWriter error) => new(Create(output, false), Create(error, false));

    static IAnsiConsole Create(TextWriter writer, bool interactive)
    {
        var console = AnsiConsole.Create(
            new AnsiConsoleSettings
            {
                Out = new AnsiConsoleOutput(writer),
                Ansi = interactive ? AnsiSupport.Detect : AnsiSupport.No,
                ColorSystem = interactive ? ColorSystemSupport.Detect : ColorSystemSupport.NoColors,
                Interactive = interactive ? InteractionSupport.Detect : InteractionSupport.No,
                // Spectre turns colors back on when it sees a CI service (GITHUB_ACTIONS...): output that is not a
                // terminal stays plain everywhere, so that logs, files and tests read the same text.
                Enrichment = new ProfileEnrichment { UseDefaultEnrichers = false },
            }
        );
        if (!interactive)
        {
            console.Profile.Width = UnlimitedWidth;
            console.Profile.Capabilities.Unicode = false;
        }
        return console;
    }
}
