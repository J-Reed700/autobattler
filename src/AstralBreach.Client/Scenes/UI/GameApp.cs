using AstralBreach.Application.Ports;
using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;
using AstralBreach.Application.Validation;
using AstralBreach.Client.Diagnostics;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Startup;
using AstralBreach.Domain.Primitives;
using AstralBreach.Infrastructure.Catalogs;
using AstralBreach.Infrastructure.Persistence;
using Godot;

namespace AstralBreach.Client.Scenes.UI;

/// <summary>
/// Root Godot Application Coordinator wiring Content Catalog, Run Persistence, Audio Synth,
/// and all Roguelike screens (Title -> Act Map -> 2.5D 3D Battle / Forge / Market / Shrine -> Run End).
/// </summary>
public sealed partial class GameApp : Control
{
    private IContentCatalog _catalog = null!;
    private BattleFactory _battleFactory = null!;
    private IRunRepository _runRepository = null!;
    private MetaProgression _metaProgression = null!;
    private SfxManager _sfx = null!;
    private RunSession? _runSession;

    private TitleScreen _titleScreen = null!;
    private ActMapScreen _actMapScreen = null!;
    private BattleScreen _battleScreen = null!;
    private ForgeCampView _forgeCampView = null!;
    private VoidMarketView _voidMarketView = null!;
    private AnomalyShrineView _anomalyShrineView = null!;
    private ReliquaryVaultView _reliquaryVaultView = null!;
    private ArmoryRelayView _armoryRelayView = null!;
    private ActTransitionScreen _actTransitionScreen = null!;
    private RunEndScreen _runEndScreen = null!;
    private DeckViewerOverlay _deckOverlay = null!;
    private GlossaryStackOverlay _glossaryOverlay = null!;

    /// <summary>The Hero cosmetics the player owns and wears, as they now stand.</summary>
    private HeroCosmeticsSnapshot HeroCosmetics => _metaProgression.GetSnapshot().Cosmetics;

    public override void _Ready()
    {
        SetAnchorsPreset(LayoutPreset.FullRect);
        Theme = AstralUiKit.BuildGlobalTheme();

        string dataDir = ContentDataDirectory.Locate();
        _catalog = JsonContentCatalog.LoadFromDirectory(dataDir);
        ContentValidator.CreateDefault().Validate(_catalog).ThrowIfInvalid();
        _battleFactory = new BattleFactory(_catalog);

        string savePath = ProjectSettings.GlobalizePath("user://astral_breach_run_save.json");
        _runRepository = new JsonRunRepository(savePath);

        string metaPath = ProjectSettings.GlobalizePath("user://astral_breach_meta_profile.json");
        MetaProgressionLoad meta = MetaProgression.Load(new JsonMetaRepository(metaPath), _catalog);
        if (meta.SaveStatus is SaveLoadStatus.Incompatible or SaveLoadStatus.Corrupt)
        {
            GD.PushWarning($"Meta profile unusable ({meta.SaveStatus}), starting fresh: {meta.Diagnostic}");
        }

        _metaProgression = meta.Progression;

        _sfx = new SfxManager { Name = "SfxManager" };
        AddChild(_sfx);

        BuildScreens();
        ShowTitleScreen();
        SmokeTestDriver.AttachIfRequested(this, () => _runSession);
    }

