namespace PixelForge.Studio.Server.Reviews;

/// <summary>Request payload for <c>POST /api/reviews/submit</c>.</summary>
public sealed class SubmitManifestRequest
{
    /// <summary>Optional filesystem path to a <c>review_manifest.json</c> file to import.</summary>
    public string? ManifestPath { get; init; }

    /// <summary>Optional inline review manifest payload when submitting directly over HTTP.</summary>
    public ReviewManifest? Manifest { get; init; }
}
