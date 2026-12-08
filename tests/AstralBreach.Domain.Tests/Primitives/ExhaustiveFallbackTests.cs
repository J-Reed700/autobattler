using AstralBreach.Domain.Combat.Abilities.Execution;
using AstralBreach.Domain.Content.Effects.Targeting;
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
}
