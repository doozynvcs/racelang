using System.Collections.Immutable;
using Race.Syntax.Green;
using Xunit;
using static Race.Syntax.SyntaxKind;

namespace Race.Syntax.Tests;

public sealed class LayoutTests
{
    // Every test also checks that the added tokens leave the source unchanged.
    static (ImmutableArray<GreenToken> Tokens, ImmutableArray<Diagnostic> Diagnostics) Apply(string source)
    {
        var (lexed, lexerDiagnostics) = Lexer.Lex(source);
        var (tokens, diagnostics) = Layout.Apply(lexed);
        Assert.Equal(source, string.Concat(tokens.Select(token => token.ToFullString())));
        return (tokens, [.. lexerDiagnostics, .. diagnostics]);
    }

    static SyntaxKind[] Kinds(string source) => [.. Apply(source).Tokens.Select(token => token.Kind)];

    static string[] Codes(string source) => [.. Apply(source).Diagnostics.Select(diagnostic => diagnostic.Slug)];

    [Fact]
    public void The_token_stream_of_spec_3_3() =>
        Assert.Equal(
            [
                PrivateKeyword,
                FnKeyword,
                IdentifierToken,
                OpenParenToken,
                CloseParenToken,
                NewLineToken,
                IndentToken,
                IdentifierToken,
                IsKeyword,
                IntLiteralToken,
                NewLineToken,
                IfKeyword,
                IdentifierToken,
                GreaterThanToken,
                IntLiteralToken,
                NewLineToken,
                IndentToken,
                IdentifierToken,
                OpenParenToken,
                IdentifierToken,
                CloseParenToken,
                NewLineToken,
                DedentToken,
                DedentToken,
                EndOfFileToken,
            ],
            Kinds("private fn main()\n    x is 1\n    if x > 0\n        print(x)\n")
        );

    [Fact]
    public void Blank_lines_and_comment_lines_have_no_layout() =>
        Assert.Equal(
            [
                FnKeyword,
                IdentifierToken,
                OpenParenToken,
                CloseParenToken,
                NewLineToken,
                IndentToken,
                PassKeyword,
                NewLineToken,
                DedentToken,
                EndOfFileToken,
            ],
            Kinds("fn f()\n\n        // any indentation\n    pass\n\n// end\n")
        );

    [Fact]
    public void Several_blocks_end_on_one_line_and_the_last_line_needs_no_line_break() =>
        Assert.Equal(
            [
                IdentifierToken,
                NewLineToken,
                IndentToken,
                IdentifierToken,
                NewLineToken,
                IndentToken,
                IdentifierToken,
                NewLineToken,
                DedentToken,
                DedentToken,
                IdentifierToken,
                NewLineToken,
                EndOfFileToken,
            ],
            Kinds("a\n    b\n        c\nd")
        );

    [Theory]
    [InlineData("")]
    [InlineData("// only a comment\n\n")]
    public void A_file_without_tokens_is_only_its_end(string source) => Assert.Equal([EndOfFileToken], Kinds(source));

    [Fact]
    public void Line_breaks_inside_brackets_are_ignored() =>
        Assert.Equal(
            [
                IdentifierToken,
                OpenParenToken,
                IntLiteralToken,
                CommaToken,
                IntLiteralToken,
                CommaToken,
                CloseParenToken,
                NewLineToken,
                IdentifierToken,
                NewLineToken,
                EndOfFileToken,
            ],
            Kinds("f(\n    1,\n        2,\n)\nx\n")
        );

    [Fact]
    public void A_line_that_starts_a_chain_continues_the_line_above() =>
        Assert.Equal(
            [
                IdentifierToken,
                IsKeyword,
                IdentifierToken,
                PipeToken,
                IdentifierToken,
                OpenParenToken,
                CloseParenToken,
                DotToken,
                IdentifierToken,
                NewLineToken,
                IdentifierToken,
                NewLineToken,
                EndOfFileToken,
            ],
            Kinds("r is xs\n    |> sorted()\n    .length\nprint\n")
        );

    [Fact]
    public void A_block_header_can_be_continued_before_its_block() =>
        Assert.Equal(
            [
                ForKeyword,
                IdentifierToken,
                InKeyword,
                IdentifierToken,
                PipeToken,
                IdentifierToken,
                OpenParenToken,
                CloseParenToken,
                NewLineToken,
                IndentToken,
                PassKeyword,
                NewLineToken,
                DedentToken,
                EndOfFileToken,
            ],
            Kinds("for x in xs\n    |> sorted()\n    pass\n")
        );

    [Fact]
    public void Multi_line_text_has_no_layout() =>
        Assert.Equal(
            [
                ReturnKeyword,
                StringStartToken,
                StringTextToken,
                StringEndToken,
                NewLineToken,
                IdentifierToken,
                NewLineToken,
                EndOfFileToken,
            ],
            Kinds("return \"\"\"\n    a\n    \"\"\"\nx\n")
        );

    [Theory]
    [InlineData("if x\n\tpass\n", "tab-indentation")]
    [InlineData("if x\n    a\n  b\n", "misaligned-dedent")]
    [InlineData("r is xs\n|> sorted()\n", "continuation-indentation")]
    [InlineData("if x\n    r is xs\n    |> sorted()\n", "continuation-indentation")]
    [InlineData("print(f(1)\nx is 2\n", "unclosed-bracket")]
    [InlineData("print(f(1)\nmut x is 2\n", "unclosed-bracket")]
    [InlineData("xs = [1, 2\n", "unclosed-bracket")]
    public void Layout_errors(string source, string codes) => Assert.Equal(codes.Split(' '), Codes(source));

    [Fact]
    public void A_statement_inside_brackets_closes_them()
    {
        var (tokens, diagnostics) = Apply("print(f(1\nx is 2\n");
        Assert.Equal(
            [
                IdentifierToken,
                OpenParenToken,
                IdentifierToken,
                OpenParenToken,
                IntLiteralToken,
                CloseParenToken,
                CloseParenToken,
                NewLineToken,
                IdentifierToken,
                IsKeyword,
                IntLiteralToken,
                NewLineToken,
                EndOfFileToken,
            ],
            tokens.Select(token => token.Kind)
        );
        Assert.Equal("", tokens[5].Text);
        Assert.Equal([5, 7], diagnostics.Select(diagnostic => diagnostic.Span.Start));
    }

    [Fact]
    public void A_keyword_deeper_than_its_brackets_is_left_to_the_parser() => Assert.Empty(Codes("f(\n    return\n)\n"));
}
