using System.Collections.Immutable;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run.Picking;

namespace AstralBreach.Domain.Run;

/// <summary>
/// Beating an act's boss: it pays its Salvage (boosted when Overclocked) and may drop a hero trophy. Defeating an
/// Awakened (Overclocked) boss also grants a guaranteed bonus relic. Before the last act it raises and repairs the hull
/// and offers boss relics on the way to the next act; the last act's boss wins the run.
/// </summary>
internal static class BossVictory
{
    private const ulong TransitionSalt = 0xA1B2C3D4E5F60718UL;
    private const int RelicChoiceCount = 3;
    private const int MaxHpBonus = 10;
    private const int MinimumHeal = 30;
    private const double HealShareOfMaxHp = 0.50;

    public static RunState Settle(RunState state, RunContent content, MapNode bossNode, IReadOnlySet<CosmeticDefId> ownedCosmeticIds)
    {
        int actNumber = state.ActNumber;
        int salvage = BattleSalvage.ForBoss(actNumber, bossNode.Modifier);
        // A boss victory resets the rare-card pity timer.
        RunState paid = state.Earning(salvage) with { Offers = state.Offers.WithPityReset() };
        (RunState stepped, DeterministicRng rng) = paid.Step(TransitionSalt);
        bool lastAct = RunActs.IsLast(actNumber);
        bool preferMythic = RunActs.CanWinIn(actNumber);
        CosmeticDefId? cosmetic = CosmeticDropPicker.Pick(content.CosmeticPool, ownedCosmeticIds, rng, preferMythic, isBoss: true);
        RelicDefId? bonusRelic = bossNode.IsApex ? PickAwakenedBonusRelic(stepped, content, rng) : null;
        RunState rewarded = bonusRelic is { } relicId
            ? stepped with { Loadout = stepped.Loadout.Gaining(relicId) }
            : stepped;
        return lastAct
            ? rewarded.In(new VictoryRoom(cosmetic, RunActs.VictoryTierFor(actNumber)))
            : TowardsNextAct(rewarded, content, rng, salvage, cosmetic, bonusRelic);
    }

    private static RelicDefId? PickAwakenedBonusRelic(RunState state, RunContent content, DeterministicRng rng)
    {
        List<RelicDefinition> picked = RunPickers.UnownedRelics(state, content).Pick(count: 1, rng, preferRare: true);
        return picked.Count > 0 ? picked[0].Id : null;
    }

    private static RunState TowardsNextAct(
        RunState state,
        RunContent content,
        DeterministicRng rng,
        int salvage,
        CosmeticDefId? cosmetic,
        RelicDefId? bonusRelic)
    {
        RunResources before = state.Resources;
        int maxHp = before.MaxHp + MaxHpBonus;
        int heal = Math.Max(MinimumHeal, (int)Math.Round(maxHp * HealShareOfMaxHp));
        RunResources after = before with { MaxHp = maxHp, CurrentHp = Math.Min(maxHp, before.CurrentHp + heal) };
        ImmutableArray<RelicDefId> relicChoices = BossRelicChoices.Pick(content.RelicPool, state.Loadout.Relics, RelicChoiceCount, rng);
        var transition = new ActTransitionState(
            CompletedActNumber: state.ActNumber,
            NextActNumber: state.ActNumber + 1,
            Awards: new ActTransitionAwards(
                SalvageAwarded: salvage,
                HpRestored: after.CurrentHp - before.CurrentHp,
                MaxHpBonus: MaxHpBonus,
                BonusRelicId: bonusRelic),
            RelicChoices: relicChoices,
            ClaimedRelicId: null,
            CosmeticReward: cosmetic);
        return (state with { Resources = after }).In(new ActTransitionRoom(transition));
    }
}
