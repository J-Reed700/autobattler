using AstralBreach.Domain.Content.Effects.Targeting;

namespace AstralBreach.Domain.Content.Effects.Actions;

/// <summary>
/// Drains up to ManaDrained mana from the target and gives the drained amount (at least MinimumGrant) to each
/// of the Recipients allies with a mana pool nearest RecipientsNear.
/// </summary>
public sealed record SiphonManaAction(
    int ManaDrained,
    double MinimumGrant,
    int Recipients,
    HexPoint RecipientsNear) : UnitAction;
