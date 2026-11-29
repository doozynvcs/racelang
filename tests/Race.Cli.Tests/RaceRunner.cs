using Race.Cli;
using Race.Cli.Output;

namespace Race.Cli.Tests;

/// <summary>Runs the race command in the test process, in a temporary folder, with plain output as in a pipe.</summary>
public abstract class RaceRunner : IDisposable
{
    protected readonly string Folder = Directory.CreateTempSubdirectory("race-cli-").FullName;

    public void Dispose()
    {
        Directory.Delete(Folder, recursive: true);
        GC.SuppressFinalize(this);
    }

    protected static (int Code, string Output, string Error) Race(params string[] args)
    {
        var (output, error) = (new StringWriter(), new StringWriter());
        var code = RaceApp.Run(args, Terminal.ForWriters(output, error));
        // The console ends its lines the way of the system: compare them as LF.
        return (code, output.ToString().ReplaceLineEndings("\n"), error.ToString().ReplaceLineEndings("\n"));
    }

    protected string Write(string name, string text)
    {
        var path = Path.Combine(Folder, name);
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllText(path, text);
        return path;
    }
}
