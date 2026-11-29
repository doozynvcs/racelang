using System.Globalization;
using System.Text;
using Race.Tests;
using Xunit;

namespace Race.Syntax.Tests;

/// <summary>
/// Writes the reference of the diagnostics, docs/diagnostics.md and its translations, from the catalog and its
/// explanations (decision 0042), and checks that the documents of the repository are up to date: change the catalog,
/// then run <c>just update-expected</c>.
/// </summary>
public sealed class DiagnosticReferenceTests
{
    const int Width = 120;

    // The words of the document in each language; the rest comes from the catalog and Explanations.resx.
    static readonly Dictionary<string, Labels> Words = new()
    {
        ["en"] = new(
            "Diagnostics",
            "Every error and warning of Race has a stable code, `RACECCSSEEE`: two digits of category, two of subcategory "
                + "and three of element (decision 0042). A code never changes and is never given to another diagnostic, "
                + "and `race explain <code>` shows its explanation in your language. A planned entry belongs to a later "
                + "phase: Race does not report it yet. A category without entries keeps its number for its phase.",
            ["Category", "Name", "Phase", "Entries"],
            "Severity",
            "Status",
            "error",
            "warning",
            "implemented",
            "planned",
            "removed in",
            "Wrong:",
            "Right:"
        ),
        ["fr"] = new(
            "Diagnostics",
            "Chaque erreur et chaque avertissement de Race a un code stable, `RACECCSSEEE` : deux chiffres de catégorie, "
                + "deux de sous-catégorie et trois d'élément (décision 0042). Un code ne change jamais et n'est jamais donné "
                + "à un autre diagnostic, et `race explain <code>` affiche son explication dans votre langue. Une entrée "
                + "prévue appartient à une phase suivante : Race ne la signale pas encore. Une catégorie sans entrée garde "
                + "son numéro pour sa phase.",
            ["Catégorie", "Nom", "Phase", "Entrées"],
            "Gravité",
            "Statut",
            "erreur",
            "avertissement",
            "implémenté",
            "prévu",
            "retiré en",
            "Faux :",
            "Juste :"
        ),
    };

    public static TheoryData<string> Cultures() => new(Languages.Supported.Select(language => language.Name));

    [Theory]
    [MemberData(nameof(Cultures))]
    public void The_reference_of_the_diagnostics_is_up_to_date(string language)
    {
        var name = language == "en" ? "diagnostics.md" : $"diagnostics.{language}.md";
        Expected.Match(Path.Combine("docs", name), Write(CultureInfo.GetCultureInfo(language), Words[language]));
    }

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
            var count = DiagnosticCatalog.All.Count(entry => entry.Category == category.Number);
            text.Append(
                CultureInfo.InvariantCulture,
                $"| `RACE{category.Number}` | {category.Name(culture)} | {category.Phase} | {count} |\n"
            );
        }

        foreach (var category in DiagnosticCatalog.Categories.Where(category => category.Subcategories.Length > 0))
        {
            text.Append(CultureInfo.InvariantCulture, $"\n## RACE{category.Number} {category.Name(culture)}\n");
            foreach (var subcategory in category.Subcategories)
            {
                text.Append(
                    CultureInfo.InvariantCulture,
                    $"\n### RACE{subcategory} {DiagnosticCategory.NameOf(subcategory, culture)}\n"
                );
                foreach (var entry in DiagnosticCatalog.All.Where(entry => entry.Subcategory == subcategory))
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
        text.Append(CultureInfo.InvariantCulture, $"\n#### {entry.Code} `{entry.Slug}`\n\n");
        text.Append(
            CultureInfo.InvariantCulture,
            $"{words.SeverityTitle}{words.Colon}{severity}. {words.StatusTitle}{words.Colon}{status} ({entry.Phase}).\n\n"
        );
        Paragraph(text, entry.Explain(culture));
        var language = entry.Category == "01" ? "sh" : "race";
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
        string SeverityTitle,
        string StatusTitle,
        string Error,
        string Warning,
        string Implemented,
        string Planned,
        string RemovedIn,
        string Wrong,
        string Right
    )
    {
        // French puts a space before a colon, as its `Wrong` label shows.
        public string Colon => Wrong.EndsWith(" :", StringComparison.Ordinal) ? " : " : ": ";
    }
}
