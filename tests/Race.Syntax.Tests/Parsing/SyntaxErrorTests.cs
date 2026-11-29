using System.Runtime.CompilerServices;
using Xunit;

namespace Race.Syntax.Tests;

/// <summary>
/// The teaching syntax errors: each file of tests/errors holds one mistake, and the .txt beside it what the user
/// sees. <c>just update-errors</c> rewrites the .txt files from the current compiler, to review with git diff.
/// </summary>
public sealed class SyntaxErrorTests
{
    static readonly string ErrorsDirectory = Path.Combine(RepositoryRoot(), "tests", "errors");

    // The source file's own path, so that `just update-errors` rewrites the files of the repository, not of bin/.
    static string RepositoryRoot([CallerFilePath] string path = "")
    {
        for (var dir = new DirectoryInfo(Path.GetDirectoryName(path)!); dir is not null; dir = dir.Parent)
            if (File.Exists(Path.Combine(dir.FullName, "RaceLang.slnx")))
                return dir.FullName;
        throw new InvalidOperationException($"RaceLang.slnx not found above {path}");
    }

    public static TheoryData<string> Files() =>
        new(Directory.GetFiles(ErrorsDirectory, "*.race").Select(Path.GetFileName).Order()!);

    [Theory]
    [MemberData(nameof(Files))]
    public void A_broken_file_gives_its_expected_errors(string file)
    {
        var text = File.ReadAllText(Path.Combine(ErrorsDirectory, file));
        var tree = SyntaxTree.Parse(text);
        Assert.Equal(text, tree.Root.ToFullString());
        Assert.NotEmpty(tree.Diagnostics);

        var actual = string.Join("\n", tree.Diagnostics.Select(d => DiagnosticFormatter.Format(d, text, file)));
        var expectedPath = Path.ChangeExtension(Path.Combine(ErrorsDirectory, file), ".txt");
        if (Environment.GetEnvironmentVariable("RACE_UPDATE_ERRORS") == "1")
            File.WriteAllText(expectedPath, actual);
        Assert.Equal(File.Exists(expectedPath) ? File.ReadAllText(expectedPath) : "(no .txt file)", actual);
    }
}
