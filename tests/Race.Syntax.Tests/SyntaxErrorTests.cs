using System.Runtime.CompilerServices;
using Xunit;

namespace Race.Syntax.Tests;

/// <summary>
/// The teaching syntax errors: each file of tests/errors holds one mistake, and the .txt beside it what the user
/// sees. <c>just update-errors</c> rewrites the .txt files from the current compiler, to review with git diff.
/// </summary>
public sealed class SyntaxErrorTests
{
    static readonly string ErrorsDirectory = Path.GetFullPath(Path.Combine(TestsDirectory(), "..", "errors"));

    static string TestsDirectory([CallerFilePath] string path = "") => Path.GetDirectoryName(path)!;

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
