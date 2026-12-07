using AstralBreach.Domain.Content;
using AstralBreach.Domain.Events;

namespace AstralBreach.Client.Scenes.UI.Battle.Juice.Handlers;

/// <summary>A boss crossing into a new phase: signals the phase shift, wave horn if reinforcements surged, and phase taunt.</summary>
internal sealed class BossPhaseShiftedJuice : EventJuice<BossPhaseShiftedEvent>
{
    public override void Note(BossPhaseShiftedEvent ev, JuiceBatch batch)
    {
        UnitDefinition boss = batch.Catalog.GetUnit(ev.BossDefId);
        batch.Mark(BatchMoment.BossPhaseShift);
        if (ev.SurgedWaveCount > 0)
        {
            batch.Mark(BatchMoment.EnemyWave);
        }

        batch.BossPhaseShifted(new BossPhaseShiftNotice(ev.BossDefId, boss.Name, ev.PhaseNumber, ev.PhaseName, batch.VisualStageOf(ev.BossId)));
    }
}
