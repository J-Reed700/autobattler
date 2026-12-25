using System.Collections.Immutable;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.Barks;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.UI;

/// <summary>
/// Non-blocking tactical combat bark overlay displaying short personality lines for the active
/// Player Commander (upper-left of battlefield) and Enemy Bosses (upper-right of battlefield).
/// </summary>
public sealed partial class CommanderBarkOverlay : Control
{
    /// <summary>The moments of a battle a commander barks at.</summary>
    public enum BarkTrigger
    {
        BattleStart,
        BossStart,
        UnitPromoted,
        BigHit,
        CommanderDamaged,
        Victory
    }

    private const float CommanderCooldownSeconds = 6.0f;

    private readonly BarkLineTurns _lineTurns = new();
    private readonly ArtLibrary _art;
    private readonly Random _rng;

    private BarkSlot _commanderSlot = null!;
    private BarkSlot _bossSlot = null!;
    private CommanderCosmeticLook _commanderCosmetics = CommanderCosmeticLook.Empty;
    private float _commanderCooldownRemaining;
    private bool _built;

    /// <summary>An overlay that starts each table at a line of its own choosing.</summary>
    public CommanderBarkOverlay(ArtLibrary art)
        : this(art, new Random())
    {
    }

    /// <summary>An overlay that starts each table at the line <paramref name="rng"/> picks, so a golden can seed it.</summary>
    internal CommanderBarkOverlay(ArtLibrary art, Random rng)
    {
        _art = art;
        _rng = rng;
    }

    /// <summary>Builds the overlay's two bark slots, unless a bark asked for before it joined the tree already has.</summary>
    public override void _Ready()
    {
        EnsureBuilt();
    }

    /// <summary>Sets the equipped cosmetics shown on the player Commander's bark portrait.</summary>
    public void SetCommanderCosmetics(CommanderCosmeticLook cosmetics)
    {
        ArgumentNullException.ThrowIfNull(cosmetics);
        _commanderCosmetics = cosmetics;
    }

    /// <summary>Hides both slots and lifts the commander's cooldown, for a new battle.</summary>
    public void ResetForBattle()
    {
        EnsureBuilt();
        _commanderCooldownRemaining = 0.0f;
        _commanderSlot.Hide();
        _bossSlot.Hide();
    }

    /// <summary>
    /// Has the commander <paramref name="commanderUnitDefId"/> bark its next line for <paramref name="trigger"/> in the
    /// accent of its faction <paramref name="factionTag"/>, unless it barked within its cooldown.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException">The faction tag is undefined.</exception>
    /// <exception cref="KeyNotFoundException">The commander has no voice, or no lines for the trigger.</exception>
    public void TryBark(UnitDefId commanderUnitDefId, FactionTag factionTag, BarkTrigger trigger)
    {
        if (!Enum.IsDefined(factionTag))
        {
            throw new ArgumentOutOfRangeException(nameof(factionTag), factionTag, "Undefined faction tag.");
        }
        EnsureBuilt();
        if (_commanderCooldownRemaining > 0.0f)
        {
            return;
        }

        Bark(commanderUnitDefId, factionTag, trigger);
    }

    /// <summary>
    /// Has the commander <paramref name="commanderUnitDefId"/> bark its next line for <paramref name="trigger"/> now,
    /// whatever its cooldown: the moments the player is waiting on, a battle's start and its victory.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException">The faction tag is undefined.</exception>
    /// <exception cref="KeyNotFoundException">The commander has no voice, or no lines for the trigger.</exception>
    public void BarkNow(UnitDefId commanderUnitDefId, FactionTag factionTag, BarkTrigger trigger)
    {
        if (!Enum.IsDefined(factionTag))
        {
            throw new ArgumentOutOfRangeException(nameof(factionTag), factionTag, "Undefined faction tag.");
        }
        EnsureBuilt();
        Bark(commanderUnitDefId, factionTag, trigger);
    }

    /// <summary>Has the boss <paramref name="bossUnitDefId"/> at <paramref name="portraitStage"/>, named <paramref name="bossDisplayName"/>, taunt its next line after <paramref name="delaySeconds"/>.</summary>
    /// <exception cref="ArgumentException">The boss's name is blank.</exception>
    public void ShowBossEntranceTaunt(UnitDefId bossUnitDefId, string bossDisplayName, float delaySeconds, PromotionStage portraitStage)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(bossDisplayName);
        EnsureBuilt();

        ImmutableArray<string> lines = BossTaunts.For(bossUnitDefId);
        string turns = BarkLineTurns.BossKey(bossUnitDefId);
        _lineTurns.Draw(turns, lines, _rng);
        _bossSlot.Show(BarkCues.ForBoss(bossUnitDefId, portraitStage, bossDisplayName, _lineTurns.Drawn(turns, lines)), delaySeconds);
    }

    /// <summary>Has the boss <paramref name="bossUnitDefId"/> at <paramref name="portraitStage"/> shout its phase-shift taunt as it enters <paramref name="phaseNumber"/>.</summary>
    /// <exception cref="ArgumentException">The boss's name is blank.</exception>
    public void ShowBossPhaseTaunt(UnitDefId bossUnitDefId, string bossDisplayName, int phaseNumber, PromotionStage portraitStage)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(bossDisplayName);
        EnsureBuilt();

        ImmutableArray<string> lines = BossPhaseTaunts.For(bossUnitDefId, phaseNumber);
        string turns = BarkLineTurns.BossPhaseKey(bossUnitDefId, phaseNumber);
        _lineTurns.Draw(turns, lines, _rng);
        _bossSlot.Show(BarkCues.ForBoss(bossUnitDefId, portraitStage, bossDisplayName, _lineTurns.Drawn(turns, lines)), delaySeconds: 0.0f);
    }

    /// <summary>Runs the commander's cooldown down and moves both slots' barks on.</summary>
    public override void _Process(double delta)
    {
        if (!IsVisibleInTree())
        {
            return;
        }

        float dt = (float)delta;
        if (_commanderCooldownRemaining > 0.0f)
        {
            _commanderCooldownRemaining = MathF.Max(0.0f, _commanderCooldownRemaining - dt);
        }

        _commanderSlot.Advance(dt);
        _bossSlot.Advance(dt);
    }

    private void Bark(UnitDefId commanderUnitDefId, FactionTag factionTag, BarkTrigger trigger)
    {
        CommanderVoice voice = CommanderVoices.Of(commanderUnitDefId);
        ImmutableArray<string> lines = voice.LinesFor(trigger);
        string turns = BarkLineTurns.CommanderKey(commanderUnitDefId, trigger);
        _lineTurns.Draw(turns, lines, _rng);
        _commanderSlot.Show(
            BarkCues.ForCommander(commanderUnitDefId, voice.Speaker, factionTag, _lineTurns.Drawn(turns, lines), _commanderCosmetics),
            delaySeconds: 0.0f);
        _commanderCooldownRemaining = CommanderCooldownSeconds;
    }

    private void EnsureBuilt()
    {
        if (_built)
        {
            return;
        }

        _built = true;
        MouseFilter = MouseFilterEnum.Ignore;
        SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        ZIndex = 40;

        _commanderSlot = new BarkSlot(_art, this, isRightAligned: false);
        _bossSlot = new BarkSlot(_art, this, isRightAligned: true);
    }
}
