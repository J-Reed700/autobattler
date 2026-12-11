using AstralBreach.Application.Snapshots;

namespace AstralBreach.Application.Tests.Persistence;

/// <summary>Asserts that a run read back from its save is the run that was saved, field by field.</summary>
internal static class RunSnapshotAssertions
{
    public static void AssertEquivalent(RunSnapshot expected, RunSnapshot actual)
    {
        AssertSettingsAndCommander(expected, actual);
        AssertProgress(expected, actual);
        AssertRoute(expected, actual);
        AssertInventory(expected, actual);
        AssertBoth(expected.PhaseState.PendingReward, actual.PhaseState.PendingReward, AssertRewardEquivalent);
        AssertBoth(expected.PhaseState.Stops.ActiveShop, actual.PhaseState.Stops.ActiveShop, AssertShopEquivalent);
        AssertBoth(expected.PhaseState.Stops.ActiveForge, actual.PhaseState.Stops.ActiveForge, AssertForgeEquivalent);
        AssertBoth(expected.PhaseState.ActiveEvent, actual.PhaseState.ActiveEvent, AssertEventEquivalent);
        AssertBoth(expected.PhaseState.PendingActTransition, actual.PhaseState.PendingActTransition, AssertTransitionEquivalent);
        AssertMap(expected, actual);
    }

    private static void AssertSettingsAndCommander(RunSnapshot expected, RunSnapshot actual)
    {
        Assert.Equal(expected.Settings.RunId, actual.Settings.RunId);
        Assert.Equal(expected.Settings.Seed, actual.Settings.Seed);
        Assert.Equal(expected.Commander.Definition.Id, actual.Commander.Definition.Id);
        Assert.Equal(expected.Commander.Definition.Name, actual.Commander.Definition.Name);
        Assert.Equal(expected.Commander.Definition.Blurb.Title, actual.Commander.Definition.Blurb.Title);
        Assert.Equal(expected.Commander.Definition.FactionTag, actual.Commander.Definition.FactionTag);
        Assert.Equal(expected.Settings.Mode, actual.Settings.Mode);
        Assert.Equal(expected.Commander.CurrentHp, actual.Commander.CurrentHp);
        Assert.Equal(expected.Commander.MaxHp, actual.Commander.MaxHp);
        Assert.Equal(expected.Commander.EquippedItemIds, actual.Commander.EquippedItemIds);
    }

    private static void AssertProgress(RunSnapshot expected, RunSnapshot actual)
    {
        Assert.Equal(expected.Progress.ActNumber, actual.Progress.ActNumber);
        Assert.Equal(expected.Phase, actual.Phase);
        Assert.Equal(expected.Progress.LastOutcome, actual.Progress.LastOutcome);
        Assert.Equal(expected.Progress.BattlesWon, actual.Progress.BattlesWon);
        Assert.Equal(expected.Progress.ElitesDefeated, actual.Progress.ElitesDefeated);
        Assert.Equal(expected.Progress.TotalActs, actual.Progress.TotalActs);
        Assert.Equal(expected.Progress.FloorsCleared, actual.Progress.FloorsCleared);
        Assert.Equal(expected.Progress.VictoryTier, actual.Progress.VictoryTier);
    }

    private static void AssertRoute(RunSnapshot expected, RunSnapshot actual)
    {
        Assert.Equal(expected.Map.Route.CurrentNodeId, actual.Map.Route.CurrentNodeId);
        Assert.Equal(expected.Map.Route.VisitedNodeIds, actual.Map.Route.VisitedNodeIds);
        Assert.Equal(expected.Map.Route.ReachableNodeIds, actual.Map.Route.ReachableNodeIds);
    }

    private static void AssertMap(RunSnapshot expected, RunSnapshot actual)
    {
        Assert.Equal(expected.Map.BossNodeId, actual.Map.BossNodeId);
        Assert.Equal(expected.Map.Nodes.Count, actual.Map.Nodes.Count);
        Assert.Equal(expected.Map.ActNumber, actual.Map.ActNumber);
    }

    private static void AssertInventory(RunSnapshot expected, RunSnapshot actual)
    {
        Assert.Equal(expected.Inventory.Salvage, actual.Inventory.Salvage);
        Assert.Equal(expected.Inventory.Deck.Count, actual.Inventory.Deck.Count);
        for (int i = 0; i < expected.Inventory.Deck.Count; i++)
        {
            RunCardSnapshot expectedCard = expected.Inventory.Deck[i];
            RunCardSnapshot actualCard = actual.Inventory.Deck[i];
            RunCardGearSnapshot actualGear = actualCard.Loadout.Gear with { EquippedItemIds = expectedCard.Loadout.Gear.EquippedItemIds };
            Assert.Equal(expectedCard, actualCard with { Loadout = actualCard.Loadout with { Gear = actualGear } });
            Assert.Equal(expectedCard.Loadout.Gear.EquippedItemIds, actualCard.Loadout.Gear.EquippedItemIds);
        }

        Assert.Equal(expected.Inventory.Relics, actual.Inventory.Relics);
        Assert.Equal(expected.Inventory.ItemStash, actual.Inventory.ItemStash);
    }

