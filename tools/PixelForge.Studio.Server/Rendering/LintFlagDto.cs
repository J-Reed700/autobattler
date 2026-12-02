namespace PixelForge.Studio.Server.Rendering;

/// <summary>One automated pixel-art lint finding with native pixel coordinates.</summary>
public sealed class LintFlagDto
{
    /// <summary>Defect category (<c>isolated</c>, <c>thin</c>, or <c>detached</c>).</summary>
    public string Kind { get; init; } = string.Empty;

    /// <summary>Severity level (<c>error</c>, <c>warn</c>, or <c>info</c>).</summary>
    public string Severity { get; init; } = "warn";

    /// <summary>Native pixel X coordinate of the defect.</summary>
    public int X { get; init; }

    /// <summary>Native pixel Y coordinate of the defect.</summary>
    public int Y { get; init; }

    /// <summary>Human-readable defect description.</summary>
    public string Message { get; init; } = string.Empty;
}
