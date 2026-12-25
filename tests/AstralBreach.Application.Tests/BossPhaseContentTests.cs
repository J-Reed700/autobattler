using AstralBreach.Application.Ports;
using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;
using AstralBreach.Application.Validation;
using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Battle.Modes;
using AstralBreach.Domain.Battle.Setup;
using AstralBreach.Domain.Combat.Abilities;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Combat.Policies;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Content.Effects;
using AstralBreach.Domain.Content.Effects.Actions;
using AstralBreach.Domain.Content.Effects.Targeting;
using AstralBreach.Domain.Deck;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;
using AstralBreach.Domain.Spatial;
using AstralBreach.Infrastructure.Catalogs;
using AstralBreach.TestSupport;

namespace AstralBreach.Application.Tests;

public sealed class BossPhaseContentTests
{
    private readonly JsonContentCatalog _catalog = ShippedContent.Catalog;

    [Fact]
    public void EveryShippedBossHasValidDescendingPhases()
    {
        List<UnitDefinition> bosses = _catalog.Units.Values
            .Where(u => u.Profile.UnitClass == UnitClass.Boss)
            .ToList();

        Assert.Equal(15, bosses.Count);
        foreach (UnitDefinition boss in bosses)
        {
            Assert.NotEmpty(boss.Kit.Phases);
            for (int i = 0; i < boss.Kit.Phases.Count; i++)
            {
                BossPhaseDefinition phase = boss.Kit.Phases[i];
                Assert.False(string.IsNullOrWhiteSpace(phase.Name));
                Assert.InRange(phase.HpThresholdPercent, 0.01, 0.99);
                if (i > 0)
                {
                    Assert.True(phase.HpThresholdPercent < boss.Kit.Phases[i - 1].HpThresholdPercent);
                }
            }
        }
    }

    [Fact]
    public void ValidationRejectsNonBossPhasesInvalidThresholdAndNonDescendingOrder()
    {
        EditableContentCatalog catalog = EditableContentCatalog.CopyOf(_catalog);
        UnitDefinition trooper = _catalog.GetUnit(new UnitDefId("breach_trooper"));
        BossPhaseDefinition pHigh = new("P2", 0.60, MovementArchetype.Vanguard, TargetingPriority.Nearest, new(false, false, BossSquadOrder.None), [], PhaseAbility: null);
        BossPhaseDefinition pBadOrder = new("P3", 0.70, MovementArchetype.Vanguard, TargetingPriority.Nearest, new(false, false, BossSquadOrder.None), [], PhaseAbility: null);
        BossPhaseDefinition pOutOfRange = new("P4", 1.20, MovementArchetype.Vanguard, TargetingPriority.Nearest, new(false, false, BossSquadOrder.None), [], PhaseAbility: null);

        catalog.Put(trooper with
        {
            Kit = trooper.Kit with { BossPhases = [pHigh, pBadOrder, pOutOfRange] }
        });

        ContentValidationReport report = ContentValidator.CreateDefault().Validate(
            new LoadedContent<EditableContentCatalog>(catalog, [], TestHelpers.RealSources()));

        Assert.Contains(report.Problems, p => p.Kind == ContentProblemKind.BossPhasesOnNonBoss);
        Assert.Contains(report.Problems, p => p.Kind == ContentProblemKind.BossPhaseThresholdsNotDescending);
        Assert.Contains(report.Problems, p => p.Kind == ContentProblemKind.ValueOutOfRange && p.Location.EndsWith("HpThresholdPercent", StringComparison.Ordinal));
    }

    [Fact]
    public void Act4MythicBossesDefineIndexedPhaseAbilitiesWaveSurgesAndScheduledReinforcements()
    {
        (string BossId, string EncounterId)[] mythicBosses =
        [
            ("boss_sol_maw", "enc_act4_boss_sol_maw"),
            ("boss_malakor", "enc_act4_boss_malakor"),
            ("boss_charybdis", "enc_act4_boss_charybdis")
        ];

        foreach ((string bossId, string encounterId) in mythicBosses)
        {
            UnitDefinition boss = _catalog.GetUnit(new UnitDefId(bossId));
            Assert.Equal(2, boss.Kit.Phases.Count);
            foreach (BossPhaseDefinition phase in boss.Kit.Phases)
            {
                Assert.True(phase.Transition.SurgeNextWave);
                AbilityDefinition ability = Assert.IsType<AbilityDefinition>(phase.PhaseAbility);
                Assert.True(_catalog.Abilities.ContainsKey(ability.Id));
            }

            EncounterDefinition encounter = _catalog.GetEncounter(new EncounterDefId(encounterId));
            Assert.Equal(BattlefieldLayout.Colossal9x7, encounter.BoardLayout);
            Assert.Contains(encounter.Spawns, s => s.SpawnPulse == 2);
            Assert.Contains(encounter.Spawns, s => s.SpawnPulse == 3);
        }
    }

