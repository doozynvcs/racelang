namespace Race.Cli.Localization;

/// <summary>A text of the race command: its key in <c>Resources/Strings.resx</c>, where each language has it (decision 0038).</summary>
internal enum UiText
{
    /// <summary>The description of race.</summary>
    AppDescription,

    /// <summary>The description of --lang.</summary>
    LangOption,

    /// <summary>The description of --help.</summary>
    HelpOption,

    /// <summary>The description of --version.</summary>
    VersionOption,

    /// <summary>Race --lang de.</summary>
    UnknownLanguage,

    /// <summary>The description of race fmt: a summary line, then details.</summary>
    FmtDescription,

    /// <summary>The description of race fmt --check.</summary>
    FmtCheckOption,

    /// <summary>The description of the paths of race fmt.</summary>
    FmtPathsArgument,

    /// <summary>The name of the paths in the usage line.</summary>
    FmtPathsName,

    /// <summary>The first line of a help: the command, its version, its summary.</summary>
    HelpTitle,

    /// <summary>A title of the help.</summary>
    HelpUsage,

    /// <summary>A title of the help.</summary>
    HelpCommands,

    /// <summary>A title of the help.</summary>
    HelpArguments,

    /// <summary>A title of the help.</summary>
    HelpOptions,

    /// <summary>A title of the help.</summary>
    HelpExitCodes,

    /// <summary>What stands for a command in a usage line: race &lt;command&gt;.</summary>
    HelpCommandName,

    /// <summary>What stands for the options in a usage line: [options].</summary>
    HelpOptionsName,

    /// <summary>The last line of the help of race.</summary>
    HelpMore,

    /// <summary>Exit code 0.</summary>
    ExitSuccess,

    /// <summary>Exit code 1.</summary>
    ExitFailure,

    /// <summary>Exit code 2.</summary>
    ExitUsage,

    /// <summary>Exit code 101.</summary>
    ExitBug,

    /// <summary>The label of an error.</summary>
    ErrorLabel,

    /// <summary>What follows a label: French puts a space before the colon.</summary>
    LabelSeparator,

    /// <summary>Race build, before P4.</summary>
    UnknownCommand,

    /// <summary>After a usage error.</summary>
    UsageHint,

    /// <summary>Race fmt --fix.</summary>
    UnknownOption,

    /// <summary>A path that does not exist.</summary>
    NoSuchPath,

    /// <summary>A file without the .race extension.</summary>
    NotRaceFile,

    /// <summary>A bug in race.</summary>
    InternalError,

    /// <summary>After an internal error.</summary>
    InternalErrorReport,

    /// <summary>A file race fmt rewrote.</summary>
    FmtFormatted,

    /// <summary>A file race fmt --check would rewrite.</summary>
    FmtNotFormatted,

    /// <summary>A file that could not be read or written.</summary>
    FmtCannotFormat,

    /// <summary>Why race fmt leaves a file alone when it is not UTF-8.</summary>
    FmtNotUtf8,

    /// <summary>Race fmt on a folder without .race files.</summary>
    FmtNoFile,

    /// <summary>A part of the summary, singular.</summary>
    SummaryFailedOne,

    /// <summary>A part of the summary, plural.</summary>
    SummaryFailedOther,

    /// <summary>A part of the summary, singular.</summary>
    SummaryErrorsOne,

    /// <summary>A part of the summary, plural.</summary>
    SummaryErrorsOther,

    /// <summary>A part of the summary, singular.</summary>
    SummaryNotFormattedOne,

    /// <summary>A part of the summary, plural.</summary>
    SummaryNotFormattedOther,

    /// <summary>A part of the summary, singular.</summary>
    SummaryFormattedOne,

    /// <summary>A part of the summary, plural.</summary>
    SummaryFormattedOther,

    /// <summary>The summary when every file is formatted, singular.</summary>
    SummaryUnchangedAloneOne,

    /// <summary>The summary when every file is formatted, plural.</summary>
    SummaryUnchangedAloneOther,

    /// <summary>The last part of a summary, singular.</summary>
    SummaryUnchangedOne,

    /// <summary>The last part of a summary, plural.</summary>
    SummaryUnchangedOther,

    /// <summary>The time a command took.</summary>
    SummaryElapsed,

    /// <summary>After race fmt --check found a file to format.</summary>
    HintFormatOne,

    /// <summary>After race fmt --check found files to format.</summary>
    HintFormatOther,

    /// <summary>The mark of a success where no check mark shows.</summary>
    MarkSuccess,

    /// <summary>The mark of a failure where no cross shows.</summary>
    MarkFailure,

    /// <summary>The description of race explain: a summary line, then details.</summary>
    ExplainDescription,

    /// <summary>The description of the code of race explain.</summary>
    ExplainCodeArgument,

    /// <summary>The name of the code in the usage line.</summary>
    ExplainCodeName,

    /// <summary>race explain with a code that is not one: code.</summary>
    UnknownDiagnostic,

    /// <summary>The severity of a diagnostic, in race explain.</summary>
    SeverityError,

    /// <summary>The severity of a diagnostic, in race explain.</summary>
    SeverityWarning,

    /// <summary>The status of a diagnostic that race reports: severity.</summary>
    ExplainImplemented,

    /// <summary>The status of a diagnostic of a later phase: severity, phase.</summary>
    ExplainPlanned,

    /// <summary>The status of a diagnostic race no longer reports: severity, version.</summary>
    ExplainRemoved,

    /// <summary>The title of the code that gives the diagnostic.</summary>
    ExplainWrong,

    /// <summary>The title of the same code, fixed.</summary>
    ExplainRight,
}
