using AstralBreach.Domain.Combat.Abilities.Execution;
using AstralBreach.Domain.Content.Effects.Targeting;
using AstralBreach.Domain.Content.Promotions;
using AstralBreach.Domain.Content.Traits;
using AstralBreach.Domain.Meta;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Spatial;
using AstralBreach.Domain.Tests.Combat;

namespace AstralBreach.Domain.Tests.Primitives;

public sealed class ExhaustiveFallbackTests
{
    [Fact]
    public void UndefinedFactionAndTargetSideThrowArgumentOutOfRangeException()
    {
        var unknownFaction = (Faction)99;
        var unknownSide = (TargetSide)99;

        var grid = new BattlefieldGrid(BattlefieldLayout.Standard7x6);
        Assert.Throws<ArgumentOutOfRangeException>(() => grid.IsInStartingZone(unknownFaction, HexCoord.FromOffset(0, 0)));

        var context = new EffectContext(new MiniCombatContext(), null, Faction.Player, null, null, null, 0);
        Assert.Throws<ArgumentOutOfRangeException>(() => context.FactionOf(unknownSide));
    }

    [Fact]
    public void GuardsRejectUndefinedEnumsDefaultVeteranBonusAndInvalidInputs()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => ((DamageOrigin)99).IsBlight());
        Assert.Throws<ArgumentOutOfRangeException>(() => new TieredBonus<int>(0, 1, 2).At(-1));
        Assert.Throws<ArgumentOutOfRangeException>(() => new TieredBonus<int>(0, 1, 2).At(3));
        Assert.Throws<InvalidOperationException>(() => default(VeteranBonus).IsWhole);
        Assert.Throws<ArgumentOutOfRangeException>(() => PromotionTiers.IsApexTier(0));
        Assert.Throws<ArgumentOutOfRangeException>(() => BattleTempo.Ticks(-0.5));
        Assert.Throws<ArgumentOutOfRangeException>(() => BattleTempo.Ticks(double.NaN));
        Assert.Throws<ArgumentOutOfRangeException>(() => BattleTempo.Ticks(double.PositiveInfinity));
        Assert.Throws<ArgumentOutOfRangeException>(() => RunScoreCalculator.GradeFor(-1));
        Assert.Throws<ArgumentOutOfRangeException>(() => MetaProfile.Empty.ClearCosmetic(new CommanderDefId("cmd_test"), (CosmeticSlot)99));
    }
}
