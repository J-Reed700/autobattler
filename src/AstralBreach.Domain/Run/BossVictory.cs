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
    private const ulong CosmeticSalt = 0x9E3779B97F4A7C15UL;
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
        // Isolate the cosmetic roll so cosmetic ownership never shifts boss relic choices.
        (_, DeterministicRng cosmeticRng) = stepped.Step(CosmeticSalt);
        bool lastAct = !RunActs.HasNext(actNumber);
        CosmeticDefId? cosmetic = CosmeticDropPicker.Pick(
            content.CosmeticPool,
            ownedCosmeticIds,
            cosmeticRng,
            preferMythic: lastAct,
            isBoss: true,
            isApex: false);
        return lastAct
            ? stepped.In(new VictoryRoom(cosmetic))
            : TowardsNextAct(stepped, content, rng, salvage, cosmetic);
    }

    private static RunState TowardsNextAct(RunState state, RunContent content, DeterministicRng rng, int salvage, CosmeticDefId? cosmetic)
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
                MaxHpBonus: MaxHpBonus),
            RelicChoices: relicChoices,
            ClaimedRelicId: null,
            CosmeticReward: cosmetic);
        return (state with { Resources = after }).In(new ActTransitionRoom(transition));
    }
}
