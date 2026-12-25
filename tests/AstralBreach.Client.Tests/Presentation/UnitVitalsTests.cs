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

    [Fact]
    public void ManaRatioTracksFillClampedBetweenZeroAndOne()
    {
        var unit = StandeeUnits.Of(Faction.Player).Shielded(0, 20);
        Assert.Equal(0.0f, UnitVitals.ManaRatio(unit with { Stats = unit.Stats with { MaxMana = 0 }, Condition = unit.Condition with { Mana = 5.0 } }));
        Assert.Equal(0.5f, UnitVitals.ManaRatio(unit with { Stats = unit.Stats with { MaxMana = 10 }, Condition = unit.Condition with { Mana = 5.0 } }));
        Assert.Equal(1.0f, UnitVitals.ManaRatio(unit with { Stats = unit.Stats with { MaxMana = 10 }, Condition = unit.Condition with { Mana = 25.0 } }));
        Assert.Equal(0.0f, UnitVitals.ManaRatio(unit with { Stats = unit.Stats with { MaxMana = 10 }, Condition = unit.Condition with { Mana = -2.0 } }));
    }
}
