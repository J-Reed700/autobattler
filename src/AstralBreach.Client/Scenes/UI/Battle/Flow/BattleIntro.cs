using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Scenes.UI.Battle.Juice;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.Battle.Flow;

/// <summary>How a battle opens: the toast that names its encounter, whether it is a boss fight, and the callout and bark it opens with.</summary>
/// <param name="Toast">The toast that names the encounter.</param>
/// <param name="IsBossFight">Whether the encounter is a boss's.</param>
/// <param name="Boss">The boss on the field at the start, whose entrance taunt plays; null when there is none yet. Only names the arrival: whether it is a boss fight is the encounter's.</param>
internal sealed record BattleIntro(string Toast, bool IsBossFight, BossArrival? Boss)
{
    /// <summary>What the commander barks as the battle opens.</summary>
    public CommanderBarkOverlay.BarkTrigger Bark =>
        IsBossFight ? CommanderBarkOverlay.BarkTrigger.BossStart : CommanderBarkOverlay.BarkTrigger.BattleStart;

    /// <summary>The callout the battle opens with: BOSS CONTACT for a boss fight, none for any other.</summary>
    public MomentCue? Callout => IsBossFight ? MomentCue.BossContact : null;

    /// <summary>How <paramref name="battle"/>, as it starts, opens.</summary>
    public static BattleIntro For(BattleSnapshot battle)
    {
        UnitSnapshot? boss = battle.Battlefield.Units.FirstOrDefault(
            unit => unit.Faction == Faction.Enemy && unit.Profile.UnitClass == UnitClass.Boss);
        return new BattleIntro(
            $"Entered {battle.Encounter.Name}.",
            battle.Encounter.BossFight is not null,
            boss is null ? null : new BossArrival(boss.Profile.DefId, boss.Profile.Name, BossArrival.PortraitStageIn(battle.Encounter)));
    }
}
