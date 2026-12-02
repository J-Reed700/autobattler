namespace PixelForge.Studio.Server.Rendering;

/// <summary>Palette ramp entry for one <c>MaterialSlot</c> in the rendered scene.</summary>
public sealed class PaletteRampDto
{
    /// <summary><c>MaterialSlot</c> enum name.</summary>
    public string Material { get; init; } = string.Empty;

    /// <summary>Numeric <c>MaterialSlot</c> index.</summary>
    public int MaterialIndex { get; init; }

    /// <summary>Whether the surface is emissive.</summary>
    public bool Emissive { get; init; }

    /// <summary>Specular strength in <c>[0, 1]</c>.</summary>
    public float Specular { get; init; }

    /// <summary>Ordered ramp step colors as <c>#RRGGBB</c> strings from shadow to highlight.</summary>
    public IReadOnlyList<string> Colors { get; init; } = [];
}
