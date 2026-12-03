namespace PixelForge.Studio.Server.Rendering;

/// <summary>Result payload returned by <c>POST /api/harness/rebuild</c>.</summary>
public sealed class RebuildResultDto
{
    /// <summary>Whether the build and assembly reload succeeded.</summary>
    public bool Ok { get; init; }

    /// <summary>Total elapsed rebuild and reload time in milliseconds.</summary>
    public long ElapsedMs { get; init; }

    /// <summary>Build output lines or error diagnostics.</summary>
    public IReadOnlyList<string> Diagnostics { get; init; } = [];
}
