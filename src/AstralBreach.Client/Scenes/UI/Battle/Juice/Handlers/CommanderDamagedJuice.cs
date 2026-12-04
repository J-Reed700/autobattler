using AstralBreach.Domain.Events;

namespace AstralBreach.Client.Scenes.UI.Battle.Juice.Handlers;

/// <summary>A hit on the commander that cost it hull.</summary>
internal sealed class CommanderDamagedJuice : EventJuice<CommanderDamagedEvent>
{
    public override void Note(CommanderDamagedEvent ev, JuiceBatch batch)
    {
        if (ev.HpDamage > 0)
        {
            batch.Mark(BatchMoment.CommanderDamaged);
        }
    }
}
