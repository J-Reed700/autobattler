using System.Collections.Immutable;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.BalanceRunner.Scenarios;

/// <summary>The fights a drafted run goes through, and what happens to the commander between them.</summary>
internal static class DraftCampaign
{
    /// <summary>The share of Max HP a commander heals after a fight that does not end an act.</summary>
    public const double BetweenFightHealFraction = 0.35;

    /// <summary>The fights in the order they are fought.</summary>
    public static readonly ImmutableArray<CampaignFight> Fights =
    [
        new(1, EncounterTier.Skirmish, 2),
        new(1, EncounterTier.Elite, 6),
        new(1, EncounterTier.Boss, ActMapLayout.BossFloor),
        new(2, EncounterTier.Skirmish, 3),
        new(2, EncounterTier.Elite, 7),
        new(2, EncounterTier.Boss, ActMapLayout.BossFloor),
        new(3, EncounterTier.Elite, 7),
        new(3, EncounterTier.Boss, ActMapLayout.BossFloor)
    ];

    /// <summary>How many fights a run has cleared once it has beaten the last fight of <paramref name="act"/>.</summary>
    public static int FightsThroughAct(int act) => Fights.Count(f => f.Act <= act);

    /// <summary>Whether winning fight <paramref name="fightIndex"/> ends an act other than the last, which refits the commander.</summary>
    public static bool EndsAct(int fightIndex) =>
        Fights[fightIndex].Tier == EncounterTier.Boss && fightIndex < Fights.Length - 1;
}
