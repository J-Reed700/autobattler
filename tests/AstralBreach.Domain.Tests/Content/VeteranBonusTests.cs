using AstralBreach.Domain.Content.Promotions;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Tests.Content;

/// <summary>What each archetype's veteran bonus is made of: a whole amount, or a fraction, never both.</summary>
public sealed class VeteranBonusTests
{
    [Theory]
    [InlineData(MovementArchetype.Bulwark, VeteranBonusKind.Thorns, 6, 0.0)]
    [InlineData(MovementArchetype.Vanguard, VeteranBonusKind.Leech, 0, 0.12)]
    [InlineData(MovementArchetype.Skirmisher, VeteranBonusKind.Range, 1, 0.0)]
    [InlineData(MovementArchetype.PhaseStalker, VeteranBonusKind.ExecuteThreshold, 0, 0.15)]
    [InlineData(MovementArchetype.Swarm, VeteranBonusKind.Haste, 0, 0.15)]
    [InlineData(MovementArchetype.Anchor, VeteranBonusKind.MaxHp, 25, 0.0)]
    public void EachArchetypeGivesAWholeAmountOrAFractionNotBoth(MovementArchetype archetype, VeteranBonusKind kind, int whole, double fraction)
    {
        VeteranBonus bonus = VeteranBonus.For(archetype);

        Assert.Equal(kind, bonus.Kind);
        Assert.Equal(whole != 0, bonus.IsWhole);
        if (bonus.IsWhole)
        {
            Assert.Equal(whole, bonus.Whole);
        }
        else
        {
            Assert.Equal(fraction, bonus.Fraction);
        }
    }

    [Fact]
    public void AFractionBonusHasNoWholeAmountToRead()
    {
        VeteranBonus bonus = VeteranBonus.For(MovementArchetype.Vanguard);

        Assert.Throws<InvalidOperationException>(() => bonus.Whole);
    }

    [Fact]
    public void AWholeBonusHasNoFractionToRead()
    {
        VeteranBonus bonus = VeteranBonus.For(MovementArchetype.Bulwark);

        Assert.Throws<InvalidOperationException>(() => bonus.Fraction);
    }
}
