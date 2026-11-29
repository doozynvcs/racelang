namespace Race.Syntax;

/// <summary>Whether Race reports a diagnostic today (decision 0042).</summary>
public enum DiagnosticStatus
{
    /// <summary>Race reports it.</summary>
    Implemented,

    /// <summary>Specified for a later phase: its code is reserved, and Race does not report it yet.</summary>
    Planned,

    /// <summary>No longer reported since the release that <see cref="DiagnosticDescriptor.RemovedIn"/> names; its code is never given to another diagnostic.</summary>
    Removed,
}
