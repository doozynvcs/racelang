using System.Text;
using Cartable.Tests;
using Xunit;

namespace Cartable.Syntax.Tests;

/// <summary>
/// The bytes that reading and formatting allocate for each byte of source. In a managed compiler time follows
/// allocation, and this count is exact: a budget catches a slower lexer, parser or formatter that a timing would lose
/// in the noise of a shared machine. The count is the test's own thread's: tests that run beside it do not change it.
/// </summary>
public sealed class AllocationTests
{
    // About 15 % above what reading and formatting the examples allocate, in the Debug build that `dotnet test` runs:
    // lower it when allocation drops, and raise it only for a reason that the commit gives.
    const double BytesPerSourceByte = 320;

    [Fact]
    public void Reading_and_formatting_the_examples_allocate_within_the_budget()
    {
        var source = string.Concat(
            Directory
                .GetDirectories(Path.Combine(Expected.RepositoryRoot, "examples"))
                .Order(StringComparer.Ordinal)
                .Select(folder => Path.Combine(folder, "main.race"))
                .Where(File.Exists)
                .Select(File.ReadAllText)
        );
        // The first run fills the tables that are built once, such as the keywords; the second one is measured.
        Assert.NotNull(Formatter.Format(SyntaxTree.Parse(source)));
        var before = GC.GetAllocatedBytesForCurrentThread();
        Formatter.Format(SyntaxTree.Parse(source));
        var perByte = (GC.GetAllocatedBytesForCurrentThread() - before) / (double)Encoding.UTF8.GetByteCount(source);
        Assert.True(
            perByte <= BytesPerSourceByte,
            $"{perByte:F1} bytes allocated per byte of source, budget {BytesPerSourceByte}"
        );
    }
}
