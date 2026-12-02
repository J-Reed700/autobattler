using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Content.Stats;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Tests.Combat;

namespace AstralBreach.Domain.Tests.Battle;

/// <summary>The augment a promotion unlocks.</summary>
public sealed class PromotionTests
{
    private static readonly UnitDefId AllyId = new("unit_net_ally");
    private static readonly AugmentDefId UnlockId = new("aug_net_unlock");

    /// <summary>A unit that names its own tier-2 unlock is fitted with that one, not its archetype's.</summary>
    [Fact]
    public void APromotionFitsTheUnlockTheUnitNames()
    {
        (BattleAggregate battle, Unit unit) = AnAllyNamingItsOwnUnlock();

        Assert.True(battle.PromoteUnit(unit.Id));

        Assert.Equal(2, unit.Tier);
        Assert.Single(unit.AttachedAugments, augment => augment.Id == UnlockId);
    }

    /// <summary>A unit that already carries its tier's unlock, from a card say, does not take it a second time.</summary>
    [Fact]
    public void APromotionDoesNotFitAnUnlockTheUnitAlreadyCarries()
    {
        (BattleAggregate battle, Unit unit) = AnAllyNamingItsOwnUnlock();
        Assert.True(battle.AttachAugment(unit.Id, UnlockId));

        Assert.True(battle.PromoteUnit(unit.Id));

        Assert.Equal(2, unit.Tier);
        Assert.Single(unit.AttachedAugments, augment => augment.Id == UnlockId);
    }

    /// <summary>
    /// The engine names the tier-2 unlock of each archetype and the tier-3 one; content that leaves them out promotes
    /// the unit all the same, with no unlock.
    /// </summary>
    [Fact]
    public void APromotionWhoseBuiltInUnlockTheContentLeavesOutFitsNothing()
    {
        BattleAggregate battle = new BattleBuilder().WithUnit(new UnitDefinitionBuilder().Named(AllyId, "Net Ally").Build()).Build();
        Unit? unit = battle.DeployUnitFromCard(AllyId, Faction.Player, HexCoord.FromOffset(0, 2), new CardInstanceId(1));
        Assert.NotNull(unit);

        Assert.True(battle.PromoteUnit(unit.Id));
        Assert.True(battle.PromoteUnit(unit.Id));

        Assert.Equal(3, unit.Tier);
        Assert.Empty(unit.AttachedAugments);
    }

    /// <summary>An unlock brings its stat bonuses with it: the unit gains the attack its unlock gives.</summary>
    [Fact]
    public void APromotionsUnlockBringsItsStats()
    {
        int plainAttack = AttackAfterAPromotionWhoseUnlockGives(bonusAttack: 0);

        Assert.Equal(plainAttack + 3, AttackAfterAPromotionWhoseUnlockGives(bonusAttack: 3));
    }

    private static int AttackAfterAPromotionWhoseUnlockGives(int bonusAttack)
    {
        (BattleAggregate battle, Unit unit) = AnAllyNamingItsOwnUnlock(bonusAttack);

        Assert.True(battle.PromoteUnit(unit.Id));

        Assert.Single(unit.AttachedAugments, augment => augment.Id == UnlockId);
        return unit.Stats.Offense.Attack;
    }

    private static (BattleAggregate Battle, Unit Unit) AnAllyNamingItsOwnUnlock(int bonusAttack = 0)
    {
        UnitDefinition ally = new UnitDefinitionBuilder().Named(AllyId, "Net Ally").UnlockingAtTier2(UnlockId).Build();
        var unlock = new TriggerDefinition(UnlockId, "Net Unlock", "", new TriggerReaction("", TriggerPriority.Augment, false, false, []), new TriggerAttachment(StatBonuses: new StatModifier { Attack = bonusAttack }));
        BattleAggregate battle = new BattleBuilder().WithUnit(ally).WithAugment(UnlockId, unlock).Build();
        Unit? unit = battle.DeployUnitFromCard(AllyId, Faction.Player, HexCoord.FromOffset(0, 2), new CardInstanceId(1));
        Assert.NotNull(unit);
        return (battle, unit);
    }
}
