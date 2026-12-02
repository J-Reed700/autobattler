using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Combat.Traits;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Tests;

/// <summary>
/// What the snapshot shows of the enemy's side: the trait synergies its units activate, each described from the
/// enemy's own table, beside the player's; and the encounter's doctrine, its name and description, the unit bearing it
/// and whether it holds, which it does while that unit lives.
/// </summary>
public sealed class EnemySideSnapshotTests(RealContentFixture content) : IClassFixture<RealContentFixture>
{
    private static readonly EncounterDefId ScrapTurrets = new("enc_act1_elite_scrap_turrets");
    private static readonly EncounterDefId IronPhalanx = new("enc_elite_iron_phalanx");

    /// <summary>
    /// The scrap turrets open with a Praetorian (Aegis, Forge) and two Scrap Turrets (Forge): two different Forge
    /// units, so Forge at its first tier, and one Aegis unit. Vaelis (Aegis, Flux) fields neither Forge nor the
    /// enemy's synergies.
    /// </summary>
    [Fact]
    public void TheSnapshotCarriesTheEnemysSynergiesDescribedFromTheEnemysTable()
    {
        BattlefieldSnapshot battlefield = Battle(ScrapTurrets).GetSnapshot().Battlefield;

        Assert.Equal(
            [(UnitTrait.Forge, 2, 1), (UnitTrait.Aegis, 1, 0)],
            battlefield.EnemyActiveTraits.Select(trait => (trait.Trait, trait.UniqueUnitCount, trait.ActiveTier)));
        TraitSynergySnapshot forge = battlefield.EnemyActiveTraits[0];
        Assert.Equal(TraitSynergyService.DescribeTraitBonus(Faction.Enemy, UnitTrait.Forge, 1), forge.ActiveBonusSummary);
        Assert.NotEqual(TraitSynergyService.DescribeTraitBonus(Faction.Player, UnitTrait.Forge, 1), forge.ActiveBonusSummary);
        Assert.Equal([UnitTrait.Aegis, UnitTrait.Flux], battlefield.ActiveTraits.Select(trait => trait.Trait).Order());
    }

    [Fact]
    public void AnEncounterWithADoctrineShowsItsNameDescriptionAndBearer()
    {
        BattleSnapshot snapshot = Battle(IronPhalanx).GetSnapshot();
        DoctrineDefinition shieldWall = content.Catalog.GetDoctrine(new DoctrineDefId("doctrine_shield_wall"));

        DoctrineSnapshot doctrine = Assert.IsType<DoctrineSnapshot>(snapshot.Encounter.Doctrine);

        Assert.Equal(shieldWall.Name, doctrine.Name);
        Assert.Equal(shieldWall.Description, doctrine.Description);
        UnitSnapshot bearer = Assert.IsType<UnitSnapshot>(snapshot.Battlefield.UnitAt(HexCoord.FromOffset(6, 2)));
        Assert.Equal(new UnitDefId("void_inquisitor"), bearer.Profile.DefId);
        Assert.Equal(bearer.Id, doctrine.BearerUnitId);
        Assert.True(doctrine.IsInForce);
    }

    [Fact]
    public void AnEncounterWithoutADoctrineShowsNone()
    {
        Assert.Null(Battle(TestHelpers.SkirmishEncounterId).GetSnapshot().Encounter.Doctrine);
    }

    /// <summary>
    /// A bearer of 1 HP stands where Vaelis's first shot reaches it, and a guard far off keeps the battle going once it
    /// falls. The doctrine then no longer holds, and the snapshot still names the unit that bore it.
    /// </summary>
    [Fact]
    public void ADoctrineWhoseBearerHasFallenIsNoLongerInForce()
    {
        SyntheticContentCatalog catalog = SyntheticContentCatalog.CopyOf(content.Catalog);
        UnitDefinition inquisitor = catalog.GetUnit(new UnitDefId("void_inquisitor"));
        UnitDefinition frail = inquisitor with { Id = new UnitDefId("zz_frail_bearer"), BaseStats = inquisitor.BaseStats with { MaxHp = 1 } };
        catalog.Put(frail);
        EncounterDefinition encounter = new(
            new EncounterDefId("zz_frail_bearer_encounter"),
            "Frail Bearer",
            IsBossEncounter: false,
            [new EnemySpawnSpec(frail.Id, 1, 3, IsDoctrineBearer: true), new EnemySpawnSpec(new UnitDefId("aegis_corruptor"), 6, 0)],
            EncounterTier.Elite,
            DoctrineId: new DoctrineDefId("doctrine_feedback_loop"));
        catalog.Put(encounter);
        var battle = new BattleDriver(new BattleFactory(catalog).CreateBattle(TestHelpers.VaelisSetup(encounter.Id)));
        UnitId bearer = Assert.IsType<UnitId>(battle.Snapshot().Encounter.Doctrine?.BearerUnitId);

        Assert.True(battle.AdvanceClashUntil(
            maxPulses: 2,
            BattlePacing.StandardPulseDurationTicks,
            () => battle.Snapshot().Battlefield.Units.All(unit => unit.Id != bearer)));

        DoctrineSnapshot doctrine = Assert.IsType<DoctrineSnapshot>(battle.Snapshot().Encounter.Doctrine);
        Assert.False(doctrine.IsInForce);
        Assert.Equal(bearer, doctrine.BearerUnitId);
    }

    private BattleSession Battle(EncounterDefId encounter) => content.BattleFactory.CreateBattle(TestHelpers.VaelisSetup(encounter));
}
