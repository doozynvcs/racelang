using System.Xml.Linq;

namespace Cartable.Syntax.Generator.Schema;

/// <summary>A <c>Node</c> or an <c>Abstract</c> of Syntax.xml: a node kind, or the base class of several.</summary>
internal sealed class NodeType(XElement element)
{
    public bool IsAbstract { get; } = element.Name.LocalName == "Abstract";

    // Every Node and Abstract of Syntax.xml has a Name: a missing one fails the build, as it should.
    public string Name { get; } = element.Attribute("Name")!.Value;

    public string Base { get; } = element.Attribute("Base")?.Value ?? "SyntaxNode";

    public string? Comment { get; } = element.Element("Comment")?.Value;

    public List<Field> Fields { get; } = element.Elements("Field").Select(field => new Field(field)).ToList();
}
