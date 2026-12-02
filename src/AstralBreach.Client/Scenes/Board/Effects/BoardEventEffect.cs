using AstralBreach.Client.Scenes.Board.Effects.Cues;
using AstralBreach.Domain.Events;

namespace AstralBreach.Client.Scenes.Board.Effects;

/// <summary>What the board shows for events of type <typeparamref name="TEvent"/>.</summary>
internal abstract class BoardEventEffect<TEvent> : IBoardEventEffect
    where TEvent : IDomainEvent
{
    public Type EventType => typeof(TEvent);

    /// <summary>Adds the cues that show <paramref name="ev"/> to <paramref name="cues"/>, in the order they play.</summary>
    public abstract void Show(TEvent ev, EffectBatch batch, ICollection<IBoardCue> cues);

    void IBoardEventEffect.Show(IDomainEvent ev, EffectBatch batch, ICollection<IBoardCue> cues) => Show((TEvent)ev, batch, cues);
}
