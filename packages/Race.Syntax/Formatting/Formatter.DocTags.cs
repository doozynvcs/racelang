using Race.Syntax.Green;

namespace Race.Syntax;

// The alignment of RaceDoc tags.
public sealed partial class Formatter
{
    // racedoc.md, section 3: the texts of consecutive tags line up, two spaces after the longest tag. `@param` and
    // `@returns` line up together; the other tags with their own kind. Lines inside code fences are left as they are.
    static List<string> AlignTags(List<GreenTrivia> run)
    {
        var prefix = run[0].Text[..3];
        var bodies = run.Select(trivia => trivia.Text.Length > 3 && trivia.Text[3] == ' ' ? trivia.Text[4..] : trivia.Text[3..])
            .ToList();
        var heads = new (string Key, string Head, string Text)?[bodies.Count];
        var inFence = false;
        for (var i = 0; i < bodies.Count; i++)
        {
            var body = bodies[i];
            if (body.TrimStart().StartsWith("```", StringComparison.Ordinal))
                inFence = !inFence;
            else if (!inFence && body.StartsWith('@') && !body.StartsWith("@example", StringComparison.Ordinal))
            {
                var parts = body.Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
                var name = parts[0];
                var rest = parts.Length > 1 ? parts[1].Trim() : "";
                if (name is "@param" or "@fails" or "@see" && rest.Length > 0)
                {
                    var argument = rest.Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
                    name += " " + argument[0];
                    rest = argument.Length > 1 ? argument[1].Trim() : "";
                }
                heads[i] = (parts[0] == "@returns" ? "@param" : parts[0], name, rest);
            }
        }

        var lines = new List<string>();
        for (var i = 0; i < bodies.Count; i++)
        {
            if (heads[i] is not { } head)
            {
                lines.Add(bodies[i].Length == 0 ? prefix : $"{prefix} {bodies[i]}");
                continue;
            }
            // The group: the consecutive tag lines with the same key around this one.
            var (start, end) = (i, i);
            while (start > 0 && heads[start - 1]?.Key == head.Key)
                start--;
            while (end < bodies.Count - 1 && heads[end + 1]?.Key == head.Key)
                end++;
            // Every line of the group is a tag line: the loops above stop at the first that is not.
            var column = Enumerable.Range(start, end - start + 1).Max(j => heads[j]!.Value.Head.Length) + 2;
            lines.Add(head.Text.Length == 0 ? $"{prefix} {head.Head}" : $"{prefix} {head.Head.PadRight(column)}{head.Text}");
        }
        return lines;
    }
}
