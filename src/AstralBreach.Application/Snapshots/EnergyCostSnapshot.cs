using AstralBreach.Domain.Content;

namespace AstralBreach.Application.Snapshots;

/// <summary>
/// The Energy a card costs to play at its upgrade level, as the card rules set it: a fixed
/// <paramref name="EffectiveCost"/>, or for an X-cost card every whole Energy the player has, cast as X plus
/// <paramref name="XBonus"/>.
/// </summary>
public sealed record EnergyCostSnapshot(int EffectiveCost, bool IsXCost, int XBonus)
{
    /// <summary>
    /// Whether this cost is below the Energy <paramref name="card"/> prints, as an upgrade can make it. An X-cost card
    /// prints no fixed cost, and a card that prints 0 can't go lower.
    /// </summary>
    public bool IsBelowPrintedCost(CardDefinition card)
    {
        ArgumentNullException.ThrowIfNull(card);
        return !IsXCost && EffectiveCost < card.Cost.Energy;
    }
}
