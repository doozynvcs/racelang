using System.CommandLine;
using System.Diagnostics;
using System.Text;
using Race.Cli.Files;
using Race.Cli.Localization;
using Race.Cli.Output;
using Race.Syntax;

namespace Race.Cli.Commands.Fmt;

/// <summary>
/// <c>race fmt [--check] [paths...]</c>: rewrites <c>.race</c> files in the canonical form of spec 3.5, in place. A
/// file with errors is not formatted: its errors are shown. With <c>--check</c>, nothing changes and the command
/// fails when a file is not in canonical form, as in CI.
/// </summary>
internal static class FmtCommand
{
    public static Command Create(Terminal terminal)
    {
        var check = new Option<bool>("--check") { Description = Ui.Text(UiText.FmtCheckOption) };
        var paths = new Argument<string[]>("paths")
        {
            Description = Ui.Text(UiText.FmtPathsArgument),
            HelpName = Ui.Text(UiText.FmtPathsName),
            Arity = ArgumentArity.ZeroOrMore,
        };
        paths.Validators.Add(SourceFiles.Validate);

        var command = new Command("fmt", Ui.Text(UiText.FmtDescription));
        command.Options.Add(check);
        command.Arguments.Add(paths);
        command.SetAction(result =>
            Run(terminal, result.GetValue(paths) is { Length: > 0 } given ? given : ["."], result.GetValue(check))
        );
        return command;
    }

    // `format` is Formatter.Format, which a test replaces by a formatter that fails.
    internal static int Run(Terminal terminal, string[] paths, bool check, Func<SyntaxTree, string?>? format = null)
    {
        var clock = Stopwatch.StartNew();
        var files = new List<FormattedFile>();
        foreach (var path in SourceFiles.Find(paths))
        {
            var file = Format(path, check, format ?? Formatter.Format);
            FmtReport.WriteFile(terminal, file);
            files.Add(file);
        }
        FmtReport.WriteSummary(terminal, files, clock.Elapsed);
        return files.Any(file => file.Outcome == FileOutcome.InternalError) ? ExitCode.InternalError
            : files.Any(file => file.Outcome is not (FileOutcome.Unchanged or FileOutcome.Formatted)) ? ExitCode.Failure
            : ExitCode.Success;
    }

    static FormattedFile Format(string path, bool check, Func<SyntaxTree, string?> format)
    {
        var shown = SourceFiles.Display(path);
        try
        {
            var text = ReadUtf8(path);
            var tree = SyntaxTree.Parse(text);
            var formatted = format(tree);
            var outcome =
                formatted is null ? FileOutcome.HasErrors
                : formatted == text ? FileOutcome.Unchanged
                : check ? FileOutcome.NotFormatted
                : FileOutcome.Formatted;
            // A formatted text that does not parse is a bug of the formatter: it never replaces the file, and --check
            // never asks for it.
            if (formatted is not null && formatted != text && !SyntaxTree.Parse(formatted).Diagnostics.IsEmpty)
                throw new InvalidOperationException($"the formatted text of {shown} does not parse; the file is unchanged");
            // Formatted means that the formatter gave a text, so `formatted` is not null.
            if (outcome == FileOutcome.Formatted)
                Replace(path, formatted!);
            return new FormattedFile(shown, text, outcome, tree.Diagnostics);
        }
        catch (DecoderFallbackException)
        {
            return new FormattedFile(
                shown,
                "",
                FileOutcome.Failed,
                [],
                (DiagnosticCatalog.FileNotUtf8, Ui.Text(UiText.FmtNotUtf8))
            );
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            return new FormattedFile(
                shown,
                "",
                FileOutcome.Failed,
                [],
                (DiagnosticCatalog.FileAccess, Ui.Text(Reason(exception)))
            );
        }
        // Any other exception is a bug in race: the file is left as it is and reported, and the next ones are formatted.
        catch (Exception exception)
        {
            return new FormattedFile(
                shown,
                "",
                FileOutcome.InternalError,
                [],
                (DiagnosticCatalog.InternalError, Ui.Text(UiText.FmtInternalError)),
                $"{exception.GetType().Name}: {exception.Message}"
            );
        }
    }

    // Why a file could not be read or written, in the language of the user rather than in the English of .NET.
    static UiText Reason(Exception exception) =>
        exception switch
        {
            UnauthorizedAccessException => UiText.FmtAccessDenied,
            FileNotFoundException or DirectoryNotFoundException => UiText.FmtNotFound,
            // ERROR_SHARING_VIOLATION and ERROR_LOCK_VIOLATION, which .NET also gives for a file locked on Unix.
            IOException { HResult: var result } when (result & 0xFFFF) is 32 or 33 => UiText.FmtInUse,
            _ => UiText.FmtIoError,
        };

    // Every Race source is UTF-8 (spec 1). A byte that is not UTF-8 refuses the file rather than become U+FFFD, which
    // a rewrite would save in place of the original bytes. A UTF-8 byte order mark is read, then not written back.
    static string ReadUtf8(string path)
    {
        ReadOnlySpan<byte> byteOrderMark = [0xEF, 0xBB, 0xBF];
        var bytes = File.ReadAllBytes(path).AsSpan();
        return StrictUtf8.GetString(bytes.StartsWith(byteOrderMark) ? bytes[byteOrderMark.Length..] : bytes);
    }

    static readonly UTF8Encoding StrictUtf8 = new(encoderShouldEmitUTF8Identifier: false, throwOnInvalidBytes: true);

    // The new text goes to a file beside the old one, which then replaces it in one step: a crash or a full disk
    // never leaves a half-written source. A symbolic link is formatted through, so the link stays a link; the
    // temporary name is random, so no file of the user is overwritten; the permissions of the file are kept.
    static void Replace(string path, string text)
    {
        var target = File.ResolveLinkTarget(path, returnFinalTarget: true)?.FullName ?? path;
        var temporary = $"{target}.{Path.GetRandomFileName()}.tmp";
        try
        {
            File.WriteAllText(temporary, text);
            if (!OperatingSystem.IsWindows())
                File.SetUnixFileMode(temporary, File.GetUnixFileMode(target));
            File.Move(temporary, target, overwrite: true);
        }
        finally
        {
            File.Delete(temporary);
        }
    }
}
