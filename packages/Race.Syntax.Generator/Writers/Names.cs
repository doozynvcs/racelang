using System.Text.RegularExpressions;
using Race.Syntax.Generator.Schema;
using CSharpFacts = Microsoft.CodeAnalysis.CSharp.SyntaxFacts;
using CSharpKind = Microsoft.CodeAnalysis.CSharp.SyntaxKind;

namespace Race.Syntax.Generator.Writers;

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

    // Comments are plain text with `code` spans.
    public static string DocText(string comment)
    {
        var text = Regex.Replace(comment.Trim(), @"\s+", " ").Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;");
        return Regex.Replace(text, "`([^`]*)`", "<c>$1</c>");
    }
}
