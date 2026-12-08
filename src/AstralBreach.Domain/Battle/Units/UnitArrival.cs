using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Battle.Units;

/// <summary>
/// A unit about to enter the battle: what it is, whose side it fights for and where it stands, the card it was played
/// from, the HP it arrives with when it is not at full health, the Max HP the run has given it when it has one, as only
/// the commander has, and the doctrine triggers it bears.
/// </summary>
internal sealed record UnitArrival(
    UnitDefinition Definition,
    Faction Faction,
    HexCoord Position,
    CardInstanceId? SourceCardId,
    int? StartingHp,
    int? RunMaxHp)
{
    /// <summary>The triggers of the encounter's doctrine, which only its bearer arrives with.</summary>
    public IReadOnlyList<TriggerDefinition> DoctrineTriggers { get; init; } = [];

    /// <summary>The promotion tier the unit arrives at.</summary>
    public int StartingTier { get; init; } = PromotionTiers.Base;

    /// <summary>
    /// Whether each tier the unit starts at brings its unlock, put into play after the unit's innate and doctrine
    /// triggers, as a promotion in battle would. A deployed card's tier is part of its permanent loadout, so it does; an
    /// enemy's tier is its encounter's scaling, which the shipped content is tuned without unlocks.
    /// </summary>
    public bool CarriesTierUnlocks => SourceCardId is not null;

    /// <summary>A unit that enters at full health from no card: an enemy, a summon or a construct.</summary>
    public static UnitArrival Fresh(UnitDefinition definition, Faction faction, HexCoord position) =>
        new(definition, faction, position, SourceCardId: null, StartingHp: null, RunMaxHp: null);

    /// <summary>A unit the player deploys from <paramref name="sourceCardId"/>, at full health and at the card's starting tier.</summary>
    public static UnitArrival FromCard(
        UnitDefinition definition, Faction faction, HexCoord position, CardInstanceId sourceCardId, int startingTier) =>
        new(definition, faction, position, sourceCardId, StartingHp: null, RunMaxHp: null) { StartingTier = startingTier };
}
