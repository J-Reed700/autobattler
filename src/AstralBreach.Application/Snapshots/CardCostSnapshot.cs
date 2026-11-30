namespace AstralBreach.Application.Snapshots;

/// <summary>
/// What playing a card costs right now, after upgrades and enchantments, and whether the player can pay it now: in
/// Energy an X-cost card needs an X above zero and any other card its effective cost, and every card needs its Stars.
/// </summary>
public sealed record CardCostSnapshot(
    int EffectiveCost,
    bool IsXCost,
    int StarCost,
    bool HasEnoughEnergy,
    bool HasEnoughStars)
{
    /// <summary>Whether the player can pay for the card now, in both Energy and Stars.</summary>
    public bool IsAffordable => HasEnoughEnergy && HasEnoughStars;
}
