using System.Globalization;
using System.Text;
using System.Xml.Linq;
using Race.Tests;
using Xunit;

namespace Race.Syntax.Tests;

/// <summary>
/// Writes docs/translations.md, how much of each resource file each language Race ships translates (decisions 0045,
/// 0047), from the files themselves; <c>just update-expected</c> rewrites it.
/// </summary>
public sealed class TranslationStatusTests
{
    static readonly string[] Folders = ["packages", "apps"];

    [Fact]
    public void The_status_of_the_translations_is_up_to_date()
    {
        var root = Expected.RepositoryRoot;
        var sources = Folders
            .SelectMany(folder => Directory.EnumerateFiles(Path.Combine(root, folder), "*.resx", SearchOption.AllDirectories))
            .Where(path => !Path.GetFileNameWithoutExtension(path).Contains('.', StringComparison.Ordinal))
            .Where(path =>
                !path.Contains($"{Path.DirectorySeparatorChar}bin{Path.DirectorySeparatorChar}", StringComparison.Ordinal)
            )
            .Select(path => Path.GetRelativePath(root, path).Replace('\\', '/'))
            .Order(StringComparer.Ordinal)
            .ToList();
        var languages = Languages.Supported.Select(language => language.Name).ToList();

        var text = new StringBuilder();
        text.Append("# Translations\n\n");
        text.Append(
            "<!-- Written by tests/Race.Syntax.Tests/Localization/TranslationStatusTests.cs from the resource files: "
                + "run `just update-expected`. -->\n\n"
        );
        text.Append(
            "How many texts of each resource file each language Race ships translates; English is the source. A language in\n"
                + "progress stays in Crowdin, which shows how far it is (decision 0047). [translating.md](translating.md)\n"
                + "explains how to translate Race.\n\n"
        );
        text.Append(CultureInfo.InvariantCulture, $"| File | {string.Join(" | ", languages)} |\n");
        text.Append(CultureInfo.InvariantCulture, $"|---|{string.Concat(languages.Select(_ => "---:|"))}\n");
        foreach (var source in sources)
        {
            var english = Keys(Path.Combine(root, source));
            var counts = languages.Select(language =>
            {
                var path = Path.Combine(root, source[..^".resx".Length] + $".{language}.resx");
                var translated =
                    language == languages[0] ? english
                    : File.Exists(path) ? Keys(path)
                    : [];
                return $"{translated.Intersect(english).Count()}/{english.Count}";
            });
            text.Append(CultureInfo.InvariantCulture, $"| `{source}` | {string.Join(" | ", counts)} |\n");
        }
        Expected.Match(Path.Combine("docs", "translations.md"), text.ToString());
    }

    static HashSet<string> Keys(string path) =>
        [.. XDocument.Load(path).Root!.Elements("data").Select(data => (string)data.Attribute("name")!)];
}
