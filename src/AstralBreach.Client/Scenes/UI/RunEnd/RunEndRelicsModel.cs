using AstralBreach.Client.Scenes.UI.Parts;

namespace AstralBreach.Client.Scenes.UI.RunEnd;

/// <summary>The relics the run recovered, as the run end's shelf shows them.</summary>
/// <param name="Count">How many, as the shelf's header counts them.</param>
/// <param name="Relics">Each relic's card, in the order the run recovered them; none shows an empty tray.</param>
internal sealed record RunEndRelicsModel(string Count, IReadOnlyList<RelicCardModel> Relics);