    private void BuildScreens()
    {
        _titleScreen = AddScreen(new TitleScreen { Name = "TitleScreen" });
        _titleScreen.StartRunRequested += OnStartNewRun;
        _titleScreen.ContinueRunRequested += OnContinueRun;
        _titleScreen.EquipCosmeticRequested += OnEquipCosmeticRequested;

        _actMapScreen = AddScreen(new ActMapScreen { Name = "ActMapScreen" });
        _actMapScreen.NodeSelected += OnMapNodeSelected;
        _actMapScreen.ViewDeckRequested += OpenDeckViewer;
        _actMapScreen.ToggleModeRequested += OnToggleRunMode;
        _actMapScreen.SaveAndReturnToTitleRequested += OnSaveAndReturnToTitle;

        _battleScreen = AddScreen(new BattleScreen { Name = "BattleScreen" });
        _battleScreen.ViewDeckRequested += OpenDeckViewer;
        _battleScreen.ReturnToMapRequested += SyncCurrentPhaseScreen;
        _battleScreen.RunEndedRequested += SyncCurrentPhaseScreen;
        _battleScreen.SaveAndMenuRequested += OnSaveAndReturnToTitle;
        _battleScreen.CosmeticUnlockedInBattle += OnCosmeticUnlockedInBattle;
        _battleScreen.EquipCosmeticRequested += OnEquipCosmeticRequested;

        _forgeCampView = AddScreen(new ForgeCampView { Name = "ForgeCampView" });
        _forgeCampView.RestRequested += () =>
        {
            if (_runSession is null) return;
            _sfx.PlayShield();
            _runSession.UseForgeRest();
            SyncCurrentPhaseScreen();
        };
        _forgeCampView.UpgradeCardRequested += runCardId =>
        {
            if (_runSession is null) return;
            _sfx.PlayPromote();
            _runSession.UseForgeUpgrade(runCardId);
            SyncCurrentPhaseScreen();
        };
        _forgeCampView.EnchantCardRequested += (runCardId, enchantId) =>
        {
            if (_runSession is null) return;
            _sfx.PlayPromote();
            _runSession.UseForgeEnchant(runCardId, enchantId);
            SyncCurrentPhaseScreen();
        };

        _voidMarketView = AddScreen(new VoidMarketView { Name = "VoidMarketView" });
        _voidMarketView.BuyCardRequested += idx =>
        {
            if (_runSession is null) return;
            if (_runSession.BuyShopCard(idx).Succeeded)
            {
                _sfx.PlayPurchase();
                SyncCurrentPhaseScreen();
            }
        };
        _voidMarketView.BuyItemRequested += idx =>
        {
            if (_runSession is null) return;
            if (_runSession.BuyShopItem(idx).Succeeded)
            {
                _sfx.PlayPurchase();
                SyncCurrentPhaseScreen();
            }
        };
        _voidMarketView.BuyRelicRequested += idx =>
        {
            if (_runSession is null) return;
            if (_runSession.BuyShopRelic(idx).Succeeded)
            {
                _sfx.PlayPromote();
                SyncCurrentPhaseScreen();
            }
        };
        _voidMarketView.RemoveCardRequested += runCardId =>
        {
            if (_runSession is null) return;
            if (_runSession.RemoveShopCard(runCardId).Succeeded)
            {
                _sfx.PlayUiClick();
                SyncCurrentPhaseScreen();
            }
        };
        _voidMarketView.RerollShopRequested += () =>
        {
            if (_runSession is null) return;
            if (_runSession.RerollShop().Succeeded)
            {
                _sfx.PlayUiClick();
                SyncCurrentPhaseScreen();
            }
        };
        _voidMarketView.LeaveShopRequested += () =>
        {
            if (_runSession is null) return;
            _sfx.PlayUiClick();
            _runSession.LeaveShop();
            SyncCurrentPhaseScreen();
        };

        _anomalyShrineView = AddScreen(new AnomalyShrineView { Name = "AnomalyShrineView" });
        _anomalyShrineView.ChoiceSelected += choiceIdx =>
        {
            if (_runSession is null) return;
            if (_runSession.ResolveAnomalyChoice(choiceIdx).Succeeded)
            {
                _sfx.PlayAbilityCast();
                SyncCurrentPhaseScreen();
            }
        };

        _reliquaryVaultView = AddScreen(new ReliquaryVaultView { Name = "ReliquaryVaultView" });
        _reliquaryVaultView.ClaimItemRequested += () =>
        {
            if (_runSession is null) return;
            if (_runSession.ClaimVaultItem().Succeeded)
            {
                _sfx.PlayPromote();
                SyncCurrentPhaseScreen();
            }
        };
        _reliquaryVaultView.ClaimRelicRequested += () =>
        {
            if (_runSession is null) return;
            if (_runSession.ClaimVaultRelic().Succeeded)
            {
                _sfx.PlayPromote();
                SyncCurrentPhaseScreen();
            }
        };
        _reliquaryVaultView.ClaimSalvageCacheRequested += () =>
        {
            if (_runSession is null) return;
            if (_runSession.ClaimVaultSalvageCache().Succeeded)
            {
                _sfx.PlayPurchase();
                SyncCurrentPhaseScreen();
            }
        };

        _armoryRelayView = AddScreen(new ArmoryRelayView { Name = "ArmoryRelayView" });
        _armoryRelayView.ClaimGearRequested += itemId =>
        {
            if (_runSession is null) return;
            if (_runSession.ClaimArmoryGear(itemId).Succeeded)
            {
                _sfx.PlayPromote();
                SyncCurrentPhaseScreen();
            }
        };
        _armoryRelayView.ClaimCardRequested += cardId =>
        {
            if (_runSession is null) return;
            if (_runSession.ClaimArmoryCard(cardId).Succeeded)
            {
                _sfx.PlayPurchase();
                SyncCurrentPhaseScreen();
            }
        };
        _armoryRelayView.ReplicateDeckCardRequested += runCardId =>
        {
            if (_runSession is null) return;
            if (_runSession.ReplicateDeckCardAtArmory(runCardId).Succeeded)
            {
                _sfx.PlayPromote();
                SyncCurrentPhaseScreen();
            }
        };
        _armoryRelayView.LeaveRequested += () =>
        {
            if (_runSession is null) return;
            _sfx.PlayUiClick();
            _runSession.LeaveArmoryRelay();
            SyncCurrentPhaseScreen();
        };

        _actTransitionScreen = AddScreen(new ActTransitionScreen { Name = "ActTransitionScreen" });
        _actTransitionScreen.EquipCosmeticRequested += OnEquipCosmeticRequested;
        _actTransitionScreen.RelicSelected += relicId =>
        {
            if (_runSession is null) return;
            if (_runSession.ClaimActTransitionRelic(relicId).Succeeded)
            {
                _sfx.PlayPromote();
                SyncCurrentPhaseScreen();
            }
        };
        _actTransitionScreen.ProceedToNextActRequested += () =>
        {
            if (_runSession is null) return;
            if (_runSession.ProceedToNextAct().Succeeded)
            {
                _sfx.PlayDeploy();
                SyncCurrentPhaseScreen();
            }
        };

        _runEndScreen = AddScreen(new RunEndScreen { Name = "RunEndScreen" });
        _runEndScreen.EquipCosmeticRequested += OnEquipCosmeticRequested;
        _runEndScreen.PlayAgainRequested += () =>
        {
            _sfx.PlayUiClick();
            if (_runSession?.GetSnapshot() is { } finished)
            {
                ulong nextSeed = (ulong)Time.GetTicksMsec() ^ 0xA57A1B3EUL;
                OnStartNewRun(finished.Commander.Definition.Id, finished.Settings.Mode, nextSeed, finished.Settings.BreachDepth);
            }
            else
            {
                ShowTitleScreen();
            }
        };
        _runEndScreen.ReturnToTitleRequested += () =>
        {
            _sfx.PlayUiClick();
            ShowTitleScreen();
        };

        _deckOverlay = AddScreen(new DeckViewerOverlay { Name = "DeckViewerOverlay", ZIndex = 200 });
        _deckOverlay.CloseRequested += () =>
        {
            _sfx.PlayUiClick();
            _deckOverlay.Visible = false;
        };
        _deckOverlay.EquipItemOnCardRequested += (runCardId, itemId) =>
            HandleArmoryMutation(s => s.EquipItemOnCard(runCardId, itemId), isEquip: true);
        _deckOverlay.UnequipItemFromCardRequested += (runCardId, itemId) =>
            HandleArmoryMutation(s => s.UnequipItemFromCard(runCardId, itemId), isEquip: false);
        _deckOverlay.EquipItemOnCommanderRequested += itemId =>
            HandleArmoryMutation(s => s.EquipItemOnCommander(itemId), isEquip: true);
        _deckOverlay.UnequipItemFromCommanderRequested += itemId =>
            HandleArmoryMutation(s => s.UnequipItemFromCommander(itemId), isEquip: false);
        _deckOverlay.EquipCosmeticRequested += OnEquipCosmeticRequested;

        // Mount GlossaryStackOverlay last so reverse-tree _UnhandledInput intercepts Esc/RMB before other screens.
        _glossaryOverlay = AddScreen(new GlossaryStackOverlay { Name = "GlossaryStackOverlay", ZIndex = 300 });
    }

