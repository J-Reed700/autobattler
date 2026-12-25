namespace AstralBreach.Client.Scenes.UI;

/// <summary>Connects screen and overlay signals onto <see cref="GameApp"/> handlers.</summary>
internal static class GameAppWiring
{
    public static void WireAll(GameAppScreens screens, GameApp app)
    {
        WireTitleAndMap(screens, app);
        WireBattleAndForge(screens, app);
        WireMarketAndShrine(screens, app);
        WireVaultAndArmory(screens, app);
        WireTransitionAndEnd(screens, app);
        WireLeaderboardOverlay(screens, app);
        WireDeckOverlay(screens, app);
    }

    private static void WireTitleAndMap(GameAppScreens screens, GameApp app)
    {
        screens.Title.StartRunRequested += app.OnStartNewRun;
        screens.Title.ContinueRunRequested += app.OnContinueRun;
        screens.Title.OpenLeaderboardRequested += () => app.OpenLeaderboard(highlightRunId: null);
        screens.Title.EquipCosmeticRequested += app.OnEquipCosmeticRequested;

        screens.ActMap.NodeSelected += app.OnMapNodeSelected;
        screens.ActMap.ViewDeckRequested += app.OpenDeckViewer;
        screens.ActMap.ToggleModeRequested += app.OnToggleRunMode;
        screens.ActMap.SaveAndReturnToTitleRequested += app.OnSaveAndReturnToTitle;
        screens.ActMap.AwakenActBossRequested += () => app.ExecuteRunAction(s => s.AwakenActBoss(), sfx => sfx.PlayWaveHorn());
    }

    private static void WireBattleAndForge(GameAppScreens screens, GameApp app)
    {
        screens.Battle.ViewDeckRequested += app.OpenDeckViewer;
        screens.Battle.ReturnToMapRequested += app.SyncCurrentPhaseScreen;
        screens.Battle.RunEndedRequested += app.SyncCurrentPhaseScreen;
        screens.Battle.SaveAndMenuRequested += app.OnSaveAndReturnToTitle;
        screens.Battle.EquipCosmeticRequested += app.OnEquipCosmeticRequested;

        screens.ForgeCamp.RestRequested += () => app.ExecuteRunAction(s => s.UseForgeRest(), sfx => sfx.PlayShield());
        screens.ForgeCamp.UpgradeCardRequested += id => app.ExecuteRunAction(s => s.UseForgeUpgrade(id), sfx => sfx.PlayPromote());
        screens.ForgeCamp.EnchantCardRequested += (id, ench) => app.ExecuteRunAction(s => s.UseForgeEnchant(id, ench), sfx => sfx.PlayPromote());
        screens.ForgeCamp.AscendCardRequested += (id, payment) => app.ExecuteRunAction(s => s.UseForgeAscend(id, payment), sfx => sfx.PlayPromote());
    }

    private static void WireMarketAndShrine(GameAppScreens screens, GameApp app)
    {
        screens.VoidMarket.BuyCardRequested += idx => app.ExecuteRunAction(s => s.BuyShopCard(idx), sfx => sfx.PlayPurchase());
        screens.VoidMarket.BuyItemRequested += idx => app.ExecuteRunAction(s => s.BuyShopItem(idx), sfx => sfx.PlayPurchase());
        screens.VoidMarket.BuyRelicRequested += idx => app.ExecuteRunAction(s => s.BuyShopRelic(idx), sfx => sfx.PlayPromote());
        screens.VoidMarket.RemoveCardRequested += id => app.ExecuteRunAction(s => s.RemoveShopCard(id), sfx => sfx.PlayUiClick());
        screens.VoidMarket.RerollShopRequested += () => app.ExecuteRunAction(s => s.RerollShop(), sfx => sfx.PlayUiClick());
        screens.VoidMarket.LeaveShopRequested += () => app.ExecuteRunAction(s => s.LeaveShop(), sfx => sfx.PlayUiClick());

        screens.AnomalyShrine.ChoiceSelected += idx => app.ExecuteRunAction(s => s.ResolveAnomalyChoice(idx), sfx => sfx.PlayAbilityCast());
    }

