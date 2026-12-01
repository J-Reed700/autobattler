using AstralBreach.Application.Ports;
using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Diagnostics;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Presentation.Glossary;
using AstralBreach.Client.Startup;
using AstralBreach.Domain.Primitives;
using AstralBreach.Infrastructure.Persistence;
using Godot;

namespace AstralBreach.Client.Scenes.UI;

/// <summary>
/// Root Godot Application Coordinator wiring Content Catalog, Run Persistence, Audio Synth,
/// and all Roguelike screens (Title -> Act Map -> 2.5D 3D Battle / Forge / Market / Shrine -> Run End).
/// </summary>
public sealed partial class GameApp : Control, IGlossaryRequestHandler
{
    private IContentCatalog _catalog = null!;
    private BattleFactory _battleFactory = null!;
    private IRunRepository _runRepository = null!;
    private MetaProgression _metaProgression = null!;
    private SfxManager _sfx = null!;
    private readonly ArtLibrary _art = new();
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

        _catalog = GameContent.Load();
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
        _titleScreen = AddScreen(new TitleScreen(_art) { Name = "TitleScreen" });
        _titleScreen.StartRunRequested += OnStartNewRun;
        _titleScreen.ContinueRunRequested += OnContinueRun;
        _titleScreen.EquipCosmeticRequested += OnEquipCosmeticRequested;

        _actMapScreen = AddScreen(new ActMapScreen(_art) { Name = "ActMapScreen" });
        _actMapScreen.NodeSelected += OnMapNodeSelected;
        _actMapScreen.ViewDeckRequested += OpenDeckViewer;
        _actMapScreen.ToggleModeRequested += OnToggleRunMode;
        _actMapScreen.SaveAndReturnToTitleRequested += OnSaveAndReturnToTitle;

        _battleScreen = AddScreen(new BattleScreen(_art) { Name = "BattleScreen" });
        _battleScreen.ViewDeckRequested += OpenDeckViewer;
        _battleScreen.ReturnToMapRequested += SyncCurrentPhaseScreen;
        _battleScreen.RunEndedRequested += SyncCurrentPhaseScreen;
        _battleScreen.SaveAndMenuRequested += OnSaveAndReturnToTitle;
        _battleScreen.EquipCosmeticRequested += OnEquipCosmeticRequested;

        _forgeCampView = AddScreen(new ForgeCampView(_art) { Name = "ForgeCampView" });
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

        _voidMarketView = AddScreen(new VoidMarketView(_art) { Name = "VoidMarketView" });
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

        _anomalyShrineView = AddScreen(new AnomalyShrineView(_art) { Name = "AnomalyShrineView" });
        _anomalyShrineView.ChoiceSelected += choiceIdx =>
        {
            if (_runSession is null) return;
            if (_runSession.ResolveAnomalyChoice(choiceIdx).Succeeded)
            {
                _sfx.PlayAbilityCast();
                SyncCurrentPhaseScreen();
            }
        };

        _reliquaryVaultView = AddScreen(new ReliquaryVaultView(_art) { Name = "ReliquaryVaultView" });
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

        _armoryRelayView = AddScreen(new ArmoryRelayView(_art) { Name = "ArmoryRelayView" });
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

        _actTransitionScreen = AddScreen(new ActTransitionScreen(_art) { Name = "ActTransitionScreen" });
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

        _runEndScreen = AddScreen(new RunEndScreen(_art) { Name = "RunEndScreen" });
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

        _deckOverlay = AddScreen(new DeckViewerOverlay(_art) { Name = "DeckViewerOverlay", ZIndex = 200 });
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

    public void OpenGlossary(string keywordId) => _glossaryOverlay.Open(keywordId);

    private T AddScreen<T>(T screen) where T : Control
    {
        screen.SetAnchorsPreset(LayoutPreset.FullRect);
        screen.Visible = false;
        AddChild(screen);
        return screen;
    }

    private void HideAllPrimaryScreens()
    {
        _glossaryOverlay.CloseAll();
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
        SaveLoadResult<RunSession> resume = SavedRunResumer.Resume(_catalog, _battleFactory, _runRepository, _metaProgression);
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
        CosmeticRequest.Apply(_metaProgression, _catalog, commanderId, slot, cosmeticId);
        ShowMetaProgress();
        _sfx.PlayUiClick();
    }

    /// <summary>How the battle screen completes the run's ended battle: the player collects the cosmetic it dropped.</summary>
    private Func<RunOperationResult> BattleCompletion(RunSession run) => () =>
    {
        RunOperationResult completion = BattleCompleter.CompleteActiveBattle(run, _metaProgression);
        ShowMetaProgress();
        return completion;
    };

    /// <summary>Shows every screen the player's progress as it now stands.</summary>
    private void ShowMetaProgress()
    {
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
                _battleScreen.BindRunBattle(_runSession, _catalog, _sfx, HeroCosmetics, BattleCompletion(_runSession));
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

                _actTransitionScreen.Refresh(snap, _catalog, HeroCosmetics);
                _actTransitionScreen.Visible = true;
                break;

            case RunPhase.Victory:
            case RunPhase.Defeat:
                _metaProgression.RecordFinishedRun(_runSession, DateTimeOffset.UtcNow);
                ShowMetaProgress();
                _runEndScreen.ShowSummary(
                    snap, _catalog, HeroCosmetics, _battleScreen.LastKillingBlowSummary, _battleScreen.LastCommanderDamageEvents);
                _runEndScreen.Visible = true;
                break;
        }
    }
}
