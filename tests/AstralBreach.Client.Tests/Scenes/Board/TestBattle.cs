using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Content.Promotions;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Tests.Scenes.Board;

/// <summary>
/// Battle snapshots built by hand, filled in only as far as the board reads them. A test states what it changes from
/// these with <c>with</c>.
/// </summary>
internal static class TestBattle
{
    /// <summary>A battle in its Command Phase with <paramref name="units"/> on the board and the commander's step unused.</summary>
    public static BattleSnapshot With(params UnitSnapshot[] units) => new(
        new BattleFlowSnapshot(BattleModeKind.TacticalClash, BattlePhase.Command, BattleOutcome.InProgress, CurrentTick: 0, new BattlePulseSnapshot(Number: 1, TicksRemaining: 0, CanStart: true), BattlePolarity.Solar, CanPlayCards: true),
        new PlayerResourcesSnapshot(Energy: 0.0, WholeEnergy: 0, MaxEnergy: 0, BankedEnergy: 0, PreserveUnspentEnergy: false, Embers: 0, Conduit: 0),
        new CommanderStatusSnapshot(CommanderIdOf(units), CurrentHp: 80, MaxHp: 80, StepAvailable: true, PromotionStage.Base),
        new DeckSnapshot([], 0, 0, 0, 0),
        new BattlefieldSnapshot(units, [], []),
        new EnemyForecastSnapshot([], [], TotalWaves: 1, CurrentWave: 1, NextWavePulse: null, NextWaveCount: 0),
        new EncounterSnapshot(
            "Test Encounter",
            EncounterTier.Skirmish,
            BossFight: null,
            SectorModifierRules.For(SectorModifier.None),
            new EnemyScalingSnapshot(HpBonusPercent: 0, DamageBonusPercent: 0),
            Doctrine: null,
            Featured: null));

    /// <summary>A boss fight against <paramref name="units"/>, which features the enemy <paramref name="boss"/> at <paramref name="stage"/>.</summary>
    public static BattleSnapshot BossFight(UnitDefId boss, PromotionStage stage, params UnitSnapshot[] units)
    {
        BattleSnapshot battle = With(units);
        return battle with
        {
            Encounter = battle.Encounter with { Tier = EncounterTier.Boss, BossFight = new BossFightSnapshot(AwakenedBy: null), Featured = new FeaturedEnemy(boss, stage) }
        };
    }

    // The id the commander status names when the player's commander is not on the board, as after it has fallen.
    private static readonly UnitId NoCommanderId = new(900_000);

    // The player's commander is the unit of that class on the player's side; a board without one names an id no unit has.
    private static UnitId CommanderIdOf(UnitSnapshot[] units) =>
        units.Where(unit => unit.Faction == Faction.Player && unit.Profile.UnitClass == UnitClass.Commander)
            .Select(unit => unit.Id)
            .DefaultIfEmpty(NoCommanderId)
            .First();

    /// <summary>
    /// A railgunner champion of <paramref name="faction"/> on <paramref name="position"/>, unhurt, with no statuses and
    /// settled in, at the stats its tier gives it.
    /// </summary>
    public static UnitSnapshot Unit(int id, Faction faction, HexCoord position) => new(
        new UnitId(id),
        faction,
        position,
        new UnitProfileSnapshot(new UnitDefId("railgunner"), "Test Unit", UnitClass.Champion, new UnitBehaviorSnapshot(MovementArchetype.Vanguard, TargetingPriority.Nearest, ActiveAbility: null), Traits: [], IsLegendaryHero: false, new UnitLookSnapshot(UnitFootprint.Single, WeaponVfxKind.Hardlight)),
        new UnitConditionSnapshot(CurrentHp: 20, Shield: 0, Mana: 0.0, IsFrozen: false, new Dictionary<StatusType, int>(), CanReposition: false, BossPhase: null),
        new UnitStatsSnapshot(MaxHp: 20, MaxMana: 0, Attack: 5, Flux: 0, Armor: 0, ThornsDamage: 0, new UnitStrikeSnapshot(Range: 1, Haste: 1.0)),
        new UnitLoadoutSnapshot(
            Tier: 1,
            UnlockedTierBonuses: UnlockedTierBonuses.None,
            new UnitTierBaselineSnapshot(Attack: 5, Flux: 0, Armor: 0, Range: 1, Haste: 1.0),
            AttachedAugments: [],
            EquippedItemIds: [],
            ShownPromotion: PromotionStage.Base));

    /// <summary><paramref name="unit"/> shown at <paramref name="stage"/>, as the enemy an encounter features is, at the tier it fights at.</summary>
    public static UnitSnapshot ShownAt(this UnitSnapshot unit, PromotionStage stage) =>
        unit with { Loadout = unit.Loadout with { ShownPromotion = stage } };

    /// <summary><paramref name="unit"/> as a unit of <paramref name="unitClass"/>.</summary>
    public static UnitSnapshot AsClass(this UnitSnapshot unit, UnitClass unitClass) =>
        unit with { Profile = unit.Profile with { UnitClass = unitClass } };

    /// <summary><paramref name="unit"/> as the unit defined by <paramref name="defId"/>.</summary>
    public static UnitSnapshot AsDefinition(this UnitSnapshot unit, string defId) =>
        unit with { Profile = unit.Profile with { DefId = new UnitDefId(defId) } };

    /// <summary><paramref name="unit"/> firing the weapon effect profile <paramref name="weaponVfx"/>.</summary>
    public static UnitSnapshot WithWeaponVfx(this UnitSnapshot unit, WeaponVfxKind weaponVfx) =>
        unit with { Profile = unit.Profile with { Look = unit.Profile.Look with { WeaponVfx = weaponVfx } } };

    /// <summary>A card of <paramref name="cardType"/> that targets by <paramref name="targetRule"/>, deploys no unit and carries no augment.</summary>
    public static CardSnapshot Card(CardType cardType, CardTargetRule targetRule) => new(
        new CardInstanceId(1),
        new CardDefId("card_test"),
        IsFractured: false,
        new CardProfileSnapshot("Test Card", "A test card.", CardRarity.Common, IsHero: false, new CardTargeting(cardType, targetRule, DeployUnitDefId: null, CarriesAugment: false, SacrificesTarget: false)),
        new CardCostSnapshot(new EnergyCostSnapshot(1, false, 0), EmberCost: 0, HasEnoughEnergy: true, HasEnoughEmbers: true, CanPayHealthCost: true, BattleCommandError.None),
        new CardPayloadSnapshot(DeployUnitDefId: null, IsLegendaryHero: false, IsReforming: false, AugmentSlot: null, EmbersGranted: 0),
        new CardLoadoutSnapshot(UpgradeLevel: 0, StartingTier: PromotionTiers.Base, EnchantmentId: null, EnchantmentName: null, EquippedItemIds: []));
}
