using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Primitives;
using static AstralBreach.Client.Tests.Presentation.TestDeckCards;

namespace AstralBreach.Client.Tests.Presentation;

public sealed class SalvageCacheTextTests
{
    [Fact]
    public void OffersTheSalvageAndAnUpgradeWithTheChangesItCouldMake()
    {
        IReadOnlyList<RunCardSnapshot> deck = [Costly, Free, XCost, Upgraded];

        Assert.Equal("SALVAGE & CALIBRATION", SalvageCacheText.Eyebrow(deck));
        Assert.Equal("Heavy Salvage Cache + Card Upgrade", SalvageCacheText.MapPreviewName(deck));
        Assert.Equal("+40 ◈ SALVAGE + UPGRADE 1 RANDOM CARD", SalvageCacheText.Headline(40, deck));
        Assert.Equal(
            "Inject +40 Salvage into your operational reserves and calibrate 1 random unupgraded schematic in your deck (-1 ⚡ or cost stays 0 ⚡ or X+1 ⚡).",
            SalvageCacheText.Description(40, deck));
    }

    [Fact]
    public void OffersTheSalvageAloneOnceNoCardCanTakeAnUpgrade()
    {
        IReadOnlyList<RunCardSnapshot> deck = [Upgraded, Upgraded with { RunCardId = new RunCardId(5) }];

        Assert.Equal("SALVAGE", SalvageCacheText.Eyebrow(deck));
        Assert.Equal("Heavy Salvage Cache", SalvageCacheText.MapPreviewName(deck));
        Assert.Equal("+40 ◈ SALVAGE", SalvageCacheText.Headline(40, deck));
        Assert.Equal(
            "Inject +40 Salvage into your operational reserves. Every schematic in your deck is already upgraded.",
            SalvageCacheText.Description(40, deck));
    }
}
