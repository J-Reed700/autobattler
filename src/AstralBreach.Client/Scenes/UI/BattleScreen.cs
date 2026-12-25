using AstralBreach.Application.Ports;
using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.Board;
using AstralBreach.Client.Scenes.UI.Battle;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.UI;

/// <summary>
/// Master tactical battle screen mounting the 2.5D tilted 3D hex arena, fanned card hand,
/// matte obsidian telemetry bar, Trait Synergy drawer, Unit Inspector, Combat Log, and Breach Spoils modal.
/// </summary>
public sealed partial class BattleScreen : Control
{
    private readonly ArtLibrary _art;

    public BattleScreen(ArtLibrary art)
    {
        ArgumentNullException.ThrowIfNull(art);
        _art = art;
        NewBoard = () => new HexBoard3DView(art);
        NewBarks = () => new CommanderBarkOverlay(art);
    }

    private readonly CombatLogPanel _combatLogPanel = new()
    {
        SizeFlagsVertical = SizeFlags.ExpandFill,
        SizeFlagsStretchRatio = 1.0f
    };

    private LiveBattle? _live;

    public event Action? ViewDeckRequested;
    public event Action? ReturnToMapRequested;
    public event Action? RunEndedRequested;
    public event Action? SaveAndMenuRequested;
    public event Action<CommanderDefId, CosmeticSlot, CosmeticDefId?>? EquipCosmeticRequested;

    public string? LastKillingBlowSummary => _combatLogPanel.KillingBlowSummary;
    public IReadOnlyList<string> LastCommanderDamageEvents => _combatLogPanel.RecentCommanderEvents;

    /// <summary>Builds the board: the board of play, or the battle golden's, which records what its overlay draws.</summary>
    internal Func<HexBoard3DView> NewBoard { private get; init; }

    /// <summary>Builds the commander bark overlay: unseeded in play, or seeded in battle goldens.</summary>
    internal Func<CommanderBarkOverlay> NewBarks { private get; init; }

    private LiveBattle Live => _live ?? throw new InvalidOperationException("The battle screen has not been built yet.");

    public override void _Ready()
    {
        EnsureUiBuilt();
    }

    /// <summary>Shows the run's battle, or the reward it left; <paramref name="completeBattle"/> settles the battle once it ends.</summary>
    public void BindRunBattle(
        RunSession runSession,
        IContentCatalog catalog,
        SfxManager? sfx,
        HeroCosmeticsSnapshot cosmetics,
        Func<RunOperationResult> completeBattle)
    {
        var presenter = new BattleRunPresenter(runSession, completeBattle, GD.PushError);
        EnsureUiBuilt();
        Live.Bind(new BattleBinding(runSession, catalog, sfx, presenter), cosmetics);
    }

    public override void _Process(double delta)
    {
        if (IsVisibleInTree())
        {
            _live?.Advance(delta);
        }
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (IsVisibleInTree())
        {
            _live?.HandleInput(@event);
        }
    }

    public void RefreshHeroCosmetics(HeroCosmeticsSnapshot cosmetics) => _live?.RefreshHeroCosmetics(cosmetics);

    /// <summary>
    /// Displays a sleek non-blocking center-top dramatic banner with scale punch + fade (1.15s)
    /// for high-impact combat moments (Promotions, Polarity Shifts, Boss Contact, Kill Streaks).
    /// </summary>
    public void ShowMomentCallout(string headline, Color accent) => _live?.ShowMomentCallout(headline, accent);

    private void EnsureUiBuilt() => _live ??= new LiveBattle(
        _art,
        this,
        _combatLogPanel,
        NewBoard,
        NewBarks,
        new BattleSignals(
            ViewDeckRequested: () => ViewDeckRequested?.Invoke(),
            ReturnToMapRequested: () => ReturnToMapRequested?.Invoke(),
            RunEndedRequested: () => RunEndedRequested?.Invoke(),
            SaveAndMenuRequested: () => SaveAndMenuRequested?.Invoke(),
            EquipCosmeticRequested: (commander, slot, cosmetic) => EquipCosmeticRequested?.Invoke(commander, slot, cosmetic)));

    // Smoke-test seam (Diagnostics/SmokeTestDriver): each member does exactly what the matching control does.
    // Keep them working when this screen is refactored; tools/smoke.sh depends on them.

    /// <summary>True while the BREACH SPOILS reward modal is showing.</summary>
    internal bool SmokeRewardModalOpen => Live.IsRewardOpen;

    /// <summary>Clicks <paramref name="card"/> in the hand.</summary>
    internal void SmokeClickCard(CardSnapshot card) => Live.ClickCard(card);

    /// <summary>Whether <paramref name="card"/> is the hand card currently selected for targeting.</summary>
    internal bool SmokeIsCardSelected(CardSnapshot card) => Live.IsCardSelected(card);

    /// <summary>Clicks the board hex <paramref name="hex"/>.</summary>
    internal void SmokeClickHex(HexCoord hex) => Live.ClickHex(hex);

    /// <summary>Right-click / Esc: drops any card selection, commander step or picked-up unit.</summary>
    internal void SmokeCancelSelection() => Live.CancelSelection();

    /// <summary>Presses START CLASH.</summary>
    internal void SmokeStartClash() => Live.StartClash();

    /// <summary>
    /// Presses the reward modal's continue / skip button; throws when the modal is not showing, or when the run
    /// refused to finish the reward and the modal still shows.
    /// </summary>
    internal void SmokeFinishReward()
    {
        if (!Live.IsRewardOpen)
        {
            throw new InvalidOperationException("The reward modal is not showing.");
        }

        Live.FinishReward();
        if (Live.IsRewardOpen)
        {
            throw new InvalidOperationException("The run refused to finish the reward, so the reward modal still shows.");
        }
    }
}
