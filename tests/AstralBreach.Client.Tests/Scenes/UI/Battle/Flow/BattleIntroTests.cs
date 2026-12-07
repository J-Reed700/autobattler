using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Scenes.UI;
using AstralBreach.Client.Scenes.UI.Battle;
using AstralBreach.Client.Scenes.UI.Battle.Flow;
using AstralBreach.Client.Scenes.UI.Battle.Juice;
using AstralBreach.Client.Tests.Scenes.Board;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Tests.Scenes.UI.Battle.Flow;

public sealed class BattleIntroTests
{
    private static readonly HexCoord Hex = new(3, 3);

    [Fact]
    public void ABattleOpensByNamingItsEncounter()
    {
        BattleIntro intro = BattleIntro.For(TestBattle.With());

        Assert.Equal(new BattleIntro("Entered Test Encounter.", IsBossFight: false, Boss: null), intro);
        Assert.Equal(CommanderBarkOverlay.BarkTrigger.BattleStart, intro.Bark);
        Assert.Null(intro.Callout);
    }

    [Fact]
    public void ABossEncounterOpensAsABossFight()
    {
        BattleSnapshot battle = TestBattle.With();
        battle = battle with { Encounter = battle.Encounter with { IsBoss = true } };

        BattleIntro intro = BattleIntro.For(battle);

        Assert.True(intro.IsBossFight);
        Assert.Null(intro.Boss);
        Assert.Equal(CommanderBarkOverlay.BarkTrigger.BossStart, intro.Bark);
        Assert.Equal(new MomentCue("BOSS CONTACT", BattleTone.EnemyAccent), intro.Callout);
    }

    [Fact]
    public void AnEnemyBossOnTheFieldIsAnnouncedAtTheStart()
    {
        UnitSnapshot boss = TestBattle.Unit(1, Faction.Enemy, Hex).AsClass(UnitClass.Boss).AsDefinition("obsidian_warden");

        BattleSnapshot battle = TestBattle.With(boss);

        BattleIntro intro = BattleIntro.For(battle with { Encounter = battle.Encounter with { IsBoss = true } });

        Assert.True(intro.IsBossFight);
        Assert.Equal(new BossArrival(new UnitDefId("obsidian_warden"), "Test Unit", PromotionStage.Base), intro.Boss);
        Assert.Equal(CommanderBarkOverlay.BarkTrigger.BossStart, intro.Bark);
        Assert.Equal(MomentCue.BossContact, intro.Callout);
    }

    [Fact]
    public void ABossOnThePlayersSideIsNoBossFight()
    {
        UnitSnapshot ally = TestBattle.Unit(1, Faction.Player, Hex).AsClass(UnitClass.Boss);

        BattleIntro intro = BattleIntro.For(TestBattle.With(ally));

        Assert.False(intro.IsBossFight);
        Assert.Null(intro.Boss);
    }

    [Fact]
    public void AnEscalatedBossCarriesItsVisualStageIntoTheOpeningArrival()
    {
        UnitSnapshot boss = TestBattle.Unit(1, Faction.Enemy, Hex).AsClass(UnitClass.Boss).AsDefinition("obsidian_warden");
        boss = boss with { Loadout = boss.Loadout with { VisualStage = PromotionStage.Apex } };

        BattleSnapshot battle = TestBattle.With(boss) with { Encounter = TestBattle.With().Encounter with { IsBoss = true } };
        BattleIntro intro = BattleIntro.For(battle);

        Assert.Equal(new BossArrival(new UnitDefId("obsidian_warden"), "Test Unit", PromotionStage.Apex), intro.Boss);
    }
}
