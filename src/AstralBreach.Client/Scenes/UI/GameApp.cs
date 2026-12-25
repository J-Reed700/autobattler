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
    private GameAppScreens _screens = null!;
    private readonly ArtLibrary _art = new();
    private RunSession? _runSession;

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

        _screens = new GameAppScreens(this, _art);
        GameAppWiring.WireAll(_screens, this);
        ShowTitleScreen();
        SmokeTestDriver.AttachIfRequested(this, () => _runSession);
    }

    public void OpenGlossary(string keywordId) => _screens.GlossaryOverlay.Open(keywordId);

    internal void ExecuteRunAction(Func<RunSession, RunOperationResult> operation, Action<SfxManager> playSfx)
    {
        if (_runSession is null)
        {
            throw new InvalidOperationException("Cannot execute a run action without an active run session.");
        }

        RunOperationResult result = operation(_runSession);
        if (!result.Succeeded)
        {
            GD.PushError($"Run operation refused ({result.Error}).");
            SyncCurrentPhaseScreen();
            return;
        }

        playSfx(_sfx);
        SyncCurrentPhaseScreen();
    }

    internal void OnStartNewRun(CommanderDefId commanderId, BattleModeKind mode, ulong seed, int breachDepth)
    {
        _sfx.PlayDeploy();
        _runSession = RunSession.StartNewRun(new NewRunRequest(commanderId, mode, seed, breachDepth), _catalog, _battleFactory, _runRepository);
        SyncCurrentPhaseScreen();
    }

    internal void OnContinueRun()
    {
        _sfx.PlayUiClick();
        SaveLoadResult<RunSession> resume = SavedRunResumer.Resume(_catalog, _battleFactory, _runRepository, _metaProgression);
        if (!resume.IsLoaded)
        {
            // Only reachable if the file changed since the title screen inspected it; stay there with Continue disabled.
            GD.PushWarning($"Saved run could not be continued ({resume.Status}): {resume.Diagnostic}");
            _screens.Title.Configure(_catalog, hasSavedRun: false, _metaProgression.GetSnapshot());
            return;
        }

        _runSession = resume.Value;
        SyncCurrentPhaseScreen();
    }

    internal void OnMapNodeSelected(MapNodeId nodeId) =>
        ExecuteRunAction(s => s.SelectMapNode(nodeId), sfx => sfx.PlayDeploy());

    internal void OnToggleRunMode()
    {
        if (_runSession is null)
        {
            throw new InvalidOperationException("Cannot toggle run mode without an active run session.");
        }

        BattleModeKind next = BattleModeToggle.Next(_runSession.GetSnapshot().Settings.Mode);
        ExecuteRunAction(s => s.SetMode(next), sfx => sfx.PlayUiClick());
    }

    internal void OnSaveAndReturnToTitle()
    {
        _sfx.PlayUiClick();
        _runSession?.Save();
        ShowTitleScreen();
    }

    /// <summary>Shows the deck drawer drawn from the run as it now stands; a drawer that is open already is redrawn.</summary>
    internal void OpenDeckViewer()
    {
        if (_runSession is not null)
        {
            _screens.DeckOverlay.ShowDeck(_runSession.GetSnapshot(), _catalog, HeroCosmetics);
        }
    }

    /// <summary>Opens the Breach Leaderboard overlay, optionally highlighting <paramref name="highlightRunId"/>.</summary>
    internal void OpenLeaderboard(RunId? highlightRunId)
    {
        _sfx.PlayUiClick();
        _screens.Leaderboard.ShowLeaderboard(_metaProgression.GetSnapshot(), _catalog, highlightRunId);
    }

    internal void OnCloseLeaderboardRequested()
    {
        _sfx.PlayUiClick();
        _screens.Leaderboard.Visible = false;
    }

    internal void OnReplaySeedRequested(CommanderDefId commanderId, BattleModeKind mode, ulong seed, int breachDepth)
    {
        _sfx.PlayUiClick();
        ShowTitleScreen();
        _screens.Title.ApplyRunSetup(commanderId, mode, seed, breachDepth);
    }

    internal void OnCloseDeckRequested()
    {
        _sfx.PlayUiClick();
        _screens.DeckOverlay.Visible = false;
    }

    internal void OnPlayAgainRequested()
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
    }

    internal void OnReturnToTitleRequested()
    {
        _sfx.PlayUiClick();
        ShowTitleScreen();
    }

    internal void OnEquipCosmeticRequested(CommanderDefId commanderId, CosmeticSlot slot, CosmeticDefId? cosmeticId)
    {
        CosmeticRequest.Apply(_metaProgression, _catalog, commanderId, slot, cosmeticId);
        ShowMetaProgress();
        _sfx.PlayUiClick();
    }

    internal void HandleArmoryMutation(Func<RunSession, RunOperationResult> operation, Action<SfxManager> playSfx)
    {
        if (_runSession is null)
        {
            throw new InvalidOperationException("Cannot execute an armory mutation without an active run session.");
        }

        RunOperationResult result = operation(_runSession);
        if (!result.Succeeded)
        {
            GD.PushError($"Armory mutation refused ({result.Error}).");
            RefreshArmoryViews(_runSession.GetSnapshot());
            return;
        }

        playSfx(_sfx);
        RefreshArmoryViews(_runSession.GetSnapshot());
    }

    private void RefreshArmoryViews(RunSnapshot snap)
    {
        _screens.DeckOverlay.ShowDeck(snap, _catalog, HeroCosmetics);
        if (_screens.ActMap.Visible)
        {
            _screens.ActMap.Refresh(snap, _catalog, HeroCosmetics);
        }
    }

    internal void SyncCurrentPhaseScreen()
    {
        if (_runSession is null)
        {
            ShowTitleScreen();
            return;
        }

        bool wasAlreadyActTransition = _screens.ActTransition.Visible;
        _screens.HideAll();
        ShowPhase(_runSession.GetSnapshot(), wasAlreadyActTransition);
    }

    private void ShowPhase(RunSnapshot snap, bool wasAlreadyActTransition)
    {
        switch (snap.Phase)
        {
            case RunPhase.MapNavigation: ShowScreen(_screens.ActMap, () => _screens.ActMap.Refresh(snap, _catalog, HeroCosmetics)); break;
            case RunPhase.InBattle:
            case RunPhase.BattleReward: ShowScreen(_screens.Battle, () => _screens.Battle.BindRunBattle(_runSession!, _catalog, _sfx, HeroCosmetics, BattleCompletion(_runSession!))); break;
            case RunPhase.ForgeCamp: ShowScreen(_screens.ForgeCamp, () => _screens.ForgeCamp.Refresh(snap, _catalog)); break;
            case RunPhase.VoidMarket: ShowScreen(_screens.VoidMarket, () => _screens.VoidMarket.Refresh(snap, _catalog)); break;
            case RunPhase.AnomalyShrine: ShowScreen(_screens.AnomalyShrine, () => _screens.AnomalyShrine.Refresh(snap, _catalog)); break;
            case RunPhase.TreasureVault: ShowScreen(_screens.ReliquaryVault, () => _screens.ReliquaryVault.Refresh(snap, _catalog)); break;
            case RunPhase.ArmoryRelay: ShowScreen(_screens.ArmoryRelay, () => _screens.ArmoryRelay.Refresh(snap, _catalog)); break;
            case RunPhase.ActTransition: ShowActTransition(snap, wasAlreadyActTransition); break;
            case RunPhase.Victory:
            case RunPhase.Defeat: ShowRunEnd(snap, _runSession!); break;
            default: throw new ArgumentOutOfRangeException(nameof(snap), snap.Phase, "Unsupported run phase.");
        }
    }

    private static void ShowScreen(Control screen, Action refresh)
    {
        refresh();
        screen.Visible = true;
    }

    private void ShowActTransition(RunSnapshot snap, bool wasAlreadyActTransition)
    {
        if (!wasAlreadyActTransition)
        {
            _sfx.PlayActClear();
        }

        ShowScreen(_screens.ActTransition, () => _screens.ActTransition.Refresh(snap, _catalog, HeroCosmetics));
    }

    private void ShowRunEnd(RunSnapshot snap, RunSession session)
    {
        _metaProgression.RecordFinishedRun(session, DateTimeOffset.UtcNow);
        IReadOnlyList<CosmeticDefId> masteryUnlocks = _metaProgression.MasteryUnlocksOf(snap.Settings.RunId);
        ShowMetaProgress();
        RunStandingSnapshot standing = _metaProgression.StandingOf(snap.Settings.RunId);
        ShowScreen(_screens.RunEnd, () => _screens.RunEnd.ShowSummary(
            snap, _catalog, HeroCosmetics, _screens.Battle.LastKillingBlowSummary, _screens.Battle.LastCommanderDamageEvents, standing, masteryUnlocks));
    }

    private void ShowTitleScreen()
    {
        _screens.HideAll();
        _screens.Title.Configure(_catalog, HasLoadableSavedRun(), _metaProgression.GetSnapshot());
        _screens.Title.Visible = true;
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

    /// <summary>How the battle screen completes the run's ended battle: the player collects the cosmetic it dropped.</summary>
    private Func<RunOperationResult> BattleCompletion(RunSession run) => () =>
    {
        RunOperationResult completion = BattleCompleter.CompleteActiveBattle(run, _metaProgression);
        ShowMetaProgress();
        return completion;
    };

    /// <summary>Shows every screen the player's progress as it now stands.</summary>
    private void ShowMetaProgress() => _screens.RefreshMeta(_metaProgression.GetSnapshot(), _catalog, OpenDeckViewer);
}
