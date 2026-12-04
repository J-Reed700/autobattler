using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Scenes.Board.Lighting;
using AstralBreach.Domain.Content.Traits;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Tests.Scenes.Board.Lighting;

public sealed class PolarityPresenceTests
{
    private readonly UnitSnapshot _eclipse = Eclipse(TestBattle.Unit(1, Faction.Player, new HexCoord(2, 2)));

    [Fact]
    public void ABattleWithNoConduitOrEclipseHasNoPolarity()
    {
        Assert.False(PolarityPresence.IsActive(TestBattle.With(TestBattle.Unit(1, Faction.Player, new HexCoord(2, 2)))));
    }

    [Fact]
    public void ConduitBringsPolarityIntoPlay()
    {
        BattleSnapshot battle = TestBattle.With();

        Assert.True(PolarityPresence.IsActive(battle with { Resources = battle.Resources with { Conduit = 1 } }));
    }

    [Theory]
    [InlineData(Faction.Player, true)]
    [InlineData(Faction.Enemy, false)]
    public void OnlyThePlayersEclipseUnitsBringPolarityIntoPlay(Faction faction, bool isActive)
    {
        Assert.Equal(isActive, PolarityPresence.IsActive(TestBattle.With(_eclipse with { Faction = faction })));
    }

    [Theory]
    [InlineData(1, true)]
    [InlineData(0, false)]
    public void AnEclipseTraitBringsPolarityIntoPlayOnceAUnitCountsTowardIt(int uniqueUnitCount, bool isActive)
    {
        BattleSnapshot battle = TestBattle.With();
        var trait = new TraitSynergySnapshot(UnitTrait.Eclipse, uniqueUnitCount, ActiveTier: 0, NextThreshold: 2, Bonuses: TraitBonusTable.For(Faction.Player), Figures: TestTraitFigures.For(Faction.Player));

        Assert.Equal(isActive, PolarityPresence.IsActive(battle with { Battlefield = battle.Battlefield with { ActiveTraits = [trait] } }));
    }

    private static UnitSnapshot Eclipse(UnitSnapshot unit) => unit with { Profile = unit.Profile with { Traits = [UnitTrait.Eclipse] } };
}
