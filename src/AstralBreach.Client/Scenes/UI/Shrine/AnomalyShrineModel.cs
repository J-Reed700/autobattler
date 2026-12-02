using AstralBreach.Client.Presentation;

namespace AstralBreach.Client.Scenes.UI.Shrine;

/// <summary>What the anomaly shrine shows: the readouts, the anomaly's title and narrative, and its choices.</summary>
/// <param name="Readout">The hull and Salvage readouts.</param>
/// <param name="Title">The anomaly's title, or the dormant shrine's.</param>
/// <param name="Description">The anomaly's narrative, with its glossary terms.</param>
/// <param name="Choices">The anomaly's choices, in its order; none once the anomaly has dissipated.</param>
internal sealed record AnomalyShrineModel(
    HullSalvageModel Readout,
    string Title,
    string Description,
    IReadOnlyList<ShrineChoiceModel> Choices);
