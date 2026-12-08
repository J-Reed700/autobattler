using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Combat.Traits;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Deck;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Tests.Battle;
using static AstralBreach.Domain.Tests.Systems.SystemsContent;

namespace AstralBreach.Domain.Tests.Systems;

public sealed class TraitSynergyTests
{
    [Fact]
    public void TraitSynergyServiceCountsUniqueUnitDefIdsOnly()
    {
        UnitDefinition vaelisDef = UnitDef(CommanderUnitId, UnitClass.Commander, traits: [UnitTrait.Aegis, UnitTrait.Flux]);
        UnitDefinition bulwarkDef = UnitDef(AegisBulwarkId, UnitClass.Champion, traits: [UnitTrait.Aegis]);

        var bulwark1 = new Unit(new UnitId(1), bulwarkDef, Faction.Player);
        var bulwark2 = new Unit(new UnitId(2), bulwarkDef, Faction.Player);
        var vaelis = new Unit(new UnitId(3), vaelisDef, Faction.Player);

        // Two identical Aegis Bulwark units => count 1, NOT 2 (Tier 0).
        IReadOnlyList<ActiveTraitSynergy> duplicateOnly = TraitSynergyService.ComputeActiveTraits(Faction.Player, [bulwark1, bulwark2]);
        ActiveTraitSynergy aegisDup = Assert.Single(duplicateOnly, t => t.Trait == UnitTrait.Aegis);
        Assert.Equal(1, aegisDup.UniqueUnitCount);
        Assert.Equal(0, aegisDup.ActiveTier);
        Assert.Equal(0, TraitSynergyService.GetTier(duplicateOnly, UnitTrait.Aegis));

        // Commander Vaelis + Aegis Bulwark (+ duplicate) => count 2, Aegis Tier 1!
        IReadOnlyList<ActiveTraitSynergy> withVaelis = TraitSynergyService.ComputeActiveTraits(Faction.Player, [vaelis, bulwark1, bulwark2]);
        ActiveTraitSynergy aegisActive = Assert.Single(withVaelis, t => t.Trait == UnitTrait.Aegis);
        Assert.Equal(2, aegisActive.UniqueUnitCount);
        Assert.Equal(1, aegisActive.ActiveTier);
        Assert.Equal(1, TraitSynergyService.GetTier(withVaelis, UnitTrait.Aegis));
    }

    [Fact]
    public void AegisTierOneBoostsAlliedShieldingByTwentyFivePercent()
    {
        CardDefinition bulwarkCardDef = DeployCard("card_aegis_bulwark", AegisBulwarkId);

        BattleAggregate battle = SystemsBattle.Create(new() { Cards = [CardInstance.Unmodified(new CardInstanceId(1), bulwarkCardDef)] });
        battle.BeginCommandPhase();

        // Before deploying Bulwark: Aegis Tier 0 (only Commander Vaelis) -> 20 Shield grants 20.
        Assert.Equal(0, TraitSynergyService.GetTier(battle.SynergiesOf(Faction.Player).Active, UnitTrait.Aegis));
        int shieldBefore = battle.GrantedShield(battle.PlayerCommanderId, battle.PlayerCommanderId, 20);
        Assert.Equal(20, shieldBefore);

        // Deploy Aegis Bulwark -> Aegis Tier 1 (+25%) -> 20 Shield grants 25!
        var cardPlay = SystemsBattle.CardPlay();
        CardPlayOutcome deployed = cardPlay.PlayCard(battle, battle.Deck.Hand[0].Id, HexCoord.FromOffset(1, 2));
        Assert.True(deployed.Succeeded);
        Assert.Equal(1, TraitSynergyService.GetTier(battle.SynergiesOf(Faction.Player).Active, UnitTrait.Aegis));

        int shieldWithTier1 = battle.GrantedShield(battle.PlayerCommanderId, deployed.AffectedUnitId!.Value, 20);
        Assert.Equal(25, shieldWithTier1);
    }
}
