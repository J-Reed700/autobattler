using AstralBreach.Domain.Primitives;
using AstralBreach.TestSupport;

namespace AstralBreach.Domain.Tests.Run.Rooms;

/// <summary>A payment holds the asset its tribute demands and nothing else, so no payment is built that can't be made.</summary>
public sealed class ForgeAscensionPaymentTests
{
    private static readonly GearSacrificeTarget Gear = GearSacrificeTarget.FromStash(new ItemDefId("item_plating"));

    private static readonly RelicDefId Relic = new("relic_found");

    [Theory]
    [InlineData(ForgeAscensionTributeKind.AstralBullion, true)]
    [InlineData(ForgeAscensionTributeKind.BloodTithe, true)]
    [InlineData(ForgeAscensionTributeKind.UnitCannibalize, false)]
    [InlineData(ForgeAscensionTributeKind.OverclockedPurge, false)]
    [InlineData(ForgeAscensionTributeKind.TacticalLiquidation, false)]
    [InlineData(ForgeAscensionTributeKind.GearSmelt, false)]
    [InlineData(ForgeAscensionTributeKind.RelicOffering, false)]
    public void ATributeDestroysNothingExactlyWhenItDemandsNoSacrifice(ForgeAscensionTributeKind tribute, bool destroysNothing) =>
        Assert.Equal(destroysNothing, ForgeAscensionTributeKinds.DestroysNothing(tribute));

    [Theory]
    [InlineData(ForgeAscensionTributeKind.AstralBullion, ForgeSacrificeKind.None)]
    [InlineData(ForgeAscensionTributeKind.BloodTithe, ForgeSacrificeKind.None)]
    [InlineData(ForgeAscensionTributeKind.UnitCannibalize, ForgeSacrificeKind.Card)]
    [InlineData(ForgeAscensionTributeKind.OverclockedPurge, ForgeSacrificeKind.Card)]
    [InlineData(ForgeAscensionTributeKind.TacticalLiquidation, ForgeSacrificeKind.Card)]
    [InlineData(ForgeAscensionTributeKind.GearSmelt, ForgeSacrificeKind.Gear)]
    [InlineData(ForgeAscensionTributeKind.RelicOffering, ForgeSacrificeKind.Relic)]
    public void EachTributeDemandsItsOwnKindOfSacrifice(ForgeAscensionTributeKind tribute, ForgeSacrificeKind demanded)
    {
        Assert.Equal(demanded, ForgeAscensionTributeKinds.SacrificeOf(tribute));
        Assert.Equal(demanded, Pay(tribute, demanded).Sacrifice.Kind);
    }

    [Theory]
    [InlineData(ForgeAscensionTributeKind.AstralBullion, ForgeSacrificeKind.Card)]
    [InlineData(ForgeAscensionTributeKind.BloodTithe, ForgeSacrificeKind.Relic)]
    [InlineData(ForgeAscensionTributeKind.UnitCannibalize, ForgeSacrificeKind.None)]
    [InlineData(ForgeAscensionTributeKind.OverclockedPurge, ForgeSacrificeKind.Gear)]
    [InlineData(ForgeAscensionTributeKind.TacticalLiquidation, ForgeSacrificeKind.Relic)]
    [InlineData(ForgeAscensionTributeKind.GearSmelt, ForgeSacrificeKind.None)]
    [InlineData(ForgeAscensionTributeKind.GearSmelt, ForgeSacrificeKind.Card)]
    [InlineData(ForgeAscensionTributeKind.RelicOffering, ForgeSacrificeKind.Gear)]
    public void ATributeIsNeverPaidWithAnotherKindOfSacrifice(ForgeAscensionTributeKind tribute, ForgeSacrificeKind supplied)
    {
        Assert.Throws<ArgumentException>(() => Pay(tribute, supplied));
    }

    [Fact]
    public void ThePaymentKeepsItsTributeAndSacrifice()
    {
        ForgeAscensionPayment payment = ForgeAscensionPayments.WithCard(ForgeAscensionTributeKind.UnitCannibalize, new RunCardId(4));

        Assert.Equal(ForgeAscensionTributeKind.UnitCannibalize, payment.Tribute);
        Assert.Equal(ForgeSacrifice.OfCard(new RunCardId(4)), payment.Sacrifice);
    }

    [Fact]
    public void GearSacrificeRefusesNullTarget() =>
        Assert.Throws<ArgumentNullException>(() => ForgeSacrifice.OfGear(null!));

    private static ForgeAscensionPayment Pay(ForgeAscensionTributeKind tribute, ForgeSacrificeKind supplied) => supplied switch
    {
        ForgeSacrificeKind.None => ForgeAscensionPayment.ResourceOnly(tribute),
        ForgeSacrificeKind.Card => ForgeAscensionPayments.WithCard(tribute, new RunCardId(1)),
        ForgeSacrificeKind.Gear => ForgeAscensionPayments.WithGear(tribute, Gear),
        ForgeSacrificeKind.Relic => ForgeAscensionPayments.WithRelic(tribute, Relic),
        _ => throw new ArgumentOutOfRangeException(nameof(supplied), supplied, "Unknown sacrifice kind.")
    };
}
