using System.Xml.Linq;

namespace Race.Syntax.Generator.Schema;

/// <summary>A <c>Node</c> or an <c>Abstract</c> of Syntax.xml: a node kind, or the base class of several.</summary>
internal sealed class NodeType(XElement element)
{
    public bool IsAbstract { get; } = element.Name.LocalName == "Abstract";

    public string Name { get; } = element.Attribute("Name")!.Value;

    public string Base { get; } = element.Attribute("Base")?.Value ?? "SyntaxNode";

    public string? Comment { get; } = element.Element("Comment")?.Value;

    public List<Field> Fields { get; } = element.Elements("Field").Select(field => new Field(field)).ToList();
}