    private T AddScreen<T>(T screen) where T : Control
    {
        screen.SetAnchorsPreset(LayoutPreset.FullRect);
        screen.Visible = false;
        AddChild(screen);
        return screen;
    }

    private void HideAllPrimaryScreens()
    {
        GlossaryHub.CloseAll();
        _titleScreen.Visible = false;
        _actMapScreen.Visible = false;
        _battleScreen.Visible = false;
        _forgeCampView.Visible = false;
        _voidMarketView.Visible = false;
        _anomalyShrineView.Visible = false;
        _reliquaryVaultView.Visible = false;
        _armoryRelayView.Visible = false;
        _actTransitionScreen.Visible = false;
        _runEndScreen.Visible = false;
        _deckOverlay.Visible = false;
    }

    private void ShowTitleScreen()
    {
        HideAllPrimaryScreens();
        _titleScreen.Configure(_catalog, HasLoadableSavedRun(), _metaProgression.GetSnapshot());
        _titleScreen.Visible = true;
    }

    private bool HasLoadableSavedRun()
    {
        SaveLoadResult<ResumableRun> inspection = SavedRunResumer.Inspect(_catalog, _battleFactory, _runRepository);
        if (inspection.IsUnusable)
        {
            GD.PushWarning($"Saved run can't be continued ({inspection.Status}): {inspection.Diagnostic}");
        }

        return inspection.IsLoaded;
    }

