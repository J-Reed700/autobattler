using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run;

/// <summary>A deck unit card that can still ascend, priced under one tribute.</summary>
/// <param name="CardId">The unit card.</param>
/// <param name="Quote">What the tribute costs to raise this card one tier.</param>
/// <param name="CardSacrifices">The deck cards the tribute can destroy for this card; empty unless the tribute destroys a card.</param>
/// <param name="CanAscendNow">Whether the run can pay the tribute for this card: its resources and an asset to destroy.</param>
public sealed record ForgeAscensionTarget(
    RunCardId CardId,
    ForgeAscensionQuote Quote,
    IReadOnlyList<RunCardId> CardSacrifices,
    bool CanAscendNow);
