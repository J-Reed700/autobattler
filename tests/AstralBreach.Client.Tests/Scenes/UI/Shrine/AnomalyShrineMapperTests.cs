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
    public void AChoiceTheRunCanPayForCanBeChosen()
    {
        var choice = new AnomalyChoiceDefinition("Buy", "Bought.", new AnomalyResourceChange(SalvageDelta: -45));

        ShrineChoiceModel model = AnomalyShrineMapper.Choice(choice, 2, salvage: 45);

        Assert.Equal(2, model.Index);
        Assert.Equal("Buy", model.Label);
        Assert.True(model.Affordable);
        Assert.Equal("CHOOSE", model.Button);
        Assert.Equal(ShrineOutcomeTokens.For(choice, affordable: true), model.Tokens);
    }

    [Fact]
    public void AChoiceOutOfReachNamesTheSalvageItNeeds()
    {
        var choice = new AnomalyChoiceDefinition("Buy", "Bought.", new AnomalyResourceChange(SalvageDelta: -45));

        ShrineChoiceModel model = AnomalyShrineMapper.Choice(choice, 0, salvage: 44);

        Assert.False(model.Affordable);
        Assert.Equal("NEED 45 ◈", model.Button);
        Assert.Equal(ShrineOutcomeTokens.For(choice, affordable: false), model.Tokens);
    }

    private RunSnapshot Shrine(AnomalyEventDefinition? anomaly)
    {
        RunSnapshot run = _samples.Run(Inventory([]), armory: null);
        return run with { Phase = RunPhase.AnomalyShrine, PhaseState = run.PhaseState with { ActiveEvent = anomaly } };
    }
}
