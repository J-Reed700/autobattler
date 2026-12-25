using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.Shrine;
using AstralBreach.Client.Tests.Scenes.UI.Armory;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.TestSupport;
using static AstralBreach.Client.Tests.Scenes.UI.Armory.ArmorySamples;

namespace AstralBreach.Client.Tests.Scenes.UI.Shrine;

public sealed class AnomalyShrineMapperTests
{
    private readonly ArmorySamples _samples = new(ShippedContent.Catalog);

    private AnomalyEventDefinition Broker => _samples.Catalog.GetAnomalyEvent(new AnomalyEventDefId("evt_astral_smuggler"));

    [Fact]
    public void AnEventIsShownWithTheCommandersHullAndTheRunsSalvage()
    {
        AnomalyShrineModel model = AnomalyShrineMapper.Map(Shrine(Broker));

        Assert.Equal(HullSalvageMapper.For(60, 75, 120), model.Readout);
        Assert.Equal(Broker.Title, model.Title);
        Assert.Equal(Broker.Description, model.Description);
        Assert.Equal([0, 1, 2], model.Choices.Select(choice => choice.Index));
        Assert.Equal(Broker.Choices.Select(choice => choice.Label), model.Choices.Select(choice => choice.Label));
    }

    [Fact]
    public void ARunWithoutAnActiveAnomalyFailsLoudly()
    {
        RunSnapshot run = Shrine(anomaly: null) with { Phase = RunPhase.MapNavigation };

        InvalidOperationException thrown = Assert.Throws<InvalidOperationException>(() => AnomalyShrineMapper.Map(run));

        Assert.Contains("MapNavigation", thrown.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void AChoiceWithNoRefusalCanBeChosen()
    {
        var choice = new AnomalyChoiceDefinition("Buy", "Bought.", new AnomalyResourceChange(SalvageDelta: -45));

        ShrineChoiceModel model = AnomalyShrineMapper.Choice(new AnomalyChoiceSnapshot(2, choice, Refusal: null, SalvageAffordable: true));

        Assert.Equal(2, model.Index);
        Assert.Equal("Buy", model.Label);
        Assert.True(model.CanChoose);
        Assert.Equal(ShrineChoiceText.Choose, model.Button);
        Assert.Equal(ShrineOutcomeTokens.For(choice, affordable: true), model.Tokens);
    }

    [Fact]
    public void AChoiceRefusedForSalvageNamesTheSalvageItNeeds()
    {
        var choice = new AnomalyChoiceDefinition("Buy", "Bought.", new AnomalyResourceChange(SalvageDelta: -45));

        ShrineChoiceModel model = AnomalyShrineMapper.Choice(
            new AnomalyChoiceSnapshot(0, choice, ShrineChoiceRefusal.InsufficientSalvage, SalvageAffordable: false));

        Assert.False(model.CanChoose);
        Assert.Equal("NEED 45 ◈", model.Button);
        Assert.Equal(ShrineOutcomeTokens.For(choice, affordable: false), model.Tokens);
    }

    [Fact]
    public void AChoiceRefusedAsAlreadyUpgradedIsDisabledWithAllUpgradedLabelAndAffordableSalvageTone()
    {
        var choice = new AnomalyChoiceDefinition(
            "Slide a Card Under the Die",
            "Upgraded.",
            Resources: new AnomalyResourceChange(SalvageDelta: -25),
            Deck: new AnomalyDeckChange(UpgradeRandomCard: true));

        ShrineChoiceModel model = AnomalyShrineMapper.Choice(
            new AnomalyChoiceSnapshot(1, choice, ShrineChoiceRefusal.CardAlreadyUpgraded, SalvageAffordable: true));

        Assert.False(model.CanChoose);
        Assert.Equal(ShrineChoiceText.AllUpgraded, model.Button);
        Assert.Equal(ShrineOutcomeTokens.For(choice, affordable: true), model.Tokens);
        Assert.NotEqual(ShrineOutcomeTokens.For(choice, affordable: false), model.Tokens);
    }

    [Fact]
    public void AnUnknownRefusalThrowsLoudly()
    {
        var choice = new AnomalyChoiceDefinition("Leave", "Left.");

        Assert.Throws<ArgumentOutOfRangeException>(() =>
            AnomalyShrineMapper.Choice(new AnomalyChoiceSnapshot(0, choice, (ShrineChoiceRefusal)999, SalvageAffordable: true)));
    }

    private RunSnapshot Shrine(AnomalyEventDefinition? anomaly)
    {
        RunSnapshot run = _samples.Run(Inventory([]), armory: null);
        AnomalyEventSnapshot? activeEvent = anomaly is null
            ? null
            : new AnomalyEventSnapshot(
                anomaly,
                [.. anomaly.Choices.Select((choice, index) => new AnomalyChoiceSnapshot(index, choice, Refusal: null, SalvageAffordable: true))]);
        return run with { Phase = RunPhase.AnomalyShrine, PhaseState = run.PhaseState with { ActiveEvent = activeEvent } };
    }
}
