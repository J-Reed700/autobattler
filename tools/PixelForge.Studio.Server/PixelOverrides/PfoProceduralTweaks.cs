namespace PixelForge.Studio.Server.PixelOverrides;

/// <summary>Procedural render tweaks stored in a <c>.pfo.json</c> document.</summary>
public sealed class PfoProceduralTweaks
{
    /// <summary>Additional camera yaw angle in degrees.</summary>
    public float ExtraYawDeg { get; init; }

    /// <summary>Optional animation pose phase override.</summary>
    public float? PosePhase { get; init; }

    /// <summary>Lighting rig mood name.</summary>
    public string LightMood { get; init; } = "Portrait";

    /// <summary>Per-material palette color and finish overrides.</summary>
    public Dictionary<string, PfoPaletteOverride> PaletteOverrides { get; init; } = new(StringComparer.OrdinalIgnoreCase);
}
