using AstralBreach.Domain.Content;
using Godot;

namespace AstralBreach.Client.Scenes.Board.Standees.Cosmetics;

/// <summary>The two colors a cosmetic is drawn in, and the glowing metal it is made of in each.</summary>
internal readonly record struct CosmeticPaint(Color Primary, Color Secondary)
{
    /// <summary>
    /// The colors of <paramref name="cosmetic"/>, read from its hex codes. A code that is not a color is a content
    /// error, and throws.
    /// </summary>
    public static CosmeticPaint Of(HeroCosmeticDefinition cosmetic) => new(
        ColorOf(cosmetic, cosmetic.Look.PrimaryColorHex, "primary"),
        ColorOf(cosmetic, cosmetic.Look.SecondaryColorHex, "secondary"));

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

    private static Color ColorOf(HeroCosmeticDefinition cosmetic, string hex, string role) =>
        Color.HtmlIsValid(hex)
            ? Color.FromHtml(hex)
            : throw new InvalidOperationException(
                $"Cosmetic '{cosmetic.Id.Value}' has a {role} color '{hex}' that is not a hex color.");
}