    private void OnStartNewRun(CommanderDefId commanderId, BattleModeKind mode, ulong seed, int breachDepth)
    {
        _sfx.PlayDeploy();
        _runSession = RunSession.StartNewRun(new NewRunRequest(commanderId, mode, seed, breachDepth), _catalog, _battleFactory, _runRepository);
        SyncCurrentPhaseScreen();
    }

    private void OnContinueRun()
    {
        _sfx.PlayUiClick();
        SaveLoadResult<RunSession> resume = SavedRunResumer.Resume(_catalog, _battleFactory, _runRepository);
        if (!resume.IsLoaded)
        {
            // Only reachable if the file changed since the title screen inspected it; stay there with Continue disabled.
            GD.PushWarning($"Saved run could not be continued ({resume.Status}): {resume.Diagnostic}");
            _titleScreen.Configure(_catalog, hasSavedRun: false, _metaProgression.GetSnapshot());
            return;
        }

        _runSession = resume.Value;
        SyncCurrentPhaseScreen();
    }

    private void OnMapNodeSelected(MapNodeId nodeId)
    {
        if (_runSession is null)
        {
            return;
        }

        RunOperationResult res = _runSession.SelectMapNode(nodeId);
        if (res.Succeeded)
        {
            _sfx.PlayDeploy();
            SyncCurrentPhaseScreen();
        }
    }

    private void OnToggleRunMode()
    {
        if (_runSession is null)
        {
            return;
        }

        _sfx.PlayUiClick();
        BattleModeKind next = _runSession.GetSnapshot().Settings.Mode == BattleModeKind.TacticalClash
            ? BattleModeKind.RealtimeBlitz
            : BattleModeKind.TacticalClash;
        _runSession.SetMode(next);
        SyncCurrentPhaseScreen();
    }

    private void OnSaveAndReturnToTitle()
    {
        _sfx.PlayUiClick();
        _runSession?.Save();
        ShowTitleScreen();
    }

    /// <summary>Shows the deck drawer drawn from the run as it now stands; a drawer that is open already is redrawn.</summary>
    private void OpenDeckViewer()
    {
        if (_runSession is not null)
        {
            _deckOverlay.ShowDeck(_runSession.GetSnapshot(), _catalog, HeroCosmetics);
        }
    }

    private void OnEquipCosmeticRequested(CommanderDefId commanderId, CosmeticSlot slot, CosmeticDefId? cosmeticId)
    {
        ChangeMetaProgress(meta => CosmeticRequest.Apply(meta, _catalog, commanderId, slot, cosmeticId));
        _sfx.PlayUiClick();
    }

