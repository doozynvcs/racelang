using System.Text;
using Cartable.Syntax.Generator.Schema;
using static Cartable.Syntax.Generator.Writers.Names;

namespace Cartable.Syntax.Generator.Writers;

/// <summary>Writes <c>GreenFactory</c>: one method per node, which the parser calls to build the green tree.</summary>
internal static class GreenFactoryWriter
{
    public static void Write(StringBuilder code, List<NodeType> nodes)
    {
        code.AppendLine();
        code.AppendLine("internal static partial class GreenFactory");
        code.AppendLine("{");
        foreach (var node in nodes)
        {
            var parameters = node.Fields.Select(field => $"{ParameterType(field)} {ParameterName(field)}");
            code.AppendLine($"    public static GreenNode {node.Name}({string.Join(", ", parameters)})");
            code.AppendLine("    {");
            foreach (var field in node.Fields)
                if (Assertion(field) is { } assertion)
                    code.AppendLine($"        Debug.Assert({assertion});");
            var slots = string.Join(", ", node.Fields.Select(ParameterName));
            code.AppendLine($"        return new GreenNode(SyntaxKind.{node.Name}, [{slots}]);");
            code.AppendLine("    }");
            code.AppendLine();
        }
        code.AppendLine("}");
    }

    // An empty list is null.
    static string ParameterType(Field field) =>
        field.List is not null ? "GreenNode?"
        : field.IsToken ? (field.Optional ? "GreenToken?" : "GreenToken")
        : field.Optional ? "GreenNode?"
        : "GreenNode";

    // The parser builds the tree: catch a token of the wrong kind, or a list that is not one, where it is built.
    static string? Assertion(Field field)
    {
        var name = ParameterName(field);
        if (field.List is not null)
            return $"{name} is null or {{ Kind: SyntaxKind.List }}";
        if (field.Kinds.Length == 0)
            return null;
        var kinds = string.Join(" or ", field.Kinds.Select(kind => $"SyntaxKind.{kind}"));
        return field.Optional ? $"{name} is null || {name}.Kind is {kinds}" : $"{name}.Kind is {kinds}";
    }
}
