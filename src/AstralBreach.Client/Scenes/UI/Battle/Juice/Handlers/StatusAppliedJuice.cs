using AstralBreach.Domain.Events;

namespace AstralBreach.Client.Scenes.UI.Battle.Juice.Handlers;

/// <summary>A status that procs: one that froze its target or stacked at least <see cref="ProcStacks"/> at once.</summary>
internal sealed class StatusAppliedJuice : EventJuice<StatusAppliedEvent>
{
    private const int ProcStacks = 3;

    public override void Note(StatusAppliedEvent ev, JuiceBatch batch)
    {
        if (ev.TriggeredFreeze || ev.StacksAdded >= ProcStacks)
        {
            batch.Mark(BatchMoment.StatusProc);
        }
    }
}
