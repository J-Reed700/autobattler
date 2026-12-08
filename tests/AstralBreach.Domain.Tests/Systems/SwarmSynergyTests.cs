using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Combat.Traits;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Deck;
using AstralBreach.Domain.Primitives;
using static AstralBreach.Domain.Tests.Systems.SystemsContent;

namespace AstralBreach.Domain.Tests.Systems;

public sealed class SwarmSynergyTests
{
    [Fact]
    public void SwarmTierOneAllowsTwoBoneDroneSummonsPerPulse()
    {
        (BattleAggregate battle, _) = DeploySwarmAndFourAllies();

        Assert.Equal(1, TraitSynergyService.GetTier(battle.SynergiesOf(Faction.Player).Active, UnitTrait.Swarm));
        Assert.Equal(2, battle.SynergiesOf(Faction.Player).SwarmDeathSummonsPerPulse);
    }

    [Fact]
    public void EachNonDroneAllyDeathSummonsABoneDrone()
    {
        (BattleAggregate battle, List<UnitId> allies) = DeploySwarmAndFourAllies();
        battle.BeginClashPulse(BattleAggregate.DefaultPulseDurationTicks);

        // 1st non-drone ally death -> summons Bone Drone #1.
        Kill(battle, allies[0]);
        Assert.Equal(1, DroneCount(battle));

        // 2nd non-drone ally death -> summons Bone Drone #2.
        Kill(battle, allies[1]);
        Assert.Equal(2, DroneCount(battle));
    }

    [Fact]
    public void ABoneDroneSummonIsCappedAtTwoPerPulse()
    {
        (BattleAggregate battle, List<UnitId> allies) = DeploySwarmAndFourAllies();
        battle.BeginClashPulse(BattleAggregate.DefaultPulseDurationTicks);
        Kill(battle, allies[0]);
        Kill(battle, allies[1]);

        // 3rd non-drone ally death in the SAME pulse -> cap 2 reached, NO 3rd Bone Drone summoned!
        Kill(battle, allies[2]);

        Assert.Equal(2, DroneCount(battle));
    }

    [Fact]
    public void TheNextPulseResetsTheCapButADyingBoneDroneNeverSummonsAnother()
    {
        (BattleAggregate battle, List<UnitId> allies) = DeploySwarmAndFourAllies();
        battle.BeginClashPulse(BattleAggregate.DefaultPulseDurationTicks);
        Kill(battle, allies[0]);
        Kill(battle, allies[1]);
        Kill(battle, allies[2]);

        // Next pulse resets the per-pulse cap, AND dying Bone Drone itself must NEVER summon another Bone Drone.
        battle.EndClashPulse();
        battle.BeginClashPulse(BattleAggregate.DefaultPulseDurationTicks);

        Unit existingDrone = battle.GetAliveUnits(Faction.Player).First(u => u.Definition.Id == BoneDroneId);
        Kill(battle, existingDrone.Id);
        Assert.Equal(1, DroneCount(battle));

        // Non-drone ally death in Pulse 2 DOES summon a new Bone Drone!
        Kill(battle, allies[3]);
        Assert.Equal(2, DroneCount(battle));
    }

    private static void Kill(BattleAggregate battle, UnitId unit) => battle.DealDamage(null, unit, 500, DamageType.True, DamageOrigin.Attack);

    private static int DroneCount(BattleAggregate battle) =>
        battle.GetAliveUnits(Faction.Player).Count(u => u.Definition.Id == BoneDroneId);

    private static (BattleAggregate Battle, List<UnitId> Allies) DeploySwarmAndFourAllies()
    {
        var swarmHeroId = new UnitDefId("chitin_reaver");
        var allyUnitId = new UnitDefId("breach_ally");
        Dictionary<UnitDefId, UnitDefinition> units = BaseUnitCatalog();
        UnitDefinition commander = units[CommanderUnitId];
        units[CommanderUnitId] = commander with { Profile = commander.Profile with { Traits = [UnitTrait.Swarm] } };
        units[swarmHeroId] = UnitDef(swarmHeroId, UnitClass.Champion, traits: [UnitTrait.Swarm]);
        units[allyUnitId] = UnitDef(allyUnitId, UnitClass.Champion, DefaultStats with { MaxHp = 50 }, traits: null);

        CardDefinition cSwarm = DeployCard("c_swarm", swarmHeroId);
        CardDefinition cAlly = DeployCard("c_ally", allyUnitId);
        var cards = new List<CardInstance>
        {
            CardInstance.Unmodified(new CardInstanceId(1), cSwarm),
            CardInstance.Unmodified(new CardInstanceId(2), cAlly),
            CardInstance.Unmodified(new CardInstanceId(3), cAlly),
            CardInstance.Unmodified(new CardInstanceId(4), cAlly),
            CardInstance.Unmodified(new CardInstanceId(5), cAlly)
        };

        BattleAggregate battle = SystemsBattle.Create(new() { Cards = cards, UnitCatalog = units });
        battle.BeginCommandPhase();

        CardPlayService cardPlay = SystemsBattle.CardPlay();
        cardPlay.PlayCard(battle, battle.Deck.Hand.First(c => c.Definition.Id == cSwarm.Id).Id, HexCoord.FromOffset(1, 2));

        List<UnitId> disposableAllies = [];
        HexCoord[] slots = [HexCoord.FromOffset(1, 1), HexCoord.FromOffset(1, 3), HexCoord.FromOffset(2, 2), HexCoord.FromOffset(2, 1)];
        foreach (HexCoord slot in slots)
        {
            CardInstance allyCard = battle.Deck.Hand.First(c => c.Definition.Id == cAlly.Id);
            disposableAllies.Add(cardPlay.PlayCard(battle, allyCard.Id, slot).AffectedUnitId!.Value);
        }

        return (battle, disposableAllies);
    }
}
