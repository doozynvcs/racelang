using System.Collections.Frozen;
using System.Text.RegularExpressions;
using Cartable.Syntax.Green;
using static Cartable.Syntax.SyntaxKind;

namespace Cartable.Syntax;

/// <summary>Reads the doc comment trivia of a token into a <see cref="DocComment"/> (racedoc.md).</summary>
internal static partial class DocCommentParser
{
    // A comment line without its `///` or `//!` and the space after it, and where that text starts in the source.
    internal readonly record struct Line(string Text, int Start, TextSpan Comment);

    // Options without arguments (racedoc.md, section 4.2). An option with arguments, `name(...)`, is read as one even
    // when its name is unknown, so that P2 can report it.
    static readonly FrozenSet<string> BareOptions = ["setup", "no_run", "panics", "bad", "good"];

    // The run of `///` lines just above a token: a blank line or another comment between them and the token detaches
    // them.
    public static List<Line> ItemLines(SyntaxToken token)
    {
        var lines = new List<Line>();
        var blank = true;
        foreach (var (trivia, start) in LeadingTrivia(token))
        {
            switch (trivia.Kind)
            {
                case DocCommentTrivia:
                    lines.Add(ToLine(trivia, start));
                    blank = false;
                    break;
                case EndOfLineTrivia:
                    if (blank)
                        lines.Clear();
                    blank = true;
                    break;
                case WhitespaceTrivia:
                    break;
                default:
                    lines.Clear();
                    blank = false;
                    break;
            }
        }
        return lines;
    }

    public static List<Line> ModuleLines(SyntaxToken token) =>
        [
            .. LeadingTrivia(token)
                .Where(trivia => trivia.Trivia.Kind == ModuleDocCommentTrivia)
                .Select(trivia => ToLine(trivia.Trivia, trivia.Start)),
        ];

    public static DocComment? Parse(List<Line> lines)
    {
        if (lines.Count == 0)
            return null;

        var body = new List<Line>();
        var tags = new List<(Line Head, List<Line> Body)>();
        var links = new List<DocLink>();
        var inFence = false;
        foreach (var line in lines)
        {
            var text = line.Text.TrimStart();
            var fence = text.StartsWith("```", StringComparison.Ordinal);
            if (!inFence && text.StartsWith('@'))
                tags.Add((line, []));
            else if (tags.Count == 0)
                body.Add(line);
            else
                tags[^1].Body.Add(line);
            if (!inFence && !fence)
                links.AddRange(Links(line));
            if (fence)
                inFence = !inFence;
        }

        // The summary is the first paragraph; the description, what follows it up to the first tag.
        var first = body.FindIndex(line => !IsBlank(line));
        var summaryEnd =
            first < 0 ? body.Count
            : body.FindIndex(first, IsBlank) is >= 0 and var blank ? blank
            : body.Count;
        var summary = Join(body.Skip(Math.Max(first, 0)).Take(summaryEnd - Math.Max(first, 0)));
        var description = Join(body.Skip(summaryEnd));

        var span = new TextSpan(lines[0].Comment.Start, lines[^1].Comment.End - lines[0].Comment.Start);
        return new DocComment(summary, description, [.. tags.Select(tag => ParseTag(tag.Head, tag.Body))], [.. links], span);
    }

    static DocTag ParseTag(Line head, List<Line> rest)
    {
        var text = head.Text.TrimStart();
        var match = TagHead().Match(text);
        var name = match.Groups[1].Value;
        var after = match.Groups[2].Value;
        var span = new TextSpan(head.Start + head.Text.Length - text.Length, name.Length + 1);
        if (name == "example")
        {
            var (example, title) = ParseExample(after, rest, span);
            return new DocTag(name, null, title, span, example);
        }

        string? argument = null;
        if (name is "param" or "fails" or "see" && Word().Match(after) is { Success: true } word)
        {
            argument = word.Groups[1].Value;
            after = after[word.Length..];
        }
        // A tag's text runs on the next lines up to a blank line or the next tag (racedoc.md, section 2).
        var continuation = rest.TakeWhile(line => !IsBlank(line)).Select(line => line.Text.Trim());
        return new DocTag(name, argument, string.Join("\n", continuation.Prepend(after.Trim())).Trim(), span, null);
    }