    private static void AssertRewardEquivalent(BattleRewardSnapshot expected, BattleRewardSnapshot actual)
    {
        Assert.Equal(expected.SalvageReward, actual.SalvageReward);
        Assert.Equal(expected.CardChoices, actual.CardChoices);
        Assert.Equal(expected.MajorSpoils.Relic, actual.MajorSpoils.Relic);
        Assert.Equal(expected.CardClaimed, actual.CardClaimed);
        Assert.Equal(expected.MajorSpoils.Item, actual.MajorSpoils.Item);
    }

    private static void AssertShopEquivalent(ShopSnapshot expected, ShopSnapshot actual)
    {
        Assert.Equal(expected.Cards, actual.Cards);
        Assert.Equal(expected.Relics, actual.Relics);
        Assert.Equal(expected.Items, actual.Items);
        Assert.Equal(expected.CardRemoval, actual.CardRemoval);
    }

    private static void AssertForgeEquivalent(ForgeCampSnapshot expected, ForgeCampSnapshot actual)
    {
        Assert.Equal(expected.AscensionOffers.Count, actual.AscensionOffers.Count);
        for (int i = 0; i < expected.AscensionOffers.Count; i++)
        {
            AssertForgeOfferEquivalent(expected.AscensionOffers[i], actual.AscensionOffers[i]);
        }
    }

    private static void AssertForgeOfferEquivalent(ForgeAscensionOfferSnapshot expected, ForgeAscensionOfferSnapshot actual)
    {
        Assert.Equal(expected.Tribute, actual.Tribute);
        Assert.Equal(expected.VeteranPrice, actual.VeteranPrice);
        Assert.Equal(expected.ApexPrice, actual.ApexPrice);
        Assert.Equal(expected.Sacrifices.Required, actual.Sacrifices.Required);
        Assert.Equal(expected.Sacrifices.DestroysNothing, actual.Sacrifices.DestroysNothing);
        Assert.Equal(expected.Sacrifices.EligibleGear, actual.Sacrifices.EligibleGear);
        Assert.Equal(expected.Sacrifices.EligibleRelics, actual.Sacrifices.EligibleRelics);
        Assert.Equal(expected.AscensionOptions.Count, actual.AscensionOptions.Count);
        for (int i = 0; i < expected.AscensionOptions.Count; i++)
        {
            ForgeAscensionOptionSnapshot expectedOption = expected.AscensionOptions[i];
            ForgeAscensionOptionSnapshot actualOption = actual.AscensionOptions[i];
            Assert.Equal(expectedOption.TargetCardId, actualOption.TargetCardId);
            Assert.Equal(expectedOption.Price, actualOption.Price);
            Assert.Equal(expectedOption.EligibleSacrificeCardIds, actualOption.EligibleSacrificeCardIds);
            Assert.Equal(expectedOption.CanAscendNow, actualOption.CanAscendNow);
        }
    }

    private static void AssertEventEquivalent(AnomalyEventSnapshot expected, AnomalyEventSnapshot actual)
    {
        Assert.Equal(expected.Definition, actual.Definition);
        Assert.Equal(expected.Choices, actual.Choices);
    }

    private static void AssertTransitionEquivalent(ActTransitionSnapshot expected, ActTransitionSnapshot actual)
    {
        Assert.Equal(expected.CompletedActNumber, actual.CompletedActNumber);
        Assert.Equal(expected.NextActNumber, actual.NextActNumber);
        Assert.Equal(expected.Awards.SalvageAwarded, actual.Awards.SalvageAwarded);
        Assert.Equal(expected.Awards.HpRestored, actual.Awards.HpRestored);
        Assert.Equal(expected.Awards.MaxHpBonus, actual.Awards.MaxHpBonus);
        Assert.Equal(expected.RelicChoices, actual.RelicChoices);
        Assert.Equal(expected.ClaimedRelicId, actual.ClaimedRelicId);
        Assert.Equal(expected.Threshold, actual.Threshold);
    }

    /// <summary>Both are absent, or both are present and <paramref name="assertEquivalent"/> accepts them.</summary>
    private static void AssertBoth<T>(T? expected, T? actual, Action<T, T> assertEquivalent)
        where T : class
    {
        Assert.Equal(expected is null, actual is null);
        if (expected is not null && actual is not null)
        {
            assertEquivalent(expected, actual);
        }
    }
}
