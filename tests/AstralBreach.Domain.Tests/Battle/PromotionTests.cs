using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Combat.Abilities;
using AstralBreach.Domain.Combat.Abilities.Execution;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Content.Stats;
using AstralBreach.Domain.Events;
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

        Assert.True(battle.TryPromoteUnit(unit.Id));

        Assert.Equal(2, unit.Tier);
        Assert.Single(unit.AttachedAugments, augment => augment.Id == UnlockId);
    }

    /// <summary>A unit that already carries its tier's unlock, from a card say, does not take it a second time.</summary>
    [Fact]
    public void APromotionDoesNotFitAnUnlockTheUnitAlreadyCarries()
    {
        (BattleAggregate battle, Unit unit) = AnAllyNamingItsOwnUnlock();
        Assert.True(battle.TryAttachAugment(unit.Id, UnlockId));

        Assert.True(battle.TryPromoteUnit(unit.Id));

        Assert.Equal(2, unit.Tier);
        Assert.Single(unit.AttachedAugments, augment => augment.Id == UnlockId);
    }

    /// <summary>
    /// A unit that names no unlock of its own takes the catalog's tier 2 unlock for its movement archetype, then its
    /// tier 3 unlock.
    /// </summary>
    [Fact]
    public void APromotionFitsTheCatalogsUnlockForTheUnitsArchetypeThenTheApexUnlock()
    {
        UnitDefinition ally = new UnitDefinitionBuilder().Named(AllyId, "Net Ally").Build();
        BattleBuilder builder = new BattleBuilder().WithUnit(ally);
        TriggerDefinition[] unlocks = [.. PromotionUnlocks.Inert()];
        foreach (TriggerDefinition unlock in unlocks)
        {
            builder.WithAugment(unlock.Id, unlock);
        }

        BattleAggregate battle = builder.Build();
        Unit? unit = battle.TryDeployUnitFromCard(AllyId, Faction.Player, HexCoord.FromOffset(0, 2), new CardInstanceId(1), DeployedCardLoadouts.Plain);
        Assert.NotNull(unit);

        Assert.True(battle.TryPromoteUnit(unit.Id));
        Assert.True(battle.TryPromoteUnit(unit.Id));

        Assert.Equal(
            [
                unlocks.Single(u => u.Attachment.Unlock is ArchetypeUnlock a && a.Archetype == ally.Profile.MovementArchetype).Id,
                unlocks.Single(u => u.Attachment.Unlock is ApexUnlock).Id
            ],
            unit.AttachedAugments.Select(augment => augment.Id));
    }

    /// <summary>
    /// A card deployed at a starting tier arrives promoted to it with the unlocks of each tier it passes, as a unit
    /// promoted in battle has them, and announces no promotion. An enemy arriving at a tier does not (see
    /// <see cref="SpawnRuleTests"/>): its content is tuned without them.
    /// </summary>
    [Fact]
    public void ACardDeployedAtATierArrivesWithTheUnlocksOfEachTierAndNoPromotionEvent()
    {
        UnitDefinition ally = new UnitDefinitionBuilder().Named(AllyId, "Net Ally").Build();
        BattleBuilder builder = new BattleBuilder().WithUnit(ally);
        TriggerDefinition[] unlocks = [.. PromotionUnlocks.Inert()];
        foreach (TriggerDefinition unlock in unlocks)
        {
            builder.WithAugment(unlock.Id, unlock);
        }

        RecordingEventListener events = RecordingEventListener.AttachTo(builder.Bus);
        BattleAggregate battle = builder.Build();
        var loadout = new DeployedCardLoadout(UpgradeLevel: 0, PromotionTiers.Apex, Enchantment: null, EquippedItems: []);

        Unit? unit = battle.TryDeployUnitFromCard(AllyId, Faction.Player, HexCoord.FromOffset(0, 2), new CardInstanceId(1), loadout);

        Assert.NotNull(unit);
        Assert.Equal(PromotionTiers.Apex, unit.Tier);
        Assert.Equal(
            [
                unlocks.Single(u => u.Attachment.Unlock is ArchetypeUnlock a && a.Archetype == ally.Profile.MovementArchetype).Id,
                unlocks.Single(u => u.Attachment.Unlock is ApexUnlock).Id
            ],
            unit.AttachedAugments.Select(augment => augment.Id));
        Assert.Empty(events.Events.OfType<UnitPromotedEvent>());
    }

    /// <summary>An unlock brings its stat bonuses with it: the unit gains the attack its unlock gives.</summary>
    [Fact]
    public void APromotionsUnlockBringsItsStats()
    {
        int plainAttack = AttackAfterAPromotionWhoseUnlockGives(bonusAttack: 0);

        Assert.Equal(plainAttack + 3, AttackAfterAPromotionWhoseUnlockGives(bonusAttack: 3));
    }

    [Fact]
    public void APromotingAugmentCanPromoteTheCommander()
    {
        var promotingAugmentId = new AugmentDefId("aug_arm_command_standard");
        var promotingAugment = new TriggerDefinition(
            promotingAugmentId,
            "Field Officer Standard",
            "",
            null,
            new TriggerAttachment(Shield: 18, PromotesTarget: true));
        BattleBuilder builder = new BattleBuilder().WithAugment(promotingAugmentId, promotingAugment);
        foreach (TriggerDefinition unlock in PromotionUnlocks.Inert())
        {
            builder.WithAugment(unlock.Id, unlock);
        }

        BattleAggregate battle = builder.Build();

        Assert.True(battle.TryAttachAugment(battle.PlayerCommander.Id, promotingAugmentId));
        Assert.Equal(2, battle.PlayerCommander.Tier);
        Assert.Equal(18, battle.PlayerCommander.Shield);
    }

    [Fact]
    public void APromoteOrderCanPromoteTheCommander()
    {
        BattleBuilder builder = new();
        TriggerDefinition[] unlocks = [.. PromotionUnlocks.Inert()];
        foreach (TriggerDefinition unlock in unlocks)
        {
            builder.WithAugment(unlock.Id, unlock);
        }

        BattleAggregate battle = builder.Build();
        Unit commander = battle.PlayerCommander;
        var ctx = new EffectContext(
            Battle: battle,
            SourceUnit: commander,
            SourceFaction: Faction.Player,
            PrimaryTarget: commander,
            TargetHex: battle.Grid.GetUnitPosition(commander.Id),
            SourceHex: null,
            XValue: 0);

        new EffectExecutor().Execute([TestSteps.PromoteTargetAlly(shield: 20)], ctx);

        Assert.Equal(2, commander.Tier);
        Assert.Equal(20, commander.Shield);
        TriggerDefinition archetypeUnlock = unlocks.Single(u =>
            u.Attachment.Unlock is ArchetypeUnlock a && a.Archetype == commander.Definition.Profile.MovementArchetype);
        Assert.Contains(commander.AttachedAugments, a => a.Id == archetypeUnlock.Id);
    }

    private static int AttackAfterAPromotionWhoseUnlockGives(int bonusAttack)
    {
        (BattleAggregate battle, Unit unit) = AnAllyNamingItsOwnUnlock(bonusAttack);

        Assert.True(battle.TryPromoteUnit(unit.Id));

        Assert.Single(unit.AttachedAugments, augment => augment.Id == UnlockId);
        return unit.Stats.Offense.Attack;
    }

    private static (BattleAggregate Battle, Unit Unit) AnAllyNamingItsOwnUnlock(int bonusAttack = 0)
    {
        UnitDefinition ally = new UnitDefinitionBuilder().Named(AllyId, "Net Ally").UnlockingAtTier2(UnlockId).Build();
        var unlock = new TriggerDefinition(UnlockId, "Net Unlock", "", null, new TriggerAttachment(StatBonuses: new StatModifier { Attack = bonusAttack }));
        BattleAggregate battle = new BattleBuilder().WithUnit(ally).WithAugment(UnlockId, unlock).Build();
        Unit? unit = battle.TryDeployUnitFromCard(AllyId, Faction.Player, HexCoord.FromOffset(0, 2), new CardInstanceId(1), DeployedCardLoadouts.Plain);
        Assert.NotNull(unit);
        return (battle, unit);
    }
}
