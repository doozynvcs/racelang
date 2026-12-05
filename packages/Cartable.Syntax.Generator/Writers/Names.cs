using System.Text.RegularExpressions;
using Cartable.Syntax.Generator.Schema;
using CSharpFacts = Microsoft.CodeAnalysis.CSharp.SyntaxFacts;
using CSharpKind = Microsoft.CodeAnalysis.CSharp.SyntaxKind;

namespace Cartable.Syntax.Generator.Writers;

/// <summary>The C# names and documentation text that the generated code gives the types and fields of the schema.</summary>
internal static class Names
{
    public static string ClassName(string name) => name == "SyntaxNode" ? name : name + "Syntax";

    // A field's name as a factory parameter, escaped when it is a C# keyword: `@default`.
    public static string ParameterName(Field field)
    {
        var name = char.ToLowerInvariant(field.Name[0]) + field.Name.Substring(1);
        return CSharpFacts.GetKeywordKind(name) == CSharpKind.None ? name : "@" + name;
    }

    // The documentation of a field's property, from its type, its token kinds, and whether it is optional or a list.
    public static string FieldDoc(Field field)
    {
        var what = Words(field.Name);
        var absent = field.Optional ? ", or null when it is absent" : "";
        var node = $"<see cref=\"{ClassName(field.Type)}\"/>";
        return (field.IsToken, field.List) switch
        {
            (true, null) => $"The {Regex.Replace(what, " token$", "")} token{Kinds(field)}{absent}.",
            (true, _) => $"The {what}: tokens in source order, empty when there are none.",
            (false, "plain") => $"The {what}: {node} nodes in source order, empty when there are none.",
            (false, "separated") =>
                $"The {what}: {node} nodes in source order, between their separators; empty when there are none.",
            _ => $"The {what}: a {node}{absent}.",
        };
    }

    static string Kinds(Field field) =>
        field.Kinds.Length == 0
            ? ""
            : ", " + string.Join(" or ", field.Kinds.Select(kind => $"<see cref=\"SyntaxKind.{kind}\"/>"));

    // `GenericParameters` reads "generic parameters".
    static string Words(string name) => Regex.Replace(name, "(?<=[a-z0-9])(?=[A-Z])", " ").ToLowerInvariant();

    // Comments are plain text with `code` spans.
    public static string DocText(string comment)
    {
        var text = Regex.Replace(comment.Trim(), @"\s+", " ").Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;");
        return Regex.Replace(text, "`([^`]*)`", "<c>$1</c>");
    }
}
