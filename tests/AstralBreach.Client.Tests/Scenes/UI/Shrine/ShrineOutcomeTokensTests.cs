using System.Globalization;
using AstralBreach.Client.Scenes.UI.Shrine;
using AstralBreach.Domain.Content;

namespace AstralBreach.Client.Tests.Scenes.UI.Shrine;

public sealed class ShrineOutcomeTokensTests
{
    private static AnomalyChoiceDefinition Purchase => new("Buy", "Bought.", new AnomalyResourceChange(SalvageDelta: -45));

    [Fact]
    public void TheHullComesFirstThenTheMaxHullThenTheSalvage()
    {
        var choice = new AnomalyChoiceDefinition("Bargain", "Done.", new AnomalyResourceChange(SalvageDelta: 20, HpDelta: 8, MaxHpDelta: -5));

        IReadOnlyList<ShrineTokenModel> tokens = ShrineOutcomeTokens.For(choice, affordable: true);

        Assert.Equal(
            [new("+8 HP", ShrineTone.HpGreen), new("-5 MAX HP", ShrineTone.HpRed), new("+20 ◈ SALVAGE", ShrineTone.AccentBrass)],
            tokens);
    }

    [Fact]
    public void ASalvageCostTheRunCanPayIsBrass()
    {
        Assert.Equal([new("-45 ◈ SALVAGE", ShrineTone.AccentBrass)], ShrineOutcomeTokens.For(Purchase, affordable: true));
    }

    [Fact]
    public void ASalvageCostTheRunCannotPayIsRed()
    {
        Assert.Equal([new("-45 ◈ SALVAGE", ShrineTone.HpRed)], ShrineOutcomeTokens.For(Purchase, affordable: false));
    }

    [Fact]
    public void ANegativeChangeIsWrittenWithAnAsciiHyphenInEveryCulture()
    {
        var choice = new AnomalyChoiceDefinition("Toll", "Paid.", new AnomalyResourceChange(SalvageDelta: -45, HpDelta: -10, MaxHpDelta: -5));
        CultureInfo previous = CultureInfo.CurrentCulture;
        // Swedish writes its minus as U+2212.
        CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("sv-SE");
        try
        {
            IReadOnlyList<ShrineTokenModel> tokens = ShrineOutcomeTokens.For(choice, affordable: true);

            Assert.Equal(["-10 HP", "-5 MAX HP", "-45 ◈ SALVAGE"], tokens.Select(token => token.Text));
        }
        finally
        {
            CultureInfo.CurrentCulture = previous;
        }
    }

    [Fact]
    public void GrantsFollowTheResourcesInTheirOwnOrder()
    {
        var choice = new AnomalyChoiceDefinition(
            "Everything",
            "All of it.",
            new AnomalyResourceChange(HpDelta: -10),
            new AnomalyDeckChange(GrantRandomCard: true, UpgradeRandomCard: true, RemoveRandomCard: true),
            new AnomalyLoadoutChange(GrantRandomRelic: true, GrantRandomItem: true));

        IReadOnlyList<ShrineTokenModel> tokens = ShrineOutcomeTokens.For(choice, affordable: true);

        Assert.Equal(
            [
                new("-10 HP", ShrineTone.HpRed),
                new("RANDOM RELIC", ShrineTone.AccentBrass),
                new("CYBERNETIC GEAR", ShrineTone.FluxViolet),
                new("RANDOM CARD", ShrineTone.PlayerAccent),
                new("UPGRADE CARD", ShrineTone.ShieldCyan),
                new("PURGE RANDOM CARD", ShrineTone.EnemyAccent),
            ],
            tokens);
    }

    [Fact]
    public void AChoiceThatChangesNothingListsNoOutcome()
    {
        Assert.Empty(ShrineOutcomeTokens.For(new AnomalyChoiceDefinition("Leave", "Nothing happens."), affordable: true));
    }
}