    // `@example [options] [title]`, then a ```race (or bare ```) fence, then an optional ```output fence.
    static (DocExample Example, string Title) ParseExample(string head, List<Line> rest, TextSpan tagSpan)
    {
        var options = new List<string>();
        while (
            ExampleOption().Match(head) is { Success: true } option
            && (option.Groups[2].Success || BareOptions.Contains(option.Groups[1].Value))
        )
        {
            options.Add(option.Value.Trim());
            head = head[option.Length..];
        }

        var index = 0;
        var code = Fence(rest, ref index, language => language is "" or "race");
        var output = Fence(rest, ref index, language => language == "output");
        var codeSpan = code is [var firstLine, ..]
            ? new TextSpan(firstLine.Start, code[^1].Start + code[^1].Text.Length - firstLine.Start)
            : tagSpan;
        var example = new DocExample(
            [.. options],
            head.Trim(),
            code is null ? null : string.Join("\n", code.Select(line => line.Text)),
            codeSpan,
            output is null ? null : string.Join("\n", output.Select(line => line.Text))
        );
        return (example, head.Trim());
    }

    // The content of the next fence whose language fits, from `index` on, or null; `index` moves past it.
    static List<Line>? Fence(List<Line> lines, ref int index, Func<string, bool> fits)
    {
        for (var i = index; i < lines.Count; i++)
        {
            var text = lines[i].Text.Trim();
            if (!text.StartsWith("```", StringComparison.Ordinal))
                continue;
            if (!fits(text[3..].Trim()))
                return null;
            var content = new List<Line>();
            for (i++; i < lines.Count && lines[i].Text.Trim() != "```"; i++)
                content.Add(lines[i]);
            index = i + 1;
            return content;
        }
        return null;
    }

    // Links outside `code` spans: text in backticks is never a link (racedoc.md, section 5).
    static IEnumerable<DocLink> Links(Line line)
    {
        var code = CodeSpan().Matches(line.Text);
        foreach (Match link in Link().Matches(line.Text))
        {
            if (code.Any(span => link.Index > span.Index && link.Index < span.Index + span.Length))
                continue;
            var label = link.Groups[1].Value;
            var target = link.Groups[2].Success ? link.Groups[2].Value : label;
            yield return new DocLink(label, target, new TextSpan(line.Start + link.Index, link.Length));
        }
    }

    static IEnumerable<(GreenTrivia Trivia, int Start)> LeadingTrivia(SyntaxToken token)
    {
        var start = token.Position;
        foreach (var trivia in token.Green.LeadingTrivia)
        {
            yield return (trivia, start);
            start += trivia.Text.Length;
        }
    }

    // `/// text`: the prefix, then one optional space, are not part of the text.
    static Line ToLine(GreenTrivia trivia, int start)
    {
        var prefix = trivia.Text.Length > 3 && trivia.Text[3] == ' ' ? 4 : 3;
        return new Line(trivia.Text[prefix..], start + prefix, new TextSpan(start, trivia.Text.Length));
    }

    static bool IsBlank(Line line) => string.IsNullOrWhiteSpace(line.Text);

    static string Join(IEnumerable<Line> lines) => string.Join("\n", lines.Select(line => line.Text)).Trim();

    [GeneratedRegex(@"^@(\w+)\s*(.*)$")]
    private static partial Regex TagHead();

    [GeneratedRegex(@"^\s*(\S+)")]
    private static partial Regex Word();

    [GeneratedRegex(@"^\s*([a-z_]+)(\([^)]*\))?(?=\s|$)")]
    private static partial Regex ExampleOption();

    [GeneratedRegex(@"\[([^\[\]]+)\](?:\(([^()\s]+)\))?")]
    private static partial Regex Link();

    [GeneratedRegex("`[^`]*`")]
    private static partial Regex CodeSpan();
}
