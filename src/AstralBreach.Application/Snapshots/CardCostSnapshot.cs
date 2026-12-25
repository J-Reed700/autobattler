using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Snapshots;

/// <summary>
/// What playing a card costs, its <paramref name="Energy"/> at its upgrade level and its <paramref name="EmberCost"/>,
/// whether the player can pay each resource, and the Domain's <paramref name="Refusal"/> (<see cref="BattleCommandError.None"/>
/// when payable, checking Energy/X-cost, Embers, and Commander health in order).
/// </summary>
public sealed record CardCostSnapshot(
    EnergyCostSnapshot Energy,
    int EmberCost,
    bool HasEnoughEnergy,
    bool HasEnoughEmbers,
    bool CanPayHealthCost,
    BattleCommandError Refusal)
{
    /// <summary>Whether the player can pay every cost of the card now (Energy, Embers, and Commander health).</summary>
    public bool IsAffordable => Refusal == BattleCommandError.None;
}