    private static void WireVaultAndArmory(GameAppScreens screens, GameApp app)
    {
        screens.ReliquaryVault.ClaimItemRequested += () => app.ExecuteRunAction(s => s.ClaimVaultItem(), sfx => sfx.PlayPromote());
        screens.ReliquaryVault.ClaimRelicRequested += () => app.ExecuteRunAction(s => s.ClaimVaultRelic(), sfx => sfx.PlayPromote());
        screens.ReliquaryVault.ClaimSalvageCacheRequested += () => app.ExecuteRunAction(s => s.ClaimVaultSalvageCache(), sfx => sfx.PlayPurchase());

        screens.ArmoryRelay.ClaimGearRequested += id => app.ExecuteRunAction(s => s.ClaimArmoryGear(id), sfx => sfx.PlayPromote());
        screens.ArmoryRelay.ClaimCardRequested += id => app.ExecuteRunAction(s => s.ClaimArmoryCard(id), sfx => sfx.PlayPurchase());
        screens.ArmoryRelay.ReplicateDeckCardRequested += id => app.ExecuteRunAction(s => s.ReplicateDeckCardAtArmory(id), sfx => sfx.PlayPromote());
        screens.ArmoryRelay.LeaveRequested += () => app.ExecuteRunAction(s => s.LeaveArmoryRelay(), sfx => sfx.PlayUiClick());
    }

    private static void WireTransitionAndEnd(GameAppScreens screens, GameApp app)
    {
        screens.ActTransition.EquipCosmeticRequested += app.OnEquipCosmeticRequested;
        screens.ActTransition.RelicSelected += id => app.ExecuteRunAction(s => s.ClaimActTransitionRelic(id), sfx => sfx.PlayPromote());
        screens.ActTransition.ProceedToNextActRequested += () => app.ExecuteRunAction(s => s.ProceedToNextAct(), sfx => sfx.PlayDeploy());
        screens.ActTransition.ExtractRequested += () => app.ExecuteRunAction(s => s.ExtractForVictory(), sfx => sfx.PlayPromote());

        screens.RunEnd.EquipCosmeticRequested += app.OnEquipCosmeticRequested;
        screens.RunEnd.OpenLeaderboardRequested += runId => app.OpenLeaderboard(runId);
        screens.RunEnd.PlayAgainRequested += app.OnPlayAgainRequested;
        screens.RunEnd.ReturnToTitleRequested += app.OnReturnToTitleRequested;
    }

    private static void WireLeaderboardOverlay(GameAppScreens screens, GameApp app)
    {
        screens.Leaderboard.CloseRequested += app.OnCloseLeaderboardRequested;
        screens.Leaderboard.ReplaySeedRequested += app.OnReplaySeedRequested;
    }

    private static void WireDeckOverlay(GameAppScreens screens, GameApp app)
    {
        screens.DeckOverlay.CloseRequested += app.OnCloseDeckRequested;
        screens.DeckOverlay.EquipItemOnCardRequested += (runCardId, itemId) =>
            app.HandleArmoryMutation(s => s.EquipItemOnCard(runCardId, itemId), sfx => sfx.PlayPromote());
        screens.DeckOverlay.UnequipItemFromCardRequested += (runCardId, itemId) =>
            app.HandleArmoryMutation(s => s.UnequipItemFromCard(runCardId, itemId), sfx => sfx.PlayUiClick());
        screens.DeckOverlay.EquipItemOnCommanderRequested += itemId =>
            app.HandleArmoryMutation(s => s.EquipItemOnCommander(itemId), sfx => sfx.PlayPromote());
        screens.DeckOverlay.UnequipItemFromCommanderRequested += itemId =>
            app.HandleArmoryMutation(s => s.UnequipItemFromCommander(itemId), sfx => sfx.PlayUiClick());
        screens.DeckOverlay.EquipCosmeticRequested += app.OnEquipCosmeticRequested;
    }
}
