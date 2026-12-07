using AstralBreach.Application.Ports;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.Battle.Juice;

/// <summary>
/// What a batch of battle events did, noted event by event: its moments, the legendary heroes it deployed, the highest
/// tier a unit was promoted to, the last polarity shift and the last boss to arrive. The batch reads units from the
/// battle as it stood after the events, and carries the clash pulse's kill streak on from the streak it was given.
/// </summary>
internal sealed class JuiceBatch
{
    private readonly BattleSnapshot _battle;
    private readonly HashSet<BatchMoment> _moments = [];
    private readonly List<string> _toasts = [];

    public JuiceBatch(BattleSnapshot battle, IContentCatalog catalog, KillStreak streak)
    {
        _battle = battle;
        Catalog = catalog;
        Streak = streak;
    }

    public IContentCatalog Catalog { get; }

    /// <summary>The clash pulse's kill streak, as the events noted so far leave it.</summary>
    public KillStreak Streak { get; private set; }

    /// <summary>A toast for each legendary hero deployed, in turn.</summary>
    public IReadOnlyList<string> Toasts => _toasts;

    /// <summary>The furthest stage a unit was promoted to; the base stage while none was.</summary>
    public PromotionStage MaxPromotedStage { get; private set; }

    public BattlePolarity? ShiftedPolarity { get; private set; }

    public BossArrival? Boss { get; private set; }

    public BossPhaseShiftNotice? BossPhase { get; private set; }

    public void Mark(BatchMoment moment) => _moments.Add(moment);

    public bool Has(BatchMoment moment) => _moments.Contains(moment);

    public void Toast(string message) => _toasts.Add(message);

    /// <summary>Counts an enemy's death toward the kill streak.</summary>
    public void CountKill() => Streak = Streak.WithKill();

    /// <summary>Starts the kill streak again, as a new clash pulse does.</summary>
    public void RestartStreak() => Streak = KillStreak.None;

    public void Promoted(PromotionStage stage) => MaxPromotedStage = PromotionStages.Furthest(MaxPromotedStage, stage);

    public void PolarityShifted(BattlePolarity polarity) => ShiftedPolarity = polarity;

    public void BossArrived(BossArrival boss) => Boss = boss;

    public void BossPhaseShifted(BossPhaseShiftNotice shift)
    {
        BossPhase = shift;
        Boss ??= new BossArrival(shift.DefId, shift.Name, shift.VisualStage, shift.PhaseNumber);
    }

    /// <summary>Whether <paramref name="unitId"/> is on the player's side; false once it has left the battlefield.</summary>
    public bool IsPlayerUnit(UnitId unitId) => UnitOf(unitId) is { Faction: Faction.Player };

    /// <summary>The visual stage of <paramref name="unitId"/> on the battlefield, or <see cref="PromotionStage.Base"/> once fallen.</summary>
    public PromotionStage VisualStageOf(UnitId unitId) => UnitOf(unitId) is { } unit ? unit.Loadout.VisualStage : PromotionStage.Base;

    private UnitSnapshot? UnitOf(UnitId unitId) => _battle.Battlefield.Units.FirstOrDefault(unit => unit.Id == unitId);
}
