using System.Globalization;
using System.Runtime.CompilerServices;
using Xunit;

namespace Race.Syntax.Tests;

/// <summary>
/// The teaching syntax errors: each file of tests/errors holds one kind of mistake, and the .txt beside it what the
/// user sees, in English; the .fr.txt holds the same in French (decision 0038). <c>just update-errors</c> rewrites
/// both from the current compiler, to review with git diff.
/// </summary>
public sealed class SyntaxErrorTests
{
    static readonly string ErrorsDirectory = Path.Combine(RepositoryRoot(), "tests", "errors");

    // The repository above the test binaries, so that `just update-errors` rewrites its files. Not the source file's
    // path: a CI build maps it to /_/ (ContinuousIntegrationBuild).
    static string RepositoryRoot()
    {
        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir is not null; dir = dir.Parent)
            if (File.Exists(Path.Combine(dir.FullName, "RaceLang.slnx")))
                return dir.FullName;
        throw new InvalidOperationException($"RaceLang.slnx not found above {AppContext.BaseDirectory}");
    }

    public static TheoryData<string, string> Files()
    {
        var data = new TheoryData<string, string>();
        foreach (var file in Directory.GetFiles(ErrorsDirectory, "*.race").Select(Path.GetFileName).Order())
        foreach (var language in Languages.Supported)
            data.Add(file!, language.Name);
        return data;
    }

    [Theory]
    [MemberData(nameof(Files))]
    public void A_broken_file_gives_its_expected_errors(string file, string language)
    {
        var text = File.ReadAllText(Path.Combine(ErrorsDirectory, file));
        var tree = SyntaxTree.Parse(text);
        Assert.Equal(text, tree.Root.ToFullString());
        Assert.NotEmpty(tree.Diagnostics);

        var culture = CultureInfo.GetCultureInfo(language);
        var actual = string.Join("\n", tree.Diagnostics.Select(d => DiagnosticFormatter.Format(d, text, file, culture)));
        var expectedPath = Path.Combine(
            ErrorsDirectory,
            Path.ChangeExtension(file, language == "en" ? ".txt" : $".{language}.txt")
        );
        if (Environment.GetEnvironmentVariable("RACE_UPDATE_ERRORS") == "1")
            File.WriteAllText(expectedPath, actual);
        Assert.Equal(File.Exists(expectedPath) ? File.ReadAllText(expectedPath) : "(no expected file)", actual);
    }
}
