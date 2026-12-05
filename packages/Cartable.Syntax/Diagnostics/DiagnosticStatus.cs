namespace Cartable.Syntax;

/// <summary>Whether Cartable reports a diagnostic today.</summary>
public enum DiagnosticStatus
{
    /// <summary>Cartable reports it.</summary>
    Implemented,

    /// <summary>Specified for a later phase: its code is reserved, and Cartable does not report it yet.</summary>
    Planned,

    /// <summary>No longer reported since the release that <see cref="DiagnosticDescriptor.RemovedIn"/> names; its code is never given to another diagnostic.</summary>
    Removed,
}
