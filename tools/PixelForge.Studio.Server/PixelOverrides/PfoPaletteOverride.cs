namespace PixelForge.Studio.Server.PixelOverrides;

/// <summary>Per-material color and finish override entry in a <c>.pfo.json</c> document.</summary>
public sealed class PfoPaletteOverride
{
    /// <summary>Hex base color (<c>#RRGGBB</c>).</summary>
    public string Hex { get; init; } = "#ffffff";

    /// <summary>Surface finish (<c>Matte</c>, <c>Satin</c>, <c>Metal</c>, <c>Glow</c>).</summary>
    public string Finish { get; init; } = "Satin";
}
