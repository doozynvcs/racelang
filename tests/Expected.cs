using Xunit;

namespace Cartable.Tests;

/// <summary>
/// Compares a text that a test produced with the file of the repository that holds its expected value, such as the
/// errors of <c>tests/errors</c>. With <c>CARTABLE_UPDATE_EXPECTED=1</c> (<c>just update-expected</c>), each file is
/// rewritten from the current output instead, to review with <c>git diff</c>.
/// </summary>
static class Expected
{
    /// <summary>
    /// The repository above the test binaries, so that an update rewrites the files of the clone being tested. Not the
    /// path of the source file: a CI build maps it to <c>/_/</c> (ContinuousIntegrationBuild).
    /// </summary>
    public static readonly string RepositoryRoot = FindRepositoryRoot();

    /// <summary>Whether this run rewrites the expected outputs, as <c>just update-expected</c> does.</summary>
    public static bool Updating { get; } = Environment.GetEnvironmentVariable("CARTABLE_UPDATE_EXPECTED") == "1";

    /// <summary>Asserts that <paramref name="actual"/> is the content of <paramref name="path"/>, relative to the repository.</summary>
    public static void Match(string path, string actual)
    {
        var file = Path.Combine(RepositoryRoot, path);
        if (Updating)
        {
            // A path in the repository always has a folder.
            Directory.CreateDirectory(Path.GetDirectoryName(file)!);
            File.WriteAllText(file, actual);
        }
        Assert.Equal(File.Exists(file) ? File.ReadAllText(file) : $"(no expected file {path})", actual);
    }

    static string FindRepositoryRoot()
    {
        for (var folder = new DirectoryInfo(AppContext.BaseDirectory); folder is not null; folder = folder.Parent)
            if (File.Exists(Path.Combine(folder.FullName, "RaceLang.slnx")))
                return folder.FullName;
        throw new InvalidOperationException($"RaceLang.slnx not found above {AppContext.BaseDirectory}");
    }
}
