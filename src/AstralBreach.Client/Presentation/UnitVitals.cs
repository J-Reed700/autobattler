using AstralBreach.Application.Snapshots;
using Godot;

namespace AstralBreach.Client.Presentation;

/// <summary>How full a unit's bars are, as shares of its max HP between 0 and 1.</summary>
public static class UnitVitals
{
    /// <summary>The share of its max HP that <paramref name="unit"/> has left.</summary>
    public static float HpRatio(UnitSnapshot unit) => Share(unit, unit.Condition.CurrentHp);

    /// <summary>The share of its max HP that <paramref name="unit"/>'s Shield covers.</summary>
    public static float ShieldRatio(UnitSnapshot unit) => Share(unit, unit.Condition.Shield);

    private static float Share(UnitSnapshot unit, int points)
    {
        ArgumentNullException.ThrowIfNull(unit);
        return unit.Stats.MaxHp > 0 ? Mathf.Clamp((float)points / unit.Stats.MaxHp, 0.0f, 1.0f) : 0.0f;
    }
}
