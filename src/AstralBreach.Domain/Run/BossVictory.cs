using System.Collections.Immutable;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run.Picking;

namespace AstralBreach.Domain.Run;

/// <summary>
/// Beating an act's boss: it pays its Salvage and may drop a hero trophy. Before the last act it also raises and
/// repairs the hull and offers boss relics on the way to the next act; the last act's boss wins the run.
/// </summary>
internal static class BossVictory
{
    private const ulong TransitionSalt = 0xA1B2C3D4E5F60718UL;
    private const int RelicChoiceCount = 3;
    private const int MaxHpBonus = 10;
    private const int MinimumHeal = 30;
    private const double HealShareOfMaxHp = 0.50;

    public static RunState Settle(RunState state, RunContent content, IReadOnlySet<CosmeticDefId> ownedCosmeticIds)
    {
        int actNumber = state.ActNumber;
        int salvage = BattleSalvage.ForBoss(actNumber);
        // A boss victory resets the rare-card pity timer.
        RunState paid = state.Earning(salvage) with { Offers = state.Offers.WithPityReset() };
        (RunState stepped, DeterministicRng rng) = paid.Step(TransitionSalt);
        return RunActs.IsMythicBreach(actNumber)
            ? stepped.In(new VictoryRoom(Trophy(stepped, content, rng, ownedCosmeticIds)))
            : TowardsNextAct(stepped, content, rng, salvage, ownedCosmeticIds);
    }

    /// <summary>
    /// The boss's hero trophy, always the last draw of the boss's step, as the elite's is of its reward, so which
    /// trophies the player owns never shifts a draw that comes before it, such as the boss relic offers.
    /// </summary>
    private static CosmeticDefId? Trophy(RunState state, RunContent content, DeterministicRng rng, IReadOnlySet<CosmeticDefId> ownedCosmeticIds) =>
        CosmeticDropPicker.Pick(
            content.CosmeticPool,
            ownedCosmeticIds,
            rng,
            CosmeticDropSource.ActBoss,
            CosmeticDropLeans.For(CosmeticDropSource.ActBoss, state.ActNumber));

    private static RunState TowardsNextAct(
        RunState state, RunContent content, DeterministicRng rng, int salvage, IReadOnlySet<CosmeticDefId> ownedCosmeticIds)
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
                MaxHpBonus: MaxHpBonus),
            RelicChoices: relicChoices,
            ClaimedRelicId: null,
            CosmeticReward: cosmetic);
        return (state with { Resources = after }).In(new ActTransitionRoom(transition));
    }
}
