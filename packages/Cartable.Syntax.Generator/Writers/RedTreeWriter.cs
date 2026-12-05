using System.Text;
using Cartable.Syntax.Generator.Schema;
using static Cartable.Syntax.Generator.Writers.Names;

namespace Cartable.Syntax.Generator.Writers;

/// <summary>Writes the red classes, one per node with a property per field, and <c>SyntaxNode.CreateRed</c>.</summary>
internal static class RedTreeWriter
{
    public static void Write(StringBuilder code, List<NodeType> types)
    {
        var abstracts = types.Where(type => type.IsAbstract).ToDictionary(type => type.Name);
        foreach (var type in types)
            WriteClass(code, type, InheritedFields(type, abstracts));
        WriteCreateRed(code, types.Where(type => !type.IsAbstract).ToList());
    }

    static void WriteClass(StringBuilder code, NodeType type, HashSet<string> inherited)
    {
        var name = ClassName(type.Name);
        code.AppendLine();
        if (type.Comment is not null)
            code.AppendLine($"/// <summary>{DocText(type.Comment)}</summary>");
        code.AppendLine($"public {(type.IsAbstract ? "abstract" : "sealed")} partial class {name} : {ClassName(type.Base)}");
        code.AppendLine("{");
        code.AppendLine(
            $"    {(type.IsAbstract ? "private protected" : "internal")} {name}(GreenNode green, SyntaxNode? parent, int position)"
        );
        code.AppendLine("        : base(green, parent, position) { }");
        for (var slot = 0; slot < type.Fields.Count; slot++)
        {
            var field = type.Fields[slot];
            code.AppendLine();
            code.AppendLine($"    /// <summary>{FieldDoc(field)}</summary>");
            if (type.IsAbstract)
                code.AppendLine($"    public abstract {PropertyType(field)} {field.Name} {{ get; }}");
            else
            {
                var modifier = inherited.Contains(field.Name) ? "override " : "";
                code.AppendLine($"    public {modifier}{PropertyType(field)} {field.Name} => {Accessor(field, slot)};");
                // The index of the child in the green node, for the code that walks green nodes, such as the formatter.
                code.AppendLine($"    internal const int {field.Name}Slot = {slot};");
            }
        }
        code.AppendLine("}");
    }

    static void WriteCreateRed(StringBuilder code, List<NodeType> nodes)
    {
        code.AppendLine();
        code.AppendLine("public abstract partial class SyntaxNode");
        code.AppendLine("{");
        code.AppendLine("    internal static SyntaxNode CreateRed(GreenNode green, SyntaxNode? parent, int position) =>");
        code.AppendLine("        green.Kind switch");
        code.AppendLine("        {");
        code.AppendLine("            SyntaxKind.List => new SyntaxListNode(green, parent, position),");
        foreach (var node in nodes)
            code.AppendLine($"            SyntaxKind.{node.Name} => new {ClassName(node.Name)}(green, parent, position),");
        code.AppendLine("            _ => throw new InvalidOperationException($\"{green.Kind} is not a node kind.\"),");
        code.AppendLine("        };");
        code.AppendLine("}");
    }

    // The fields an abstract base declares, which a node overrides.
    static HashSet<string> InheritedFields(NodeType type, Dictionary<string, NodeType> abstracts)
    {
        var names = new HashSet<string>();
        var baseName = type.Base;
        while (abstracts.TryGetValue(baseName, out var parent))
        {
            names.UnionWith(parent.Fields.Select(field => field.Name));
            baseName = parent.Base;
        }
        return names;
    }

    static string PropertyType(Field field) =>
        (field.IsToken, field.List) switch
        {
            (true, null) => field.Optional ? "SyntaxToken?" : "SyntaxToken",
            (true, _) => "SyntaxTokenList",
            (false, "plain") => $"SyntaxList<{ClassName(field.Type)}>",
            (false, "separated") => $"SeparatedSyntaxList<{ClassName(field.Type)}>",
            _ => field.Optional ? $"{ClassName(field.Type)}?" : ClassName(field.Type),
        };

    static string Accessor(Field field, int slot) =>
        (field.IsToken, field.List) switch
        {
            (true, null) => field.Optional ? $"GetOptionalToken({slot})" : $"GetToken({slot})",
            (true, _) => $"GetTokenList({slot})",
            (false, "plain") => $"GetList<{ClassName(field.Type)}>({slot})",
            (false, "separated") => $"GetSeparatedList<{ClassName(field.Type)}>({slot})",
            // A required child is never null: the green factory of the node takes it as a non-nullable parameter.
            _ => $"GetNode<{ClassName(field.Type)}>({slot}){(field.Optional ? "" : "!")}",
        };
}
