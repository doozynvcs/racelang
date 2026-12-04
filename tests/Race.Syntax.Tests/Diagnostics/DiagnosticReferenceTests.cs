using System.Globalization;
using System.Text;
using Race.Tests;
using Xunit;

namespace Race.Syntax.Tests;

/// <summary>
/// Writes the reference of the diagnostics, docs/diagnostics.md, from the catalog and its English explanations
/// (decision 0042), and checks that the document of the repository is up to date: change the catalog, then run
/// <c>just update-expected</c>. <c>race explain</c> shows the same explanations in every language.
/// </summary>
public sealed class DiagnosticReferenceTests
{
    const int Width = 120;

    // The words of the document; the rest comes from the catalog and Explanations.resx.
    static readonly Labels Words = new(
        "Diagnostics",
        "Every error and warning of Race has a name that never changes, such as `declare-with-is`, which the output "
            + "shows, `error[declare-with-is]`, and a code of four hexadecimal digits that files it, such as `4501`: "
            + "category, subcategory and number (decision 0042). `race explain` takes either and shows the explanation "
            + "in your language; links to this page use the name. A planned entry belongs to a later phase: Race does "
            + "not report it yet. A category without entries keeps its digit for its phase.",
        ["Category", "Name", "Phase", "Entries"],
        "Code",
        "Severity",
        "Status",
        "error",
        "warning",
        "implemented",
        "planned",
        "removed in",
        "Wrong:",
        "Right:"
    );

    [Fact]
    public void The_reference_of_the_diagnostics_is_up_to_date() =>
        Expected.Match(Path.Combine("docs", "diagnostics.md"), Write(CultureInfo.GetCultureInfo("en"), Words));

    static string Write(CultureInfo culture, Labels words)
    {
        var text = new StringBuilder();
        text.Append(CultureInfo.InvariantCulture, $"# {words.Title}\n\n");
        text.Append(
            "<!-- Written by tests/Race.Syntax.Tests/Diagnostics/DiagnosticReferenceTests.cs from DiagnosticCatalog and "
                + "Resources/Explanations.resx: change those, then run `just update-expected`. -->\n\n"
        );
        Paragraph(text, words.Introduction);
        text.Append(CultureInfo.InvariantCulture, $"| {string.Join(" | ", words.Columns)} |\n");
        text.Append(CultureInfo.InvariantCulture, $"|{string.Concat(words.Columns.Select(_ => "---|"))}\n");
        foreach (var category in DiagnosticCatalog.Categories)
        {
            var count = DiagnosticCatalog.All.Count(entry => entry.Category == category);
            text.Append(
                CultureInfo.InvariantCulture,
                $"| `{category.Code}` | {category.Name(culture)} | {category.Phase} | {count} |\n"
            );
        }

        // The entries are in the order of their codes, so their categories and subcategories are too.
        foreach (var category in DiagnosticCatalog.All.GroupBy(entry => entry.Category))
        {
            text.Append(CultureInfo.InvariantCulture, $"\n## {category.Key.Code} {category.Key.Name(culture)}\n");
            foreach (var subcategory in category.GroupBy(entry => entry.Subcategory))
            {
                text.Append(CultureInfo.InvariantCulture, $"\n### {subcategory.Key.Code} {subcategory.Key.Name(culture)}\n");
                foreach (var entry in subcategory)
                    WriteEntry(text, entry, culture, words);
            }
        }
        return text.ToString();
    }

    static void WriteEntry(StringBuilder text, DiagnosticDescriptor entry, CultureInfo culture, Labels words)
    {
        var severity = entry.Severity == DiagnosticSeverity.Error ? words.Error : words.Warning;
        var status = entry.Status switch
        {
            DiagnosticStatus.Implemented => words.Implemented,
            DiagnosticStatus.Planned => words.Planned,
            _ => $"{words.RemovedIn} {entry.RemovedIn}",
        };
        // The heading is the slug alone, so that links to it survive a new code.
        text.Append(CultureInfo.InvariantCulture, $"\n#### `{entry.Slug}`\n\n");
        text.Append(
            CultureInfo.InvariantCulture,
            $"{words.CodeTitle}: `{entry.Code}`. {words.SeverityTitle}: {severity}. "
                + $"{words.StatusTitle}: {status} ({entry.Phase}).\n\n"
        );
        Paragraph(text, entry.Explain(culture));
        var language = entry.Category.Slug == "command-line" ? "sh" : "race";
        foreach (var (title, code) in new[] { (words.Wrong, entry.Wrong), (words.Right, entry.Right) })
            if (code is not null)
                text.Append(CultureInfo.InvariantCulture, $"{title}\n\n```{language}\n{code}\n```\n\n");
        text.Length--; // one blank line between entries, from the next heading
    }

    // A paragraph wrapped at the width of the documents, then a blank line.
    static void Paragraph(StringBuilder text, string paragraph)
    {
        var line = new StringBuilder();
        foreach (var word in paragraph.Split(' '))
        {
            if (line.Length > 0 && line.Length + 1 + word.Length > Width)
            {
                text.Append(line).Append('\n');
                line.Clear();
            }
            line.Append(line.Length > 0 ? " " : "").Append(word);
        }
        text.Append(line).Append("\n\n");
    }

    sealed record Labels(
        string Title,
        string Introduction,
        string[] Columns,
        string CodeTitle,
        string SeverityTitle,
        string StatusTitle,
        string Error,
        string Warning,
        string Implemented,
        string Planned,
        string RemovedIn,
        string Wrong,
        string Right
    );
}
