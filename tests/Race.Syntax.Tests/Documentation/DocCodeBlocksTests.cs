using System.Text.RegularExpressions;
using Race.Tests;
using Xunit;

namespace Race.Syntax.Tests;

/// <summary>
/// Every <c>```race</c> block of the documentation reads without errors, as a file or else as the body of a function:
/// an example that the language no longer accepts fails here. Code that is wrong on purpose, or a sketch, is in a
/// <c>```text</c> block. The decision records keep the syntax of their day and the reference of the diagnostics shows
/// wrong code on purpose: neither is read.
/// </summary>
public sealed partial class DocCodeBlocksTests
{
    static readonly string[] Excluded = ["docs/decisions/", "docs/background/", "docs/diagnostics"];

    public static TheoryData<string> Documents() =>
        new(
            Directory
                .EnumerateFiles(Expected.RepositoryRoot, "*.md", SearchOption.AllDirectories)
                .Select(path => Path.GetRelativePath(Expected.RepositoryRoot, path).Replace('\\', '/'))
                .Where(path => !path.StartsWith('.') && !path.Contains("/bin/", StringComparison.Ordinal))
                .Where(path =>
                    !path.Contains("/obj/", StringComparison.Ordinal)
                    && !path.StartsWith("artifacts/", StringComparison.Ordinal)
                )
                .Where(path => !Excluded.Any(excluded => path.StartsWith(excluded, StringComparison.Ordinal)))
                .Where(path =>
                    File.ReadAllText(Path.Combine(Expected.RepositoryRoot, path)).Contains("```race", StringComparison.Ordinal)
                )
                .Order(StringComparer.Ordinal)
        );

    [Theory]
    [MemberData(nameof(Documents))]
    public void Every_race_block_reads_without_errors(string document)
    {
        var text = File.ReadAllText(Path.Combine(Expected.RepositoryRoot, document)).ReplaceLineEndings("\n");
        var failures = Block()
            .Matches(text)
            .Where(block => !Reads(block.Groups["code"].Value))
            .Select(block =>
                $"{document}:{text[..block.Index].Count(c => c == '\n') + 1}: "
                + SyntaxTree.Parse(block.Groups["code"].Value).Diagnostics[0].GetMessage()
            );
        Assert.Empty(failures);
    }

    // As a file, or as the body of a function: the spec shows statements alone.
    static bool Reads(string code) =>
        SyntaxTree.Parse(code).Diagnostics.IsEmpty
        || SyntaxTree
            .Parse(
                "private fn main()\n"
                    + string.Concat(code.Split('\n').Select(line => line.Length == 0 ? "\n" : $"    {line}\n"))
            )
            .Diagnostics.IsEmpty;

    [GeneratedRegex(@"^(?<indent>[ ]*)```race[ ]*\n(?<code>(?:.*\n)*?)\k<indent>```[ ]*$", RegexOptions.Multiline)]
    private static partial Regex Block();
}
