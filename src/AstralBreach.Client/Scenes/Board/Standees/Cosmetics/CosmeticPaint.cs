using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Content;
using Godot;

namespace AstralBreach.Client.Scenes.Board.Standees.Cosmetics;

/// <summary>The two colors a cosmetic is drawn in, and the glowing metal it is made of in each.</summary>
internal readonly record struct CosmeticPaint(Color Primary, Color Secondary)
{
    /// <summary>The colors of <paramref name="cosmetic"/>, read via <see cref="CosmeticColor"/>.</summary>
    public static CosmeticPaint Of(HeroCosmeticDefinition cosmetic) => new(
        CosmeticColor.Primary(cosmetic),
        CosmeticColor.Secondary(cosmetic));

    /// <summary>Metal in the primary color, glowing at <paramref name="energy"/>.</summary>
    public StandardMaterial3D PrimaryMetal(float energy) => Metal(Primary, energy);

    /// <summary>Metal in the secondary color, glowing at <paramref name="energy"/>.</summary>
    public StandardMaterial3D SecondaryMetal(float energy) => Metal(Secondary, energy);

    private static StandardMaterial3D Metal(Color color, float energy) => new()
    {
        AlbedoColor = color,
        EmissionEnabled = true,
        Emission = color,
        EmissionEnergyMultiplier = energy,
        Metallic = 0.55f,
        Roughness = 0.24f
    };
}
