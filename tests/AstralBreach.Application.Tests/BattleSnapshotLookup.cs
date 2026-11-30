using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Tests;

/// <summary>Finds the one card or unit a test is talking about in a <see cref="BattleSnapshot"/>.</summary>
internal static class BattleSnapshotLookup
{
    /// <summary>The first card in <paramref name="snapshot"/>'s hand whose definition is <paramref name="cardId"/>.</summary>
    public static CardSnapshot HandCard(BattleSnapshot snapshot, CardDefId cardId) =>
        snapshot.Deck.Hand.First(c => c.DefId == cardId);

    public static UnitSnapshot Unit(BattleSnapshot snapshot, UnitId unitId) =>
        Assert.Single(snapshot.Battlefield.Units, u => u.Id == unitId);

    /// <summary>The player's commander, which every test battle has exactly one of.</summary>
    public static UnitSnapshot PlayerCommander(BattleSnapshot snapshot) =>
        Assert.Single(
            snapshot.Battlefield.Units,
            u => u.Faction == Faction.Player && u.Profile.UnitClass == UnitClass.Commander);
}
