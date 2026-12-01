using System.Collections.Frozen;
using System.Collections.Immutable;
using BarkTrigger = AstralBreach.Client.Scenes.UI.CommanderBarkOverlay.BarkTrigger;

namespace AstralBreach.Client.Scenes.UI.Barks;

/// <summary>A commander's voice in combat.</summary>
/// <param name="Speaker">The tag the commander's barks go out under, e.g. "VAELIS".</param>
/// <param name="DefaultFaction">The faction whose accent the commander's barks wear when none is given, e.g. "aegis".</param>
/// <param name="Lines">The commander's lines for each moment of a battle it barks at.</param>
internal sealed record CommanderVoice(string Speaker, string DefaultFaction, FrozenDictionary<BarkTrigger, ImmutableArray<string>> Lines);
