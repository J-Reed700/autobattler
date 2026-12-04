using AstralBreach.Client.Scenes.UI.CombatLog.Formatters;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Tests.Scenes.UI.CombatLog.Formatters;

public sealed class DamageBreakdownTests
{
    [Fact]
    public void AHitOnShieldAndHpShowsBothPartsAndSaysTheWhole()
    {
        LandedDamage damage = Landed(shield: 6, hp: 9);

        Assert.Equal("[color=#7CB5D1]-6 shd[/color] [color=#C85360]-9 HP[/color]", DamageBreakdown.Markup(damage));
        Assert.Equal("15 (6 shd, 9 HP)", DamageBreakdown.Plain(damage));
    }

    [Fact]
    public void AHitTheShieldTakesWholeShowsOnlyTheShield() =>
        Assert.Equal("[color=#7CB5D1]-6 shd[/color]", DamageBreakdown.Markup(Landed(shield: 6, hp: 0)));

    [Fact]
    public void AHitOnHpAloneShowsOnlyTheHp()
    {
        LandedDamage damage = Landed(shield: 0, hp: 9);

        Assert.Equal("[color=#C85360]-9 HP[/color]", DamageBreakdown.Markup(damage));
        Assert.Equal("9 HP", DamageBreakdown.Plain(damage));
    }

    [Fact]
    public void AHitThatLandsNothingShowsNoHpLost() =>
        Assert.Equal("[color=#C85360]-0 HP[/color]", DamageBreakdown.Markup(Landed(shield: 0, hp: 0)));

    [Theory]
    [InlineData(6)]
    [InlineData(0)]
    public void OnlyAHitThatCostHpIsPutInPlainWords(int shield) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => DamageBreakdown.Plain(Landed(shield, hp: 0)));

    private static LandedDamage Landed(int shield, int hp) =>
        new(shield + hp, shield, hp, DamageType.Kinetic, DamageOrigin.Attack, false, false);
}
