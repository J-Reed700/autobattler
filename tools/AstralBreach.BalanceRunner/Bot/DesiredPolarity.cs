using AstralBreach.Domain.Primitives;

namespace AstralBreach.BalanceRunner.Bot;

/// <summary>
/// The polarity the bot wants the battle in: Umbral when its side needs shields (the commander is hurt or threatened,
/// or the allies have lost a lot of health between them), Solar otherwise.
/// </summary>
internal static class DesiredPolarity
{
    /// <summary>The share of its maximum health below which the commander needs Umbral's shields.</summary>
    public const double UmbralHealthRatio = 0.72;

    /// <summary>The shield below which a commander with an enemy beside it counts as threatened.</summary>
    public const int ThreatenedCommanderShield = 18;

    /// <summary>The health the allies have lost between them at which they need shields.</summary>
    public const int AlliesMissingHealth = 40;

    // The share of health left divides by the maximum health, so that is at least one.
    private const int MinMaxHp = 1;

    public static BattlePolarity For(BoardView view)
    {
        double commanderHpRatio = view.Snapshot.Commander.CurrentHp / (double)Math.Max(MinMaxHp, view.Snapshot.Commander.MaxHp);
        bool commanderThreatened = view.IsCommanderEngaged && view.Commander.Condition.Shield < ThreatenedCommanderShield;
        int totalMissingAllyHp = view.Allies.Sum(u => Math.Max(0, u.Stats.MaxHp - u.Condition.CurrentHp));

        bool needsShields = commanderHpRatio < UmbralHealthRatio || commanderThreatened || totalMissingAllyHp >= AlliesMissingHealth;
        return needsShields ? BattlePolarity.Umbral : BattlePolarity.Solar;
    }
}
