using System.Collections.Immutable;
using Race.Syntax;

namespace Race.Cli.Commands.Fmt;

/// <summary>
/// A file that <c>race fmt</c> read: its path as shown, its text, what was done, its errors, and, when it could not be
/// read or written, why.
/// </summary>
internal sealed record FormattedFile(
    string Path,
    string Text,
    FileOutcome Outcome,
    ImmutableArray<Diagnostic> Diagnostics,
    (DiagnosticDescriptor Code, string Reason)? Failure = null
);
