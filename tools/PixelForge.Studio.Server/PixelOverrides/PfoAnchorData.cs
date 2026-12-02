namespace PixelForge.Studio.Server.PixelOverrides;

/// <summary>Framing anchor metadata used to detect camera or silhouette drift across rebuilds.</summary>
public sealed class PfoAnchorData
{
    /// <summary>Alignment mode (<c>face_or_silhouette_bottom</c>).</summary>
    public string Mode { get; init; } = "face_or_silhouette_bottom";

    /// <summary>World-space meters per output pixel.</summary>
    public float PixelWorldSize { get; init; }

    /// <summary>Primary face mark center in native pixels <c>[x, y]</c>, if any.</summary>
    public int[]? FaceCenterPx { get; init; }

    /// <summary>Opaque sprite bounding box <c>[x, y, w, h]</c> in native pixels.</summary>
    public int[]? SilhouetteBboxPx { get; init; }

    /// <summary>Orthographic camera target <c>[x, y, z]</c>.</summary>
    public float[]? CameraTarget { get; init; }
}
