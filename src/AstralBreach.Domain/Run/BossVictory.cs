using System.Collections.Immutable;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run.Picking;

namespace AstralBreach.Domain.Run;

/// <summary>
/// Beating an act's boss: it pays its Salvage, which its sector raises, may drop a hero trophy, and an awakened boss
/// pays its bounty. Before the last act it also raises and repairs the hull and offers boss relics on the way to the
/// next act; the last act's boss wins the run.
/// </summary>
internal static class BossVictory
{
    private const ulong TransitionSalt = 0xA1B2C3D4E5F60718UL;
    private const int RelicChoiceCount = 3;
    private const int MaxHpBonus = 10;
    private const int MinimumHeal = 30;
    private const double HealShareOfMaxHp = 0.50;

    public static RunState Settle(RunState state, RunContent content, MapNode boss, IReadOnlySet<CosmeticDefId> ownedCosmeticIds)
    {
        int actNumber = state.ActNumber;
        int salvage = BattleSalvage.ForBoss(boss, actNumber);
        // A boss victory resets the rare-card pity timer.
        RunState paid = state.Earning(salvage) with { Offers = state.Offers.WithPityReset() };
        (RunState stepped, DeterministicRng rng) = paid.Step(TransitionSalt);
        AwakenedBossBounty? bounty = BossPact.IsAwakened(boss) ? DrawBounty(stepped, content, rng) : null;
        RunState rewarded = bounty is null ? stepped : PayBounty(stepped, bounty);
        return RunActs.HasNext(actNumber)
            ? TowardsNextAct(rewarded, content, rng, salvage, ownedCosmeticIds, bounty)
            : rewarded.In(new VictoryRoom(Trophy(rewarded, content, rng, ownedCosmeticIds)));
    }

    /// <summary>
    /// The boss's hero trophy, always the last draw of the boss's step, as the elite's is of its reward, so which
    /// trophies the player owns never shifts a draw that comes before it, such as an awakened boss's bounty or the boss
    /// relic offers.
    /// </summary>
    private static CosmeticDefId? Trophy(RunState state, RunContent content, DeterministicRng rng, IReadOnlySet<CosmeticDefId> ownedCosmeticIds) =>
        CosmeticDropPicker.Pick(
            content.CosmeticPool,
            ownedCosmeticIds,
            rng,
            CosmeticDropSource.ActBoss,
            CosmeticDropLeans.For(CosmeticDropSource.ActBoss, state.ActNumber));

    // The bounty grants a relic while one is unowned, and pays Salvage in its place once the run owns them all.
    private static AwakenedBossBounty DrawBounty(RunState state, RunContent content, DeterministicRng rng)
    {
        List<RelicDefinition> picked = RunPickers.UnownedRelics(state, content).Pick(count: 1, rng, preferRare: true);
        return new AwakenedBossBounty(picked.Count == 0 ? null : picked[0].Id);
    }

    private static RunState PayBounty(RunState state, AwakenedBossBounty bounty) => bounty.RelicId is { } relicId
        ? state with { Loadout = state.Loadout.Gaining(relicId) }
        : state.Earning(bounty.Salvage);

    private static RunState TowardsNextAct(
        RunState state,
        RunContent content,
        DeterministicRng rng,
        int salvage,
        IReadOnlySet<CosmeticDefId> ownedCosmeticIds,
        AwakenedBossBounty? bounty)
    {
        RunResources before = state.Resources;
        int maxHp = before.MaxHp + MaxHpBonus;
        int heal = Math.Max(MinimumHeal, (int)Math.Round(maxHp * HealShareOfMaxHp));
        RunResources after = before with { MaxHp = maxHp, CurrentHp = Math.Min(maxHp, before.CurrentHp + heal) };
        ImmutableArray<RelicDefId> relicChoices = BossRelicChoices.Pick(content.RelicPool, state.Loadout.Relics, RelicChoiceCount, rng);
        CosmeticDefId? cosmetic = Trophy(state, content, rng, ownedCosmeticIds);
        var transition = new ActTransitionState(
            CompletedActNumber: state.ActNumber,
            NextActNumber: state.ActNumber + 1,
            Awards: new ActTransitionAwards(
                SalvageAwarded: salvage,
                HpRestored: after.CurrentHp - before.CurrentHp,
                MaxHpBonus: MaxHpBonus,
                AwakenedBounty: bounty),
            RelicChoices: relicChoices,
            ClaimedRelicId: null,
            CosmeticReward: cosmetic);
        return (state with { Resources = after }).In(new ActTransitionRoom(transition));
    }
}
