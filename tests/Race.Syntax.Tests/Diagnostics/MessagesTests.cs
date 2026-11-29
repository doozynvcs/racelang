using System.Collections;
using System.Globalization;
using System.Resources;
using System.Text.RegularExpressions;
using Xunit;

namespace Race.Syntax.Tests;

/// <summary>The message catalog (decision 0038): every message exists in every language, with the same holes.</summary>
public sealed partial class MessagesTests
{
    static Dictionary<string, string> Templates(CultureInfo culture) =>
        Messages
            .Resources.GetResourceSet(culture, createIfNotExists: true, tryParents: false)!
            .Cast<DictionaryEntry>()
            .ToDictionary(entry => (string)entry.Key, entry => (string)entry.Value!);

    [Fact]
    public void English_has_a_template_for_every_message_and_nothing_else() =>
        Assert.Equal(Enum.GetNames<MessageId>().Order(), Templates(CultureInfo.InvariantCulture).Keys.Order());

    public static TheoryData<string> Translations() => new(Languages.Supported.Skip(1).Select(language => language.Name));

    [Theory]
    [MemberData(nameof(Translations))]
    public void A_translation_has_every_message_with_the_same_holes(string language)
    {
        var english = Templates(CultureInfo.InvariantCulture);
        var translation = Templates(CultureInfo.GetCultureInfo(language));
        Assert.Equal(english.Keys.Order(), translation.Keys.Order());
        Assert.All(english, entry => Assert.Equal(Holes(entry.Value), Holes(translation[entry.Key])));
    }

    [Fact]
    public void Every_supported_language_has_a_translation() =>
        Assert.All(Languages.Supported.Skip(1), language =>
            Assert.NotNull(Messages.Resources.GetResourceSet(language, createIfNotExists: true, tryParents: false))
        );

    [Fact]
    public void A_message_is_written_in_the_language_asked_for_with_its_phrases()
    {
        var diagnostic = Assert.Single(SyntaxTree.Parse("private fn main\n    for x\n        pass\n").Diagnostics);
        Assert.Equal("Expected `in`, found the end of the line.", diagnostic.GetMessage(CultureInfo.GetCultureInfo("en")));
        Assert.Equal("Attendu : `in`, trouvé : la fin de la ligne.", diagnostic.GetMessage(CultureInfo.GetCultureInfo("fr")));
        Assert.Equal(
            diagnostic.GetMessage(CultureInfo.GetCultureInfo("en")),
            diagnostic.GetMessage(CultureInfo.GetCultureInfo("de"))
        );
    }

    [Fact]
    public void Fill_replaces_only_the_holes_of_its_arguments_in_one_pass()
    {
        Assert.Equal("`{x}` and {{ and {y}", Languages.Fill("`{a}` and {{ and {y}", ("a", "{x}")));
        Assert.Equal("{b} then 2", Languages.Fill("{a} then {b}", ("a", "{b}"), ("b", "2")));
    }

    [Theory]
    [InlineData("en", 0, false)]
    [InlineData("en", 1, true)]
    [InlineData("en", 2, false)]
    [InlineData("fr", 0, true)]
    [InlineData("fr", 1, true)]
    [InlineData("fr", 2, false)]
    public void Singular_follows_the_language(string language, int count, bool singular) =>
        Assert.Equal(singular, Languages.IsSingular(count, CultureInfo.GetCultureInfo(language)));

    static string[] Holes(string template) => [.. Hole().Matches(template).Select(match => match.Value).Distinct().Order()];

    [GeneratedRegex(@"\{[A-Za-z][A-Za-z0-9]*\}")]
    private static partial Regex Hole();
}
