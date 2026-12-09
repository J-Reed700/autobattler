namespace PixelForge.Sdf;

/// <summary>What a surface is made of. A scene's palette maps each slot to a ramp and a lighting response.</summary>
public enum MaterialSlot
{
    None = 0,
    Armor,
    Plate,
    Trim,
    Cloth,
    Gunmetal,
    Bone,
    Hide,
    Energy,
    Crystal,
    Plinth,
    PlinthTrim,
    Stone,
    Gold,
    Lava,
    Wood,

    /// <summary>Living skin: faces, bare arms, exposed anatomy.</summary>
    Skin,

    /// <summary>Hair, brows and beards.</summary>
    Hair,

    /// <summary>Light-swallowing black: a black hole's horizon, an eclipsing moon.</summary>
    Abyss,
}
