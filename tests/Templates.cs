using System.Text;

namespace Race.Tests;

/// <summary>
/// Reads the ICU MessageFormat templates of the resource files (decision 0045), for the tests that compare languages:
/// the arguments a template uses and what kind each one is. Quoted text, <c>'{'</c>, and the keys of the branches of a
/// plural or a select are not arguments.
/// </summary>
static class Templates
{
    /// <summary>The kind of an argument: shown as text, a number that chooses a plural form, or a key of a select.</summary>
    public enum Kind
    {
        Text,
        Number,
        Key,
    }

    /// <summary>The arguments of a template, each once, by name.</summary>
    public static SortedDictionary<string, Kind> Arguments(string template)
    {
        var arguments = new SortedDictionary<string, Kind>(StringComparer.Ordinal);
        var i = 0;
        ReadMessage(template, ref i, arguments, nested: false);
        return arguments;
    }

    // Text and arguments, up to the `}` that closes a branch when nested, or the end.
    static void ReadMessage(string template, ref int i, SortedDictionary<string, Kind> arguments, bool nested)
    {
        while (i < template.Length)
        {
            var c = template[i];
            if (c == '\'' && i + 1 < template.Length && template[i + 1] == '\'')
                i += 2;
            else if (c == '\'' && i + 1 < template.Length && template[i + 1] is '{' or '}' or '#')
                i = template.IndexOf('\'', i + 1) is >= 0 and var close ? close + 1 : template.Length;
            else if (c == '{')
            {
                i++;
                ReadArgument(template, ref i, arguments);
            }
            else if (c == '}' && nested)
                return;
            else
                i++;
        }
    }

    // `name}`, `name, number}` or `name, plural, one {...} other {...}}`, after its `{`.
    static void ReadArgument(string template, ref int i, SortedDictionary<string, Kind> arguments)
    {
        var name = Word(template, ref i);
        Skip(template, ref i);
        if (template[i] == '}')
        {
            i++;
            arguments.TryAdd(name, Kind.Text);
            return;
        }
        i++; // ','
        var type = Word(template, ref i);
        arguments[name] = type is "plural" or "selectordinal" or "number" ? Kind.Number : Kind.Key;
        Skip(template, ref i);
        if (template[i] == ',')
            i++;
        while (true)
        {
            Skip(template, ref i);
            if (template[i] == '}')
            {
                i++;
                return;
            }
            Word(template, ref i); // a key: one, other, =0, feminine...
            Skip(template, ref i);
            i++; // '{'
            ReadMessage(template, ref i, arguments, nested: true);
            i++; // '}'
        }
    }

    static string Word(string template, ref int i)
    {
        Skip(template, ref i);
        var word = new StringBuilder();
        while (i < template.Length && !char.IsWhiteSpace(template[i]) && template[i] is not ('{' or '}' or ','))
            word.Append(template[i++]);
        return word.ToString();
    }

    static void Skip(string template, ref int i)
    {
        while (i < template.Length && char.IsWhiteSpace(template[i]))
            i++;
    }
}
