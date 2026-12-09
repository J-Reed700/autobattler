using AstralBreach.Application.Snapshots;
using static AstralBreach.Client.Presentation.FigureText;

namespace AstralBreach.Client.Presentation;

/// <summary>
/// How the screens word the Awakened Boss pact, with every figure taken from its <see cref="BossPactTermsSnapshot"/>, so
/// the words cannot drift from the rules.
/// </summary>
public static class BossAwakeningText
{
    /// <summary>The label on the Star Chart Boss Dossier button that awakens the Act Boss.</summary>
    public const string AwakenButtonLabel = "AWAKEN BOSS · OVERCLOCK";

    /// <summary>The badge an awakened Act Boss wears on its dossier.</summary>
    public const string AwakenedBadgeLabel = "AWAKENED · OVERCLOCKED";

    /// <summary>The title of the Act Transition readiness cell that shows what an awakened boss's bounty paid.</summary>
    public const string BountyTelemetryTitle = "AWAKENED BOUNTY";

    /// <summary>What beating a boss awakened under the <paramref name="pact"/> pays.</summary>
    public static string AwakenedReward(BossPactTermsSnapshot pact)
    {
        ArgumentNullException.ThrowIfNull(pact);
        return $"+{PercentOver(pact.Sector.Salvage.Multiplier)}% Salvage & a bonus Relic, or {SalvageAmountText.For(pact.SalvageInPlaceOfRelic)} once you own every Relic.";
    }

    /// <summary>The Awaken Boss button's tooltip: how the <paramref name="pact"/>'s sector hardens the boss, and what beating it pays.</summary>
    public static string AwakenButtonTooltip(BossPactTermsSnapshot pact)
    {
        ArgumentNullException.ThrowIfNull(pact);
        return $"Awaken the Act Boss. {SectorModifierInfo.For(pact.Sector).CombatRule} Reward: {AwakenedReward(pact)}";
    }
}
