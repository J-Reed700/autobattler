using System.Collections.Frozen;
using System.Collections.Immutable;
using BarkTrigger = AstralBreach.Client.Scenes.UI.CommanderBarkOverlay.BarkTrigger;

namespace AstralBreach.Client.Scenes.UI.Barks;

/// <summary>A commander's voice in combat.</summary>
/// <param name="Speaker">The tag the commander's barks go out under, e.g. "VAELIS".</param>
/// <param name="Lines">The commander's lines for each moment of a battle it barks at.</param>
internal sealed record CommanderVoice(string Speaker, FrozenDictionary<BarkTrigger, ImmutableArray<string>> Lines)
{
    /// <summary>The commander's lines for <paramref name="trigger"/>.</summary>
    /// <exception cref="KeyNotFoundException">The voice has no lines for the trigger.</exception>
    public ImmutableArray<string> LinesFor(BarkTrigger trigger) => Lines.TryGetValue(trigger, out ImmutableArray<string> lines)
        ? lines
        : throw new KeyNotFoundException($"{Speaker} has no lines for {trigger}.");
}