    [Fact]
    public void Act5LeviathanBossesUseLeviathanRingOn11x8WithIndexedPhaseAbilitiesAndReinforcements()
    {
        (string BossId, string EncounterId)[] leviathanBosses =
        [
            ("boss_ocularis_unseen", "enc_act5_boss_ocularis"),
            ("boss_yogg_vael", "enc_act5_boss_yogg_vael"),
            ("boss_khathun_architect", "enc_act5_boss_khathun")
        ];

        foreach ((string bossId, string encounterId) in leviathanBosses)
        {
            UnitDefinition boss = _catalog.GetUnit(new UnitDefId(bossId));
            Assert.Equal(UnitFootprint.LeviathanRing, boss.Profile.Footprint);
            Assert.Equal(2, boss.Kit.Phases.Count);
            foreach (BossPhaseDefinition phase in boss.Kit.Phases)
            {
                Assert.True(phase.Transition.SurgeNextWave);
                AbilityDefinition ability = Assert.IsType<AbilityDefinition>(phase.PhaseAbility);
                Assert.True(_catalog.Abilities.ContainsKey(ability.Id));
            }

            EncounterDefinition encounter = _catalog.GetEncounter(new EncounterDefId(encounterId));
            Assert.Equal(BattlefieldLayout.Leviathan11x8, encounter.BoardLayout);
            Assert.Contains(encounter.Spawns, s => s.SpawnPulse == 2);
            Assert.Contains(encounter.Spawns, s => s.SpawnPulse == 3);
        }
    }

    [Fact]
    public void EveryStandardActBossFightsOnTheColossalBoard()
    {
        List<EncounterDefinition> bosses = _catalog.Encounters.Values
            .Where(e => e.IsBoss && e.ActNumber <= RunActs.StandardFinal)
            .ToList();

        Assert.Equal(9, bosses.Count);
        Assert.All(bosses, boss => Assert.Equal(BattlefieldLayout.Colossal9x7, boss.BoardLayout));
    }

    [Fact]
    public void ValidationRejectsManaLoopInsideBossPhaseAbility()
    {
        EditableContentCatalog catalog = EditableContentCatalog.CopyOf(_catalog);
        UnitDefinition boss = _catalog.GetUnit(new UnitDefId("boss_sol_maw"));
        var loopingAbility = new AbilityDefinition(
            new AbilityDefId("ab_boss_loop_test"),
            "Infinite Loop",
            "Refills own mana.",
            [new TargetedStep(new SelfSelector(), [new FillManaAction()], [])]);
        BossPhaseDefinition badPhase = boss.Kit.Phases[0] with { PhaseAbility = loopingAbility };

        catalog.Put(boss with { Kit = boss.Kit with { BossPhases = [badPhase, boss.Kit.Phases[1]] } });

        ContentValidationReport report = ContentValidator.CreateDefault().Validate(
            new LoadedContent<EditableContentCatalog>(catalog, [], TestHelpers.RealSources()));

        Assert.Contains(report.Problems, p => p.Kind == ContentProblemKind.UnitManaLoop && p.Location.Contains("PhaseAbility", StringComparison.Ordinal));
    }

