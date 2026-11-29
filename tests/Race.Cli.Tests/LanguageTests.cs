using System.Collections;
using System.Globalization;
using System.Text.RegularExpressions;
using Race.Cli.Localization;
using Race.Cli.Output;
using Race.Syntax;
using Race.Tests;
using Spectre.Console;
using Xunit;

namespace Race.Cli.Tests;

/// <summary>The languages of the race command (decision 0038): English and French, chosen by the system or --lang.</summary>
public sealed partial class LanguageTests : RaceRunner
{
    static readonly CultureInfo French = CultureInfo.GetCultureInfo("fr-FR");

    [Fact]
    public void The_language_of_the_system_is_the_default()
    {
        var (code, output, _) = RaceOn(French, "--help");
        Assert.Equal(ExitCode.Success, code);
        Assert.Contains("Commandes :", output);
        Assert.Contains("Codes de sortie :", output);
    }

    [Fact]
    public void Lang_chooses_the_language_whatever_the_system()
    {
        Assert.Contains("Commandes :", RaceOn(TestCulture.English, "--lang", "fr", "--help").Output);
        Assert.Contains("Commands:", RaceOn(French, "--lang=en", "--help").Output);
        Assert.Contains("Commands:", RaceOn(CultureInfo.GetCultureInfo("de-DE"), "--help").Output); // no German: English
    }

    [Fact]
    public void Errors_and_counts_follow_the_language()
    {
        Write("a.race", "private fn main\n    x: int = 1\n");
        Write("b.race", "private fn main\n    pass\n");
        Write("c.race", "private fn main\n    pass\n");
        var (code, output, error) = RaceOn(French, "fmt", Folder);
        Assert.Equal(ExitCode.Failure, code);
        Assert.StartsWith("erreur[declare-with-is] : Race déclare un nom avec `is`, pas `=`", error);
        Assert.Matches(@"^erreur : 1 fichier laissé tel quel car il a des erreurs, 2 déjà formatés \(\d+,\d\d s\)\n$", output);
    }

    [Fact]
    public void A_language_Race_does_not_speak_is_a_usage_error()
    {
        var (code, _, error) = Race("--lang", "de", "fmt");
        Assert.Equal(ExitCode.Usage, code);
        Assert.StartsWith(
            $"error[unknown-language]: 'de' is not a language of Race: choose en, fr.  {DiagnosticCatalog.UnknownLanguage.Code}\n",
            error
        );
    }

    [Fact]
    public void Race_with_only_a_language_shows_the_help_in_that_language()
    {
        var (code, output, error) = Race("--lang", "fr");
        Assert.Equal(ExitCode.Usage, code);
        Assert.Empty(output);
        Assert.Contains("Commandes :", error);
    }

    // --lang has done its work before the command line is parsed: it combines with options that stand alone.
    [Fact]
    public void Lang_combines_with_version()
    {
        var (code, output, _) = RaceOn(French, "--lang", "en", "--version");
        Assert.Equal(ExitCode.Success, code);
        Assert.StartsWith("race ", output);
    }

    [Fact]
    public void Run_gives_the_language_back()
    {
        Race("--lang", "fr", "--version");
        Assert.Equal("en", CultureInfo.CurrentUICulture.Name);
    }

    public static TheoryData<string> Translations() => new(Languages.Supported.Skip(1).Select(language => language.Name));

    [Theory]
    [MemberData(nameof(Translations))]
    public void A_translation_has_every_text_with_the_same_holes(string language)
    {
        var english = Texts(CultureInfo.InvariantCulture);
        var translation = Texts(CultureInfo.GetCultureInfo(language));
        Assert.Equal(Enum.GetNames<UiText>().Order(), english.Keys.Order());
        Assert.Equal(english.Keys.Order(), translation.Keys.Order());
        Assert.All(english, entry => Assert.Equal(Holes(entry.Value), Holes(translation[entry.Key])));
    }

    // A language written from right to left aligns its text on the right of a terminal; code stays on the left.
    [Fact]
    public void Right_to_left_languages_align_text_on_the_right()
    {
        var writer = new StringWriter();
        var console = AnsiConsole.Create(
            new AnsiConsoleSettings
            {
                Out = new AnsiConsoleOutput(writer),
                Ansi = AnsiSupport.No,
                ColorSystem = ColorSystemSupport.NoColors,
                Interactive = InteractionSupport.Yes,
                // As Terminal does: a CI service must not turn this console into a non-interactive one.
                Enrichment = new ProfileEnrichment { UseDefaultEnrichers = false },
            }
        );
        console.Profile.Width = 20;
        var ui = CultureInfo.CurrentUICulture;
        CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo("ar");
        try
        {
            console.WriteParts(("text", Theme.Plain));
            console.WriteCode(("code", Theme.Plain));
        }
        finally
        {
            CultureInfo.CurrentUICulture = ui;
        }
        Assert.Equal(
            ["                text", "code"],
            writer.ToString().ReplaceLineEndings("\n").TrimEnd('\n').Split('\n').Select(line => line.TrimEnd())
        );
    }

    static Dictionary<string, string> Texts(CultureInfo culture) =>
        Ui
            .Resources.GetResourceSet(culture, createIfNotExists: true, tryParents: false)!
            .Cast<DictionaryEntry>()
            .ToDictionary(entry => (string)entry.Key, entry => (string)entry.Value!);

    static string[] Holes(string template) => [.. Hole().Matches(template).Select(match => match.Value).Distinct().Order()];

    [GeneratedRegex(@"\{[A-Za-z][A-Za-z0-9]*\}")]
    private static partial Regex Hole();
}
