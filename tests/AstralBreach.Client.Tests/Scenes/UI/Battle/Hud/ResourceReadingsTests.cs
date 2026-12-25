using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Scenes.UI.Battle;
using AstralBreach.Client.Scenes.UI.Battle.Hud;
using AstralBreach.Client.Tests.Scenes.Board;
using AstralBreach.Domain.Content.Traits;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Tests.Scenes.UI.Battle.Hud;

public sealed class ResourceReadingsTests
{
    private static readonly HexCoord Hex = new(2, 2);

    [Fact]
    public void AQuietBattleShowsNoPills()
    {
        ResourceReadings readings = ResourceReadings.For(TestBattle.With());

        Assert.Equal(new ResourceReadings(Embers: null, Polarity: null), readings);
        Assert.False(readings.AnyShown);
    }

    [Fact]
    public void BankedEmbersShowTheEmberPill()
    {
        BattleSnapshot battle = TestBattle.With();
        battle = battle with { Resources = battle.Resources with { Embers = 2 } };

        Assert.Equal(
            new PillReading(
                "✹ 2 EMBERS",
                BattleTone.ForgeMoltenGold,
                "Persistent Embers: 2\nCarries across Clash Pulses without decaying to pay Ember (✹) costs on Forge cards.\n\nClick to open Codex"),
            ResourceReadings.For(battle).Embers);
    }

    [Fact]
    public void AHandCardThatSpendsOrGrantsEmberShowsThePill()
    {
        CardSnapshot card = TestBattle.Card(CardType.Order, CardTargetRule.None);
        CardSnapshot spends = card with { Cost = card.Cost with { EmberCost = 1 } };
        CardSnapshot grants = card with { Payload = card.Payload with { EmbersGranted = 1 } };

        Assert.Equal("✹ 0 EMBERS", ResourceReadings.For(Holding(spends)).Embers?.Text);
        Assert.Equal("✹ 0 EMBERS", ResourceReadings.For(Holding(grants)).Embers?.Text);
    }

    [Fact]
    public void AFieldedForgeUnitOrSynergyShowsThePill()
    {
        BattleSnapshot synergy = TestBattle.With() with
        {
            Battlefield = new BattlefieldSnapshot([], [new TraitSynergySnapshot(UnitTrait.Forge, 1, 0, 2, TraitBonusTable.For(Faction.Player), TestTraitFigures.For(Faction.Player))], [])
        };

        Assert.NotNull(ResourceReadings.For(TestBattle.With(Carrying(Faction.Player, UnitTrait.Forge))).Embers);
        Assert.NotNull(ResourceReadings.For(synergy).Embers);
    }

    [Fact]
    public void AnEnemysForgeOrASynergyWithNoUnitsShowsNoPill()
    {
        BattleSnapshot empty = TestBattle.With() with
        {
            Battlefield = new BattlefieldSnapshot([], [new TraitSynergySnapshot(UnitTrait.Forge, 0, 0, 2, TraitBonusTable.For(Faction.Player), TestTraitFigures.For(Faction.Player))], [])
        };

        Assert.Null(ResourceReadings.For(TestBattle.With(Carrying(Faction.Enemy, UnitTrait.Forge))).Embers);
        Assert.Null(ResourceReadings.For(empty).Embers);
    }

    [Fact]
    public void ConduitShowsTheSolarPolarity()
    {
        Assert.Equal(
            new PillReading(
                "☀ SOLAR · CONDUIT +2",
                BattleTone.SolarAmber,
                "Polarity: SOLAR · Conduit +2\nRadiant offensive alignment empowering Plasma Burn and Solar abilities.\n\nClick to open Codex"),
            ResourceReadings.For(WithConduit(2, BattlePolarity.Solar)).Polarity);
    }

    [Fact]
    public void ConduitShowsTheUmbralPolarity()
    {
        Assert.Equal(
            new PillReading(
                "☾ UMBRAL · CONDUIT +2",
                BattleTone.UmbralViolet,
                "Polarity: UMBRAL · Conduit +2\nTwilight defensive alignment empowering Shields and Umbral abilities.\n\nClick to open Codex"),
            ResourceReadings.For(WithConduit(2, BattlePolarity.Umbral)).Polarity);
    }

    [Fact]
    public void AnActivePolarityShowsThePillBeforeAnyConduit()
    {
        BattleSnapshot battle = TestBattle.With();
        battle = battle with { Flow = battle.Flow with { IsPolarityActive = true } };
        ResourceReadings readings = ResourceReadings.For(battle);

        Assert.Equal("☀ SOLAR · CONDUIT +0", readings.Polarity?.Text);
        Assert.True(readings.AnyShown);
    }

    private static UnitSnapshot Carrying(Faction faction, UnitTrait trait)
    {
        UnitSnapshot unit = TestBattle.Unit(1, faction, Hex);
        return unit with { Profile = unit.Profile with { Traits = [trait] } };
    }

    private static BattleSnapshot Holding(CardSnapshot card) =>
        TestBattle.With() with { Deck = new DeckSnapshot([card], 0, 0, 0, 0) };

    private static BattleSnapshot WithConduit(int conduit, BattlePolarity polarity)
    {
        BattleSnapshot battle = TestBattle.With();
        return battle with
        {
            Resources = battle.Resources with { Conduit = conduit },
            Flow = battle.Flow with { Polarity = polarity, IsPolarityActive = true }
        };
    }
}
