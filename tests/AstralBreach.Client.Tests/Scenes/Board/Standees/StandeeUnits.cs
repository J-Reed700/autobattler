using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Tests.Scenes.Board.Standees;

/// <summary>Units for standee tests: <see cref="TestBattle.Unit"/>'s railgunner, changed only as far as a test states.</summary>
internal static class StandeeUnits
{
    /// <summary>A tier 1 railgunner champion of <paramref name="faction"/> with no traits, statuses or shield.</summary>
    public static UnitSnapshot Of(Faction faction) => TestBattle.Unit(1, faction, new HexCoord(0, 0));

    public static UnitSnapshot AsHero(this UnitSnapshot unit) =>
        unit with { Profile = unit.Profile with { IsLegendaryHero = true } };

    public static UnitSnapshot AtTier(this UnitSnapshot unit, int tier) =>
        unit with { Loadout = unit.Loadout with { Tier = tier, VisualStage = PromotionTiers.StageOf(tier) } };

    public static UnitSnapshot WithVisualStage(this UnitSnapshot unit, PromotionStage stage) =>
        unit with { Loadout = unit.Loadout with { VisualStage = stage } };

    public static UnitSnapshot WithTraits(this UnitSnapshot unit, IReadOnlyList<UnitTrait>? traits) =>
        unit with { Profile = unit.Profile with { Traits = traits } };

    public static UnitSnapshot WithStatus(this UnitSnapshot unit, StatusType status, int stacks) =>
        unit with
        {
            Condition = unit.Condition with
            {
                Statuses = new Dictionary<StatusType, int>(unit.Condition.Statuses) { [status] = stacks }
            }
        };

    public static UnitSnapshot Frozen(this UnitSnapshot unit) =>
        unit with { Condition = unit.Condition with { IsFrozen = true } };

    /// <summary><paramref name="unit"/> with <paramref name="shield"/> shield and <paramref name="maxHp"/> max HP.</summary>
    public static UnitSnapshot Shielded(this UnitSnapshot unit, int shield, int maxHp) =>
        unit with
        {
            Condition = unit.Condition with { Shield = shield },
            Stats = unit.Stats with { MaxHp = maxHp }
        };
}
