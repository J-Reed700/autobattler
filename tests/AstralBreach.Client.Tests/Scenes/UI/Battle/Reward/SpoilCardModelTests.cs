using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.Battle.Reward;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Infrastructure.Catalogs;
using AstralBreach.TestSupport;

namespace AstralBreach.Client.Tests.Scenes.UI.Battle.Reward;

public sealed class SpoilCardModelTests
{
    private static readonly RelicDefId VoidReaper = new("void_reaper");
    private static readonly ItemDefId ExecutionersEdge = new("item_executioners_edge");

    private readonly JsonContentCatalog _catalog = ShippedContent.Catalog;

    [Fact]
    public void ARelicThePlayerMayTakeAsksToBeClaimed()
    {
        RelicDefinition relic = _catalog.GetRelic(VoidReaper);

        SpoilCardModel card = SpoilCardModel.ForRelic(Open(VoidReaper), relic, MajorSpoilsOffer.Both);

        Assert.Equal(new SpoilCardModel(SpoilKind.Relic, "ELITE RELIC", "RARE", "Void Reaper", relic.Description, "CLAIM RELIC", SpoilState.Open), card);
        Assert.False(card.IsLocked);
    }

    [Fact]
    public void GearThePlayerMayTakeAsksToBeClaimed()
    {
        ItemDefinition item = _catalog.GetItem(ExecutionersEdge);

        SpoilCardModel card = SpoilCardModel.ForItem(Open(ExecutionersEdge), item, MajorSpoilsOffer.AtMostOne);

        Assert.Equal(new SpoilCardModel(SpoilKind.Gear, "CYBERNETIC GEAR", "RARE", "Executioner's Edge", item.Description, "CLAIM GEAR", SpoilState.Open), card);
    }

    [Fact]
    public void ASpoilThePlayerMustChooseAsksToBeChosen()
    {
        Assert.Equal("CHOOSE RELIC", SpoilCardModel.ForRelic(Open(VoidReaper), _catalog.GetRelic(VoidReaper), MajorSpoilsOffer.EitherOne).ButtonText);
        Assert.Equal("CHOOSE GEAR", SpoilCardModel.ForItem(Open(ExecutionersEdge), _catalog.GetItem(ExecutionersEdge), MajorSpoilsOffer.EitherOne).ButtonText);
    }

    [Fact]
    public void AClaimedSpoilIsLocked()
    {
        var claimed = new ClaimableRewardSnapshot<RelicDefId>(VoidReaper, Claimed: true, Forfeited: false);

        SpoilCardModel card = SpoilCardModel.ForRelic(claimed, _catalog.GetRelic(VoidReaper), MajorSpoilsOffer.EitherOne);

        Assert.Equal(("CLAIMED", SpoilState.Claimed, true), (card.ButtonText, card.State, card.IsLocked));
    }

    [Fact]
    public void AForfeitedSpoilIsLocked()
    {
        var forfeited = new ClaimableRewardSnapshot<ItemDefId>(ExecutionersEdge, Claimed: false, Forfeited: true);

        SpoilCardModel card = SpoilCardModel.ForItem(forfeited, _catalog.GetItem(ExecutionersEdge), MajorSpoilsOffer.EitherOne);

        Assert.Equal(("FORFEITED", SpoilState.Forfeited, true), (card.ButtonText, card.State, card.IsLocked));
    }

    private static ClaimableRewardSnapshot<TId> Open<TId>(TId id) => new(id, Claimed: false, Forfeited: false);
}
