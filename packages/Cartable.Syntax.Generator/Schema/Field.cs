using System.Xml.Linq;

namespace Cartable.Syntax.Generator.Schema;

/// <summary>
/// A <c>Field</c> of Syntax.xml. Type is "Token" or a node name. List is null, "plain" or "separated" (whose odd
/// children are the separators). Kinds lists the token kinds a token field accepts.
/// </summary>
internal sealed class Field(XElement element)
{
    // Every Field of Syntax.xml has a Name and a Type: a missing one fails the build, as it should.
    public string Name { get; } = element.Attribute("Name")!.Value;

    public string Type { get; } = element.Attribute("Type")!.Value;

    public bool Optional { get; } = element.Attribute("Optional")?.Value == "true";

    public string? List { get; } = element.Attribute("List")?.Value;

    public string[] Kinds { get; } =
        (element.Attribute("Kinds")?.Value ?? "").Split([' '], StringSplitOptions.RemoveEmptyEntries);

    public bool IsToken => Type == "Token";
}
