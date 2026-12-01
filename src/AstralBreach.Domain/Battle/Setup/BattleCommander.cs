using AstralBreach.Domain.Content;

namespace AstralBreach.Domain.Battle.Setup;

/// <summary>
/// The player's commander as it enters a battle: its unit, the HP it carries in, the Max HP the run has given it
/// (null when the unit's own Max HP applies) and the items it has equipped.
/// </summary>
public sealed record BattleCommander(
    UnitDefinition Definition,
    int StartingHp,
    int? RunMaxHp,
    IReadOnlyList<ItemDefinition> Items)
{
    public UnitDefinition Definition { get; } = Definition ?? throw new ArgumentNullException(nameof(Definition));

    /// <summary>The Max HP the run has given the commander, which is at least 1, as every unit's is.</summary>
    public int? RunMaxHp { get; } = RunMaxHp is null or >= 1
        ? RunMaxHp
        : throw new ArgumentOutOfRangeException(nameof(RunMaxHp), RunMaxHp, "A Max HP is at least 1.");

    public IReadOnlyList<ItemDefinition> Items { get; } = Items ?? throw new ArgumentNullException(nameof(Items));
}
