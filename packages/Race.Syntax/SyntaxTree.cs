using System.Collections.Immutable;

namespace Race.Syntax;

/// <summary>A parsed source file: its text, its tree, and the problems found in it.</summary>
public sealed class SyntaxTree
{
    SyntaxTree(string text, CompilationUnitSyntax root, ImmutableArray<Diagnostic> diagnostics)
    {
        Text = text;
        Root = root;
        Diagnostics = diagnostics;
    }

    public string Text { get; }

    /// <summary>The whole file, even when it has errors: <c>Root.ToFullString()</c> is always <see cref="Text"/>.</summary>
    public CompilationUnitSyntax Root { get; }

    /// <summary>The lexical, layout and syntax errors, in source order.</summary>
    public ImmutableArray<Diagnostic> Diagnostics { get; }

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
