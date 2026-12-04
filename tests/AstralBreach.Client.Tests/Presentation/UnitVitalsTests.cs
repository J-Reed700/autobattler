using AstralBreach.Client.Presentation;
using AstralBreach.Client.Tests.Scenes.Board.Standees;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Tests.Presentation;

public sealed class UnitVitalsTests
{
    [Fact]
    public void AShieldIsAShareOfMaxHpHeldAtOne()
    {
        Assert.Equal(0.25f, UnitVitals.ShieldRatio(StandeeUnits.Of(Faction.Player).Shielded(5, 20)));
        Assert.Equal(1.0f, UnitVitals.ShieldRatio(StandeeUnits.Of(Faction.Player).Shielded(30, 20)));
    }

    [Fact]
    public void AUnitWithNoMaxHpHasNoBars()
    {
        var unit = StandeeUnits.Of(Faction.Player).Shielded(5, 0);

        Assert.Equal(0.0f, UnitVitals.ShieldRatio(unit));
        Assert.Equal(0.0f, UnitVitals.HpRatio(unit));
    }
}
