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
    public void AHitTheShieldTakesWholeShowsOnlyTheShield()
    {
        LandedDamage damage = Landed(shield: 6, hp: 0);

        Assert.Equal("[color=#7CB5D1]-6 shd[/color]", DamageBreakdown.Markup(damage));
        Assert.Equal("6 shd", DamageBreakdown.Plain(damage));
    }

    [Fact]
    public void AHitOnHpAloneShowsOnlyTheHp()
    {
        LandedDamage damage = Landed(shield: 0, hp: 9);

        Assert.Equal("[color=#C85360]-9 HP[/color]", DamageBreakdown.Markup(damage));
        Assert.Equal("9 HP", DamageBreakdown.Plain(damage));
    }

    [Fact]
    public void AHitThatLandsNothingShowsNoHpLost()
    {
        LandedDamage damage = Landed(shield: 0, hp: 0);

        Assert.Equal("[color=#C85360]-0 HP[/color]", DamageBreakdown.Markup(damage));
        Assert.Equal("0 HP", DamageBreakdown.Plain(damage));
    }

    private static LandedDamage Landed(int shield, int hp) =>
        new(shield + hp, shield, hp, DamageType.Kinetic, IsAbilityDamage: false);
}
