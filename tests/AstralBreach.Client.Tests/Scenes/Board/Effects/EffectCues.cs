using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Scenes.Board.Effects;
using AstralBreach.Client.Scenes.Board.Effects.Cues;
using AstralBreach.Domain.Events;

namespace AstralBreach.Client.Tests.Scenes.Board.Effects;

/// <summary>The cues an effect shows for events, each in a batch of its own unless a test shares one.</summary>
internal static class EffectCues
{
    public static List<IBoardCue> Of<TEvent>(BoardEventEffect<TEvent> effect, TEvent ev, IBoardUnits units)
        where TEvent : IDomainEvent =>
        Of(effect, ev, new EffectBatch(units, snapshot: null, commanderAccent: null));

    public static List<IBoardCue> Of<TEvent>(BoardEventEffect<TEvent> effect, TEvent ev, EffectBatch batch)
        where TEvent : IDomainEvent
    {
        var cues = new List<IBoardCue>();
        effect.Show(ev, batch, cues);
        return cues;
    }

    /// <summary>The batch on <paramref name="units"/>, with <paramref name="snapshot"/> after it.</summary>
    public static EffectBatch Batch(IBoardUnits units, BattleSnapshot? snapshot) =>
        new(units, snapshot, commanderAccent: null);

    /// <summary>The batch on <paramref name="units"/> with commander VFX <paramref name="commanderAccent"/>.</summary>
    public static EffectBatch Batch(IBoardUnits units, BattleSnapshot? snapshot, CommanderVfxAccent commanderAccent) =>
        new(units, snapshot, commanderAccent);

    /// <summary>The types of <paramref name="cues"/>, in order, for asserting the shape of what an effect shows.</summary>
    public static Type[] Kinds(IEnumerable<IBoardCue> cues) => [.. cues.Select(cue => cue.GetType())];
}
