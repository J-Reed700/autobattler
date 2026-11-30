using AstralBreach.Application.Ports;
using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;
using AstralBreach.Application.Validation;
using AstralBreach.Client.Diagnostics;
using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Meta;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;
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
    private IMetaRepository _metaRepository = null!;
    private MetaProfile _metaProfile = MetaProfile.Empty;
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

    public override void _Ready()
    {
        SetAnchorsPreset(LayoutPreset.FullRect);
        Theme = AstralUiKit.BuildGlobalTheme();

        string dataDir = ResolveDataDirectory();
        _catalog = JsonContentCatalog.LoadFromDirectory(dataDir);
        ContentValidator.CreateDefault().Validate(_catalog).ThrowIfInvalid();
        _battleFactory = new BattleFactory(_catalog);

        string savePath = ProjectSettings.GlobalizePath("user://astral_breach_run_save.json");
        _runRepository = new JsonRunRepository(savePath);

        string metaPath = ProjectSettings.GlobalizePath("user://astral_breach_meta_profile.json");
        _metaRepository = new JsonMetaRepository(metaPath);
        SaveLoadResult<MetaProfile> meta = _metaRepository.Load();
        if (meta.IsUnusable)
        {
            GD.PushWarning($"Meta profile unusable ({meta.Status}), moved aside and starting fresh: {meta.Diagnostic}");
            _metaRepository.PreserveUnreadableSave();
        }

        _metaProfile = meta.Value ?? MetaProfile.Empty;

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
        _battleScreen.CosmeticUnlockedInBattle += OnCosmeticUnlocked;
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
            if (_runSession.BuyShopCard(idx).Success)
            {
                _sfx.PlayPurchase();
                SyncCurrentPhaseScreen();
            }
        };
        _voidMarketView.BuyItemRequested += idx =>
        {
            if (_runSession is null) return;
            if (_runSession.BuyShopItem(idx).Success)
            {
                _sfx.PlayPurchase();
                SyncCurrentPhaseScreen();
            }
        };
        _voidMarketView.BuyRelicRequested += idx =>
        {
            if (_runSession is null) return;
            if (_runSession.BuyShopRelic(idx).Success)
            {
                _sfx.PlayPromote();
                SyncCurrentPhaseScreen();
            }
        };
        _voidMarketView.RemoveCardRequested += runCardId =>
        {
            if (_runSession is null) return;
            if (_runSession.RemoveShopCard(runCardId).Success)
            {
                _sfx.PlayUiClick();
                SyncCurrentPhaseScreen();
            }
        };
        _voidMarketView.RerollShopRequested += () =>
        {
            if (_runSession is null) return;
            if (_runSession.RerollShop().Success)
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
            if (_runSession.ResolveAnomalyChoice(choiceIdx).Success)
            {
                _sfx.PlayAbilityCast();
                SyncCurrentPhaseScreen();
            }
        };

        _reliquaryVaultView = AddScreen(new ReliquaryVaultView { Name = "ReliquaryVaultView" });
        _reliquaryVaultView.ClaimItemRequested += () =>
        {
            if (_runSession is null) return;
            if (_runSession.ClaimVaultItem().Success)
            {
                _sfx.PlayPromote();
                SyncCurrentPhaseScreen();
            }
        };
        _reliquaryVaultView.ClaimRelicRequested += () =>
        {
            if (_runSession is null) return;
            if (_runSession.ClaimVaultRelic().Success)
            {
                _sfx.PlayPromote();
                SyncCurrentPhaseScreen();
            }
        };
        _reliquaryVaultView.ClaimSalvageCacheRequested += () =>
        {
            if (_runSession is null) return;
            if (_runSession.ClaimVaultSalvageCache().Success)
            {
                _sfx.PlayPurchase();
                SyncCurrentPhaseScreen();
            }
        };

        _armoryRelayView = AddScreen(new ArmoryRelayView { Name = "ArmoryRelayView" });
        _armoryRelayView.ClaimGearRequested += itemId =>
        {
            if (_runSession is null) return;
            if (_runSession.ClaimArmoryGear(itemId).Success)
            {
                _sfx.PlayPromote();
                SyncCurrentPhaseScreen();
            }
        };
        _armoryRelayView.ClaimCardRequested += cardId =>
        {
            if (_runSession is null) return;
            if (_runSession.ClaimArmoryCard(cardId).Success)
            {
                _sfx.PlayPurchase();
                SyncCurrentPhaseScreen();
            }
        };
        _armoryRelayView.ReplicateDeckCardRequested += runCardId =>
        {
            if (_runSession is null) return;
            if (_runSession.ReplicateDeckCardAtArmory(runCardId).Success)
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
            if (_runSession.ClaimActTransitionRelic(relicId).Success)
            {
                _sfx.PlayPromote();
                SyncCurrentPhaseScreen();
            }
        };
        _actTransitionScreen.ProceedToNextActRequested += () =>
        {
            if (_runSession is null) return;
            if (_runSession.ProceedToNextAct().Success)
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
            if (_runSession is not null)
            {
                ulong nextSeed = (ulong)Time.GetTicksMsec() ^ 0xA57A1B3EUL;
                OnStartNewRun(_runSession.Run.Commander.Id, _runSession.Run.Mode, nextSeed, _runSession.Run.BreachDepth);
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
        _titleScreen.Configure(_catalog, HasLoadableSavedRun(), _metaProfile);
        _titleScreen.Visible = true;
    }

    private bool HasLoadableSavedRun()
    {
        SaveLoadResult<ResumableRun> inspection = SavedRunResumer.Inspect(_catalog, _runRepository);
        if (inspection.IsUnusable)
        {
            GD.PushWarning($"Saved run can't be continued ({inspection.Status}): {inspection.Diagnostic}");
        }

        return inspection.IsLoaded;
    }

    private void OnStartNewRun(CommanderDefId commanderId, BattleModeKind mode, ulong seed, int breachDepth)
    {
        _sfx.PlayDeploy();
        _runSession = RunSession.StartNewRun(
            commanderId: commanderId,
            mode: mode,
            seed: seed,
            catalog: _catalog,
            battleFactory: _battleFactory,
            repository: _runRepository,
            breachDepth: breachDepth);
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
            _titleScreen.Configure(_catalog, hasSavedRun: false, _metaProfile);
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
        if (res.Success)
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
        BattleModeKind next = _runSession.Run.Mode == BattleModeKind.TacticalClash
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

    private void OpenDeckViewer()
    {
        if (_runSession is null)
        {
            return;
        }

        _deckOverlay.ShowDeck(_runSession.GetSnapshot(), _catalog, _metaProfile);
        _deckOverlay.Visible = true;
    }

    private void OnCosmeticUnlocked(CosmeticDefId cosmeticId)
    {
        MetaProfile updated = _metaProfile.UnlockCosmetic(cosmeticId);
        if (!ReferenceEquals(updated, _metaProfile))
        {
            _metaProfile = updated;
            _metaRepository.Save(_metaProfile);
        }
    }

    private void OnEquipCosmeticRequested(CommanderDefId commanderId, CosmeticSlot slot, CosmeticDefId? cosmeticId)
    {
        if (cosmeticId.HasValue)
        {
            _metaProfile = _metaProfile.UnlockCosmetic(cosmeticId.Value);
        }

        _metaProfile = _metaProfile.EquipCosmetic(commanderId, slot, cosmeticId);
        _metaRepository.Save(_metaProfile);
        _sfx.PlayUiClick();
        _battleScreen.RefreshHeroCosmetics(_metaProfile);

        if (_runSession is not null && _deckOverlay.Visible)
        {
            _deckOverlay.ShowDeck(_runSession.GetSnapshot(), _catalog, _metaProfile);
        }
    }

    private void HandleArmoryMutation(Func<RunSession, RunOperationResult> operation, bool isEquip)
    {
        if (_runSession is null || !operation(_runSession).Success)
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
        _deckOverlay.ShowDeck(snap, _catalog, _metaProfile);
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
                if (snap.PendingReward?.CosmeticReward is CosmeticDefId rewardCosmetic)
                {
                    OnCosmeticUnlocked(rewardCosmetic);
                }
                _battleScreen.BindRunBattle(_runSession, _catalog, _sfx, _metaProfile);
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

                if (snap.PendingActTransition?.CosmeticReward is CosmeticDefId bossCosmetic)
                {
                    OnCosmeticUnlocked(bossCosmetic);
                }

                _actTransitionScreen.Refresh(snap, _catalog, _metaProfile);
                _actTransitionScreen.Visible = true;
                break;

            case RunPhase.Victory:
            case RunPhase.Defeat:
                if (snap.VictoryCosmeticReward is CosmeticDefId victoryCosmetic)
                {
                    _metaProfile = _metaProfile.UnlockCosmetic(victoryCosmetic);
                }

                MetaProfile updatedMeta = _metaProfile.RecordRun(new RunHistoryEntry(
                    RunId: snap.RunId,
                    Seed: snap.Seed,
                    CommanderId: snap.CommanderId,
                    CommanderName: snap.CommanderName,
                    Mode: snap.Mode,
                    BreachDepth: snap.BreachDepth,
                    Victory: snap.Phase == RunPhase.Victory,
                    ActReached: snap.ActNumber,
                    BattlesWon: snap.BattlesWon,
                    ElitesDefeated: snap.ElitesDefeated,
                    CompletedAtUtc: DateTimeOffset.UtcNow));
                if (!ReferenceEquals(updatedMeta, _metaProfile))
                {
                    _metaProfile = updatedMeta;
                    _metaRepository.Save(_metaProfile);
                }

                _runEndScreen.ShowSummary(
                    snap,
                    _catalog,
                    _battleScreen.LastKillingBlowSummary,
                    _battleScreen.LastCommanderDamageEvents,
                    _metaProfile);
                _runEndScreen.Visible = true;
                break;
        }
    }

    private static string ResolveDataDirectory()
    {
        string[] roots =
        [
            ProjectSettings.GlobalizePath("res://"),
            AppContext.BaseDirectory,
            Directory.GetCurrentDirectory()
        ];

        foreach (string root in roots)
        {
            var dir = new DirectoryInfo(root);
            while (dir is not null)
            {
                string candidate = Path.Combine(dir.FullName, "data");
                if (File.Exists(Path.Combine(candidate, "units.json")))
                {
                    return candidate;
                }

                dir = dir.Parent;
            }
        }

        throw new DirectoryNotFoundException("Could not locate 'data/units.json' relative to the Godot project.");
    }
}
