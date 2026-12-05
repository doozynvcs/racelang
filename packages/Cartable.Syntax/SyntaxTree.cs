using System.Collections.Immutable;

namespace Cartable.Syntax;

/// <summary>A parsed source file: its text, its tree, and the problems found in it.</summary>
public sealed class SyntaxTree
{
    SyntaxTree(string text, CompilationUnitSyntax root, ImmutableArray<Diagnostic> diagnostics)
    {
        Text = text;
        Root = root;
        Diagnostics = diagnostics;
    }

    /// <summary>The source text, exactly as it was given to <see cref="Parse"/>.</summary>
    public string Text { get; }

    /// <summary>The whole file, even when it has errors: <c>Root.ToFullString()</c> is always <see cref="Text"/>.</summary>
    public CompilationUnitSyntax Root { get; }

    /// <summary>The lexical, layout and syntax errors, in source order, at most one per place.</summary>
    public ImmutableArray<Diagnostic> Diagnostics { get; }

    /// <summary>Reads a source file: lexing, layout, then parsing (docs/architecture.md, the pipeline).</summary>
    /// <param name="text">The source, as it is in its file: LF or CRLF line endings, any content.</param>
    /// <returns>
    /// The tree of the whole text and its diagnostics. Invalid input gives diagnostics, never an exception, and the tree
    /// still holds every character of the text.
    /// </returns>
    /// <example>
    /// <code>
    /// var tree = SyntaxTree.Parse("private fn main()\n    print(1)\n");
    /// var function = (FunctionDeclarationSyntax)tree.Root.Declarations[0];
    /// Console.WriteLine(function.Name.Text); // main
    /// </code>
    /// </example>
    /// <remarks>The tree is immutable and can be read from several threads; red nodes are created on first read.</remarks>
    public static SyntaxTree Parse(string text)
    {
        var (lexed, lexerDiagnostics) = Lexer.Lex(text);
        var (tokens, layoutDiagnostics) = Layout.Apply(lexed);
        var (root, parserDiagnostics) = Parser.Parse(tokens);
        // One error per place, as in the parser: the first phase to see a mistake explains it, and what a later phase
        // finds at the same place follows from it, such as an expression missing where a bad character stands.
        var diagnostics = lexerDiagnostics
            .Concat(layoutDiagnostics)
            .Concat(parserDiagnostics)
            .OrderBy(diagnostic => diagnostic.Span.Start)
            .DistinctBy(diagnostic => diagnostic.Span.Start)
            .ToImmutableArray();
        return new(text, (CompilationUnitSyntax)SyntaxNode.CreateRed(root, null, 0), diagnostics);
    }
}
