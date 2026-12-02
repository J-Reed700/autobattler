using Godot;

namespace AstralBreach.Client.Presentation;

/// <summary>
/// The color of a run screen's commander hull readout: red once the hull is low, green otherwise. The map, the shrine,
/// the forge, the vault and the armory all color their readout with it, so the hull turns red at the same point on each.
/// The act transition's readiness strip turns at the same point, though to its own color.
/// </summary>
public static class HullColor
{
    /// <summary>The share of max hull at or under which the hull counts as low.</summary>
    public const float LowHullFraction = 0.35f;

    /// <summary>The readout color for a hull at <paramref name="currentHp"/> of <paramref name="maxHp"/>.</summary>
    public static Color For(int currentHp, int maxHp) =>
        IsLow(currentHp, maxHp) ? AstralPalette.HpRed : AstralPalette.HpGreen;

    /// <summary>Whether a hull at <paramref name="currentHp"/> of <paramref name="maxHp"/> counts as low.</summary>
    public static bool IsLow(int currentHp, int maxHp) => currentHp <= maxHp * LowHullFraction;
}