    private void OnCosmeticUnlockedInBattle(CosmeticDefId cosmeticId) =>
        ChangeMetaProgress(meta => meta.UnlockCosmetic(cosmeticId));

    /// <summary>Applies a change to the player's progress, then shows every screen the progress as it now stands.</summary>
    private void ChangeMetaProgress(Action<MetaProgression> change)
    {
        change(_metaProgression);
        MetaSnapshot meta = _metaProgression.GetSnapshot();
        _titleScreen.RefreshMeta(meta);
        _battleScreen.RefreshHeroCosmetics(meta.Cosmetics);
        _actTransitionScreen.RefreshHeroCosmetics(meta.Cosmetics);
        _runEndScreen.RefreshHeroCosmetics(meta.Cosmetics);
        if (_deckOverlay.Visible)
        {
            OpenDeckViewer();
        }
    }

    private void HandleArmoryMutation(Func<RunSession, RunOperationResult> operation, bool isEquip)
    {
        if (_runSession is null || !operation(_runSession).Succeeded)
        {
            return;
        }

        if (isEquip)
        {
            _sfx.PlayPromote();
        }
        else
        {
            _sfx.PlayUiClick();
        }

        RunSnapshot snap = _runSession.GetSnapshot();
        _deckOverlay.ShowDeck(snap, _catalog, HeroCosmetics);
        if (_actMapScreen.Visible)
        {
            _actMapScreen.Refresh(snap, _catalog);
        }
    }

    private void SyncCurrentPhaseScreen()
    {
        if (_runSession is null)
        {
            ShowTitleScreen();
            return;
        }

        bool wasAlreadyActTransition = _actTransitionScreen.Visible;
        HideAllPrimaryScreens();
        RunSnapshot snap = _runSession.GetSnapshot();

        switch (snap.Phase)
        {
            case RunPhase.MapNavigation:
                _actMapScreen.Refresh(snap, _catalog);
                _actMapScreen.Visible = true;
                break;

            case RunPhase.InBattle:
            case RunPhase.BattleReward:
                if (snap.PhaseState.PendingReward?.Cosmetic?.Id is CosmeticDefId rewardCosmetic)
                {
                    ChangeMetaProgress(meta => meta.UnlockCosmetic(rewardCosmetic));
                }
                _battleScreen.BindRunBattle(_runSession, _catalog, _sfx, HeroCosmetics);
                _battleScreen.Visible = true;
                break;

            case RunPhase.ForgeCamp:
                _forgeCampView.Refresh(snap, _catalog);
                _forgeCampView.Visible = true;
                break;

            case RunPhase.VoidMarket:
                _voidMarketView.Refresh(snap, _catalog);
                _voidMarketView.Visible = true;
                break;

            case RunPhase.AnomalyShrine:
                _anomalyShrineView.Refresh(snap, _catalog);
                _anomalyShrineView.Visible = true;
                break;

            case RunPhase.TreasureVault:
                _reliquaryVaultView.Refresh(snap, _catalog);
                _reliquaryVaultView.Visible = true;
                break;

            case RunPhase.ArmoryRelay:
                _armoryRelayView.Refresh(snap, _catalog);
                _armoryRelayView.Visible = true;
                break;

            case RunPhase.ActTransition:
                if (!wasAlreadyActTransition)
                {
                    _sfx.PlayActClear();
                }

                if (snap.PhaseState.PendingActTransition?.CosmeticReward is CosmeticDefId bossCosmetic)
                {
                    ChangeMetaProgress(meta => meta.UnlockCosmetic(bossCosmetic));
                }

                _actTransitionScreen.Refresh(snap, _catalog, HeroCosmetics);
                _actTransitionScreen.Visible = true;
                break;

            case RunPhase.Victory:
            case RunPhase.Defeat:
                ChangeMetaProgress(meta => meta.RecordFinishedRun(_runSession, DateTimeOffset.UtcNow));
                _runEndScreen.ShowSummary(
                    snap, _catalog, HeroCosmetics, _battleScreen.LastKillingBlowSummary, _battleScreen.LastCommanderDamageEvents);
                _runEndScreen.Visible = true;
                break;
        }
    }
}
