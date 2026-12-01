using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using Race.Tests;
using Xunit;

namespace Race.Syntax.Tests;

/// <summary>
/// A translated document, such as <c>README.fr.md</c> beside <c>README.md</c>, names the version of the English it
/// translates by the start of its SHA-256 (decision 0051): when the English changes, this test names the translation
/// left behind and the version to write once it is translated. The reference of the diagnostics is generated in every
/// language, and the background documents are not maintained: neither is read.
/// </summary>
public sealed partial class TranslatedDocumentsTests
{
    static readonly string[] Excluded = ["docs/background/", "docs/diagnostics."];

    public static TheoryData<string> Translations() =>
        new(
            Languages
                .Supported.Skip(1)
                .SelectMany(language =>
                    Directory.EnumerateFiles(Expected.RepositoryRoot, $"*.{language.Name}.md", SearchOption.AllDirectories)
                )
                .Select(path => Path.GetRelativePath(Expected.RepositoryRoot, path).Replace('\\', '/'))
                .Where(path => !path.StartsWith('.') && !path.StartsWith("artifacts/", StringComparison.Ordinal))
                .Where(path => !Excluded.Any(excluded => path.StartsWith(excluded, StringComparison.Ordinal)))
                .Order(StringComparer.Ordinal)
        );

    [Fact]
    public void The_translated_documents_are_found() => Assert.NotEmpty(Translations());

    [Theory]
    [MemberData(nameof(Translations))]
    public void Each_translation_follows_its_English(string translation)
    {
        // README.fr.md translates README.md: drop the language before ".md".
        var source = translation[..translation.LastIndexOf('.', translation.Length - ".md".Length - 1)] + ".md";
        var english = Path.Combine(Expected.RepositoryRoot, source);
        Assert.True(File.Exists(english), $"{translation} translates {source}, which does not exist.");

        var version = Convert.ToHexStringLower(
            SHA256.HashData(Encoding.UTF8.GetBytes(File.ReadAllText(english).ReplaceLineEndings("\n")))
        )[..12];
        var header = Header().Match(File.ReadAllText(Path.Combine(Expected.RepositoryRoot, translation)));
        Assert.True(
            header.Success && header.Groups["source"].Value == Path.GetFileName(source),
            $"{translation} does not say which version of {source} it translates: write near its top "
                + $"<!-- Translates {Path.GetFileName(source)} at sha256 {version} ... --> (docs/translating.md)."
        );
        Assert.True(
            header.Groups["version"].Value == version,
            $"{source} changed after {translation} was translated: translate the change, then write sha256 {version} "
                + "in its first comment (docs/translating.md)."
        );
    }

    [GeneratedRegex(@"<!-- Translates (?<source>\S+) at sha256 (?<version>[0-9a-f]{12})")]
    private static partial Regex Header();
}
