using AstralBreach.Client.Scenes.Board.Effects.Cues;
using AstralBreach.Domain.Events;

namespace AstralBreach.Client.Scenes.Board.Effects;

/// <summary>What the board shows for one type of battle event.</summary>
internal interface IBoardEventEffect
{
    /// <summary>The exact type of event this effect shows.</summary>
    Type EventType { get; }

    /// <summary>Adds the cues that show <paramref name="ev"/>, an event of <see cref="EventType"/>, to <paramref name="cues"/>.</summary>
    void Show(IDomainEvent ev, EffectBatch batch, ICollection<IBoardCue> cues);
}
