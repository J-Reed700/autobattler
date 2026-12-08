using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.TestSupport;

namespace AstralBreach.Application.Tests;

/// <summary>A commander shown outside a battle reads exactly as the battle's own snapshot of the commander does.</summary>
public sealed class CommanderPreviewTests
{
    [Fact]
    public void PreviewMapsTheCommanderTheWayABattleSnapshotDoes()
    {
        CommanderDefinition vaelis = ShippedContent.Catalog.GetCommander(new CommanderDefId("vaelis"));
        BattleSession session = new BattleFactory(ShippedContent.Catalog).CreateBattle(
            TestHelpers.VaelisSetup(TestHelpers.SkirmishEncounterId));
        UnitSnapshot inBattle = session.GetSnapshot().Battlefield.Units
            .Single(unit => unit.Faction == Faction.Player && unit.Profile.UnitClass == UnitClass.Commander);

        UnitSnapshot preview = CommanderPreview.Of(vaelis, ShippedContent.Catalog);
        UnitDefinition definition = ShippedContent.Catalog.GetUnit(vaelis.UnitDefId);

        Assert.Equal(
            (definition.BaseStats.MaxHp, definition.BaseStats.Mana.Max, definition.BaseStats.Offense.Attack, definition.BaseStats.Offense.Flux, definition.BaseStats.Armor),
            (preview.Stats.MaxHp, preview.Stats.MaxMana, preview.Stats.Attack, preview.Stats.Flux, preview.Stats.Armor));

        Assert.Equal(inBattle.Profile, preview.Profile);
        Assert.Equal(inBattle.Stats, preview.Stats);
        Assert.Equal(inBattle.Loadout.Tier, preview.Loadout.Tier);
        Assert.Equal(inBattle.Loadout.TierBaseline, preview.Loadout.TierBaseline);
        Assert.Equal(preview.Stats.MaxHp, preview.Condition.CurrentHp);
        Assert.Equal(inBattle.Condition.Mana, preview.Condition.Mana);
        Assert.Equal(inBattle.Condition.Shield, preview.Condition.Shield);
        Assert.Empty(preview.Condition.Statuses);
        Assert.Null(preview.Condition.BossPhase);
        Assert.False(preview.Condition.CanReposition);
        Assert.Equal(Faction.Player, preview.Faction);
    }

    [Fact]
    public void ThePreviewStandsOnTheOriginHex()
    {
        CommanderDefinition vaelis = ShippedContent.Catalog.GetCommander(new CommanderDefId("vaelis"));

        Assert.Equal(new HexCoord(0, 0), CommanderPreview.Of(vaelis, ShippedContent.Catalog).Position);
    }
}
