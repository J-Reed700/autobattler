using AstralBreach.Application.Ports;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Run;

namespace AstralBreach.Application.Services;

/// <summary>Copies a run into a <see cref="RunSnapshot"/>, resolving the content its ids name from the catalog.</summary>
internal static class RunSnapshotBuilder
{
    public static RunSnapshot Build(RunAggregate run, IContentCatalog catalog) => new(
        Phase: run.Phase,
        Settings: new RunSettingsSnapshot(run.RunId, run.Seed, run.Mode, run.BreachDepth),
        Commander: Commander(run),
        Progress: new RunProgressSnapshot(
            ActNumber: run.ActNumber,
            TotalActs: RunActs.Total,
            FloorsCleared: run.FloorsCleared,
            BattlesWon: run.BattlesWon,
            ElitesDefeated: run.ElitesDefeated,
            LastOutcome: LastOutcome(run.LastOutcome),
            VictoryTier: run.VictoryTier),
        Map: ActMapSnapshotBuilder.Build(run, catalog),
        Inventory: Inventory(run, catalog),
        PhaseState: PhaseState(run, catalog));

    private static RoomOutcomeSnapshot? LastOutcome(RoomOutcome? outcome) =>
        outcome is null ? null : new RoomOutcomeSnapshot(outcome.Kind, outcome.Salvage, outcome.ResultText);

    private static RunCommanderSnapshot Commander(RunAggregate run)
    {
        int hpAfter = ForgeRest.HpAfter(run.CurrentHp, run.MaxHp);
        return new(
            run.Commander,
            run.CurrentHp,
            run.MaxHp,
            [.. run.CommanderEquippedItemIds],
            new ForgeRestSnapshot(
                ForgeRest.MaxHpPercent, ForgeRest.Heal(run.MaxHp), hpAfter, hpAfter - run.CurrentHp));
    }

    private static RunInventorySnapshot Inventory(RunAggregate run, IContentCatalog catalog) => new(
        Salvage: run.Salvage,
        Deck: [.. run.Deck.Select(entry => ToSnapshot(entry, catalog))],
        Relics: [.. run.Relics.Select(catalog.GetRelic)],
        ItemStash: [.. run.ItemStash],
        MinimumDeckSize: RunDeck.MinimumSize,
        MaxItemsPerUnit: RunLoadout.MaxItemsPerUnit);

    private static RunCardSnapshot ToSnapshot(RunCardEntry entry, IContentCatalog catalog)
    {
        CardDefinition cardDef = catalog.GetCard(entry.CardDefId);
        CardEnchantmentDefinition? enchantment = entry.EnchantmentId.HasValue
            ? catalog.GetEnchantment(entry.EnchantmentId.Value)
            : null;

        UnitStats? deployedStats = cardDef.Play.DeployUnitDefId is { } unitId
            ? DeployedUnitStats.For(
                catalog.GetUnit(unitId),
                entry.StartingTier,
                entry.UpgradeLevel,
                enchantment,
                entry.EquippedItemIds.Select(catalog.GetItem))
            : null;

        return new RunCardSnapshot(
            RunCardId: entry.RunCardId,
            Definition: cardDef,
            IsHero: cardDef.IsHero(catalog.Units),
            Cost: EnergyCostMapper.AtUpgradeLevel(cardDef, entry.UpgradeLevel),
            Forge: new RunCardForgeSnapshot(
                Upgrade: EnergyCostMapper.UpgradeFrom(cardDef, entry.UpgradeLevel),
                CanTakeEnchantment: RunCardKinds.CanTakeEnchantment(cardDef),
                CanAscend: entry.CanAscend(cardDef)),
            Loadout: new RunCardLoadoutSnapshot(
                UpgradeLevel: entry.UpgradeLevel,
                StartingTier: entry.StartingTier,
                Enchantment: enchantment,
                Gear: new RunCardGearSnapshot(
                    CanCarryItems: RunCardKinds.CanCarryItems(cardDef),
                    EquippedItemIds: [.. entry.EquippedItemIds])),
            DeployedStats: deployedStats);
    }

    private static RunPhaseStateSnapshot PhaseState(RunAggregate run, IContentCatalog catalog) => new(
        PendingReward: run.PendingReward is { } reward ? RunPhaseStateMapper.ToSnapshot(reward, catalog) : null,
        ActiveEvent: run.ActiveEventId is { } eventId
            ? new AnomalyEventSnapshot(
                catalog.GetAnomalyEvent(eventId),
                [.. run.OpenShrineChoices().Select(static c => new AnomalyChoiceSnapshot(c.Index, c.Choice, c.Refusal, c.SalvageAffordable))])
            : null,
        PendingActTransition: run.PendingActTransition is { } transition ? RunPhaseStateMapper.ToSnapshot(transition) : null,
        VictoryCosmeticReward: run.VictoryCosmeticReward,
        Stops: new RunStopRoomsSnapshot(
            ActiveShop: run.ActiveShop is { } shop ? RunPhaseStateMapper.ToSnapshot(shop, run, catalog) : null,
            ActiveVault: run.ActiveVault is { } vault ? RunPhaseStateMapper.ToSnapshot(vault) : null,
            ActiveArmory: run.ActiveArmory is { } armory ? RunPhaseStateMapper.ToSnapshot(armory, catalog) : null,
            ActiveForge: run.ActiveForge is not null ? ForgeCampSnapshotMapper.ToSnapshot(run.OpenForgeAscensionOffers()) : null));
}