    [Fact]
    public void BattleSnapshotBuilderProjectsLiveStanceAndBossPhaseProgress()
    {
        (BattleAggregate battle, Func<BattleSnapshot> build) = BossBattle(new EncounterDefId("enc_03_obsidian_warden"));

        UnitSnapshot bossBefore = Assert.Single(build().Battlefield.Units, u => u.Profile.UnitClass == UnitClass.Boss);
        Assert.Equal(1, bossBefore.Condition.BossPhase?.PhaseNumber);
        Assert.Equal(2, bossBefore.Condition.BossPhase?.TotalPhases);
        Assert.Null(bossBefore.Condition.BossPhase?.ActivePhaseName);
        Assert.Equal(0.60, bossBefore.Condition.BossPhase?.NextThresholdPercent);
        Assert.Equal(MovementArchetype.Bulwark, bossBefore.Profile.MovementArchetype);

        Unit liveBoss = HalveTheBoss(battle);

        UnitSnapshot bossAfter = Assert.Single(build().Battlefield.Units, u => u.Id == liveBoss.Id);
        Assert.Equal(2, bossAfter.Condition.BossPhase?.PhaseNumber);
        Assert.Equal("Breach Lockdown", bossAfter.Condition.BossPhase?.ActivePhaseName);
        Assert.Null(bossAfter.Condition.BossPhase?.NextThresholdPercent);
        Assert.Equal(MovementArchetype.Anchor, bossAfter.Profile.MovementArchetype);
        Assert.Equal(TargetingPriority.HighestMana, bossAfter.Profile.TargetingPriority);
    }

    /// <summary>
    /// Sol Maw casts its kit's ability until its first phase replaces it, and the snapshot carries whichever the
    /// Domain says it casts now.
    /// </summary>
    [Fact]
    public void TheSnapshotCarriesTheAbilityABossCastsInItsCurrentPhase()
    {
        UnitDefinition solMaw = _catalog.GetUnit(new UnitDefId("boss_sol_maw"));
        (BattleAggregate battle, Func<BattleSnapshot> build) = BossBattle(new EncounterDefId("enc_act4_boss_sol_maw"));

        UnitSnapshot before = Assert.Single(build().Battlefield.Units, u => u.Profile.DefId == solMaw.Id);
        Assert.Equal(solMaw.Kit.ActiveAbility, before.Profile.Behavior.ActiveAbility);

        Unit liveBoss = HalveTheBoss(battle);

        UnitSnapshot after = Assert.Single(build().Battlefield.Units, u => u.Id == liveBoss.Id);
        Assert.Equal(liveBoss.ActiveAbility, after.Profile.Behavior.ActiveAbility);
        Assert.Equal(solMaw.Kit.Phases[0].PhaseAbility, after.Profile.Behavior.ActiveAbility);
        Assert.NotEqual(solMaw.Kit.ActiveAbility, after.Profile.Behavior.ActiveAbility);
    }

    /// <summary>A Tactical battle against <paramref name="encounterId"/>, on its own board, and the snapshot of it as it stands.</summary>
    private (BattleAggregate Battle, Func<BattleSnapshot> Build) BossBattle(EncounterDefId encounterId)
    {
        var rng = new DeterministicRng(19UL);
        EncounterDefinition encounter = _catalog.GetEncounter(encounterId);
        CommanderDefinition cmd = _catalog.Commanders.Values.First();
        UnitDefinition cmdUnit = _catalog.GetUnit(cmd.UnitDefId);
        var battle = new BattleAggregate(
            new BattleServices(new BattlefieldGrid(encounter.BoardLayout), new DeckAggregate([], rng), new SynchronousDomainEventBus(), rng, new EffectExecutor(), []),
            new BattleSetup(
                encounter,
                new BattleSector(1, 0, BreachDepth: 1, SectorModifier.None),
                new BattleCommander(cmdUnit, cmdUnit.BaseStats.MaxHp, null, []),
                Relics: [],
                _catalog.Units,
                _catalog.Augments,
                encounter.DoctrineId is { } docId ? _catalog.Doctrines[docId] : null));

        var effects = new EffectExecutor();
        var mode = new TacticalPulseModeController(
            new CardPlayService(effects),
            new CombatTickService(new TargetingPolicyResolver(), new MovementPolicyResolver(new AStarHexPathfinder()), effects),
            BattleAggregate.DefaultPulseDurationTicks);
        var builder = new BattleSnapshotBuilder(battle, new TargetingPolicyResolver(), _catalog.Units, _catalog.Augments);
        return (battle, () => builder.Build(mode));
    }

    /// <summary>Opens a clash and takes the boss down to half its Max HP, past its first phase threshold.</summary>
    private static Unit HalveTheBoss(BattleAggregate battle)
    {
        battle.BeginClashPulse(BattleAggregate.DefaultPulseDurationTicks);
        Unit liveBoss = battle.GetAliveUnits(Faction.Enemy).First(u => u.IsBoss);
        battle.DealDamage(battle.PlayerCommanderId, liveBoss.Id, liveBoss.CurrentHp - (liveBoss.Stats.MaxHp / 2), DamageType.True, DamageOrigin.Ability);
        return liveBoss;
    }
}
