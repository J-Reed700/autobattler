using AstralBreach.Domain.Content;
using static AstralBreach.Client.Presentation.FigureText;

namespace AstralBreach.Client.Presentation;

/// <summary>
/// Player-facing wording for the Awakened Boss pact, written strictly from the Domain's
/// <see cref="SectorModifierRule"/> figures so numbers can never drift from combat or reward rules.
/// </summary>
public static class BossAwakeningText
{
    /// <summary>The label on the Star Chart Boss Dossier button that awakens the Act Boss.</summary>
    public const string AwakenButtonLabel = "AWAKEN BOSS · OVERCLOCK";

    /// <summary>The badge label shown on an Act Boss that has been awakened.</summary>
    public const string AwakenedBadgeLabel = "AWAKENED · OVERCLOCKED";

    /// <summary>The telemetry cell label on the Act Transition readiness strip for the bonus relic.</summary>
    public const string AwakenedRelicTelemetryTitle = "AWAKENED RELIC";

    /// <summary>The reward clause describing what defeating an Awakened Boss grants.</summary>
    public static string BossOverclockRewardBonus(SectorModifierRule overclocked)
    {
        ArgumentNullException.ThrowIfNull(overclocked);
        return $"+{PercentOver(overclocked.Salvage.Multiplier)}% Salvage & guaranteed bonus Relic.";
    }

    /// <summary>The tooltip on the Awaken Boss button explaining both the threat increase and the bonus rewards.</summary>
    public static string AwakenButtonTooltip(SectorModifierRule overclocked)
    {
        ArgumentNullException.ThrowIfNull(overclocked);
        SectorCombatEffect combat = overclocked.Combat;
        return $"Awaken the Act Boss: +{PercentOver(combat.HpMultiplier)}% HP, +{PercentOver(combat.DamageMultiplier)}% Attack, and bonus Shield. Reward: {BossOverclockRewardBonus(overclocked)}";
    }
}
