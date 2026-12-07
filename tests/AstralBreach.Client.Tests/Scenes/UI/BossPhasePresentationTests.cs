using AstralBreach.Application.Snapshots;
using AstralBreach.Audio.Cues;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.Barks;
using AstralBreach.Client.Scenes.UI.Battle;
using AstralBreach.Client.Scenes.UI.Battle.Hud;
using AstralBreach.Client.Scenes.UI.Battle.Juice;
using AstralBreach.Client.Scenes.UI.CombatLog;
using AstralBreach.Client.Scenes.UI.CombatLog.Formatters;
using AstralBreach.Client.Scenes.UI.Inspector;
using AstralBreach.Client.Tests.Scenes.Board;
using AstralBreach.Client.Tests.Scenes.UI.Battle.Juice;
using AstralBreach.Client.Tests.Scenes.UI.CombatLog;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;
using AstralBreach.Infrastructure.Catalogs;
using AstralBreach.TestSupport;

namespace AstralBreach.Client.Tests.Scenes.UI;

public sealed class BossPhasePresentationTests
{
    private readonly JsonContentCatalog _catalog = ShippedContent.Catalog;

    [Fact]
    public void EveryDefinedPhaseOfEveryShippedBossHasNonBlankTauntsAndUnknownThrows()
    {
        foreach (UnitDefinition boss in _catalog.Units.Values.Where(u => u.Profile.UnitClass == UnitClass.Boss))
        {
            for (int i = 0; i < boss.Kit.Phases.Count; i++)
            {
                var lines = BossPhaseTaunts.For(boss.Id, i + 2);
                Assert.NotEmpty(lines);
                Assert.DoesNotContain(lines, string.IsNullOrWhiteSpace);
            }
        }

        Assert.Throws<KeyNotFoundException>(() => BossPhaseTaunts.For(new UnitDefId("unknown_boss"), 2));
    }

    [Fact]
    public void BossPhaseBadgesReflectsOpeningAndEscalatedPhases()
    {
        var p1 = new BossPhaseSnapshot(1, 2, ActivePhaseName: null, 0.60, "Breach Lockdown", [0.60]);
        UnitSnapshot boss1 = TestBattle.Unit(9, Faction.Enemy, new HexCoord(5, 2)).AsClass(UnitClass.Boss);
        boss1 = boss1 with { Condition = boss1.Condition with { BossPhase = p1 } };

        EncounterBadge? badge1 = BossPhaseBadges.Of(TestBattle.With(boss1));
        Assert.NotNull(badge1);
        Assert.Equal("PHASE 1/2", badge1.Text);
        Assert.Equal(BattleTone.AccentBrass, badge1.Tone);
        Assert.Contains("60% HP", badge1.Tooltip);

        var p2 = new BossPhaseSnapshot(2, 2, ActivePhaseName: "Breach Lockdown", null, null, [0.60]);
        UnitSnapshot boss2 = boss1 with { Condition = boss1.Condition with { BossPhase = p2 } };
        EncounterBadge? badge2 = BossPhaseBadges.Of(TestBattle.With(boss2));
        Assert.NotNull(badge2);
        Assert.Equal("PHASE 2/2 · BREACH LOCKDOWN", badge2.Text);
        Assert.Equal(BattleTone.EnemyAccent, badge2.Tone);
        Assert.Contains("Final phase active", badge2.Tooltip);
    }

    [Fact]
    public void BossPhaseShiftedJuiceSignalsCalloutWaveHornPolaritySfxAndTaunt()
    {
        var wardenId = new UnitDefId("obsidian_warden");
        var juices = new Juices();
        JuicePlan plan = juices.Plan(
            TestBattle.With(),
            new BossPhaseShiftedEvent(25, new UnitId(9), wardenId, PhaseNumber: 2, "Breach Lockdown", SurgedWaveCount: 2, OrderedTargetId: null));

        Assert.Equal(new MomentCue("PHASE 2 · BREACH LOCKDOWN", BattleTone.EnemyAccent), plan.Callout);
        Assert.Equal(new BossArrival(wardenId, "Obsidian Warden", PromotionStage.Base, PhaseNumber: 2), plan.BossTaunt);
        Assert.Equal<SfxCueId>([SfxCueId.WaveHorn, SfxCueId.PolarityShift], plan.Sounds);
    }

    [Fact]
    public void BossPhaseShiftedJuiceAndBarkCuePropagateBossVisualStage()
    {
        var wardenId = new UnitDefId("obsidian_warden");
        UnitSnapshot boss = TestBattle.Unit(9, Faction.Enemy, new HexCoord(5, 2)).AsClass(UnitClass.Boss).AsDefinition("obsidian_warden");
        boss = boss with { Loadout = boss.Loadout with { VisualStage = PromotionStage.Apex } };
        var juices = new Juices();

        JuicePlan plan = juices.Plan(
            TestBattle.With(boss),
            new BossPhaseShiftedEvent(25, new UnitId(9), wardenId, PhaseNumber: 2, "Breach Lockdown", SurgedWaveCount: 1, OrderedTargetId: null));

        Assert.Equal(new BossArrival(wardenId, "Obsidian Warden", PromotionStage.Apex, PhaseNumber: 2), plan.BossTaunt);
        BarkCue cue = BarkCues.ForBoss(wardenId, PromotionStage.Apex, "Obsidian Warden", "Line");
        Assert.Equal(PromotionStage.Apex, cue.PortraitStage);
    }

    [Fact]
    public void BossPhaseShiftedFormatterWritesPhaseWaveAndFocusTarget()
    {
        CombatLogRoster names = LogUnits.Roster();
        var ev = new BossPhaseShiftedEvent(25, LogUnits.Hound.Id, new UnitDefId("obsidian_warden"), PhaseNumber: 2, "Breach Lockdown", SurgedWaveCount: 2, LogUnits.Railgunner.Id);

        LoggedEvent logged = new BossPhaseShiftedFormatter().Format(ev, names);
        Assert.NotNull(logged.Entry);
        Assert.Contains("PHASE 2", logged.Entry.BbLine);
        Assert.Contains("Breach Lockdown", logged.Entry.BbLine);
        Assert.Contains("+2 wave", logged.Entry.BbLine);
        Assert.Contains("Focus", logged.Entry.BbLine);
    }

    [Fact]
    public void BossPhaseCardMapperHighlightsActivePhaseCards()
    {
        UnitDefinition warden = _catalog.GetUnit(new UnitDefId("obsidian_warden"));
        UnitSnapshot snapshot = TestBattle.Unit(9, Faction.Enemy, new HexCoord(5, 2)).AsClass(UnitClass.Boss);
        snapshot = snapshot with
        {
            Condition = snapshot.Condition with
            {
                BossPhase = new BossPhaseSnapshot(2, 2, "Breach Lockdown", null, null, [0.60])
            }
        };

        IReadOnlyList<DossierSubCardModel> cards = BossPhaseCardMapper.Map(snapshot, warden);
        DossierSubCardModel card = Assert.Single(cards);
        Assert.Contains("ACTIVE", card.Title);
        Assert.Equal(AstralPalette.EnemyAccent, card.Accent);
        Assert.Contains("Anchor", card.Body);
        Assert.Contains("Surges next wave", card.Body);
    }
}
