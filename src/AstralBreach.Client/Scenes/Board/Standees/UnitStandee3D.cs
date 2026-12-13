using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.Board.Standees.Body;
using AstralBreach.Client.Scenes.Board.Standees.Cosmetics;
using AstralBreach.Client.Scenes.Board.Standees.Look;
using AstralBreach.Client.Scenes.Board.Standees.Motion;
using AstralBreach.Domain.Content;
using Godot;

namespace AstralBreach.Client.Scenes.Board.Standees;

/// <summary>
/// A unit's standee on the 3D board: a card on a hex pedestal, kept in step with its unit's latest snapshot. Its
/// <see cref="StandeeMotion"/> moves it, its <see cref="StandeeBody"/> shows the unit's <see cref="StandeeLook"/>,
/// and its <see cref="StandeeCosmetics"/> dress a commander.
/// </summary>
public sealed partial class UnitStandee3D : Node3D
{
    private readonly ArtLibrary _art;
    private readonly StandeeMotion _motion = new();
    private readonly StandeeCosmetics _cosmetics;
    private StandeeBody? _body;
    private CommanderFrameEcho? _frameEcho;

    // Whether the standee has stood on its unit's hex yet; until it has, a sync puts it there at once.
    private bool _placed;

    public UnitStandee3D(ArtLibrary art)
    {
        _art = art;
        _cosmetics = new StandeeCosmetics(this);
    }

    /// <summary>The snapshot of the standee's unit last synced, or null before the first sync.</summary>
    public UnitSnapshot? Snapshot { get; private set; }

    /// <summary>True for Commanders and Bosses, which render at larger hero scale with aura light.</summary>
    public bool IsLarge => Rank?.Large == true;

    /// <summary>True for Legendary Champion heroes with golden heroic treatment.</summary>
    public bool IsHero => Rank?.Hero == true;

    /// <summary>World-space anchor above the standee's head for projected 2D telemetry.</summary>
    public Vector3 HeadWorldPosition => GlobalPosition + new Vector3(0.0f, Size.HeadHeight, 0.0f);

    /// <summary>True when a crown cosmetic is worn so overhead HUD telemetry clears it.</summary>
    public bool HasCrown => _cosmetics.HasCrown;

    internal CommanderFrameEcho? EquippedFrameEcho =>
        _cosmetics.Frame is { } frame ? new CommanderFrameEcho(frame.Primary, frame.Secondary) : null;

    internal Color? ConsecrationColor => _cosmetics.ConsecrationColor;

    // The rank of the standee's unit, or null before the first sync.
    private StandeeRank? Rank => Snapshot is { } unit ? StandeeRank.Of(unit) : null;

    // The size of the standee's unit, or the plain size before the first sync.
    private StandeeSize Size => Rank is { } rank ? StandeeSize.Of(rank) : StandeeSize.Plain;

    public override void _Ready() => Build();

    public override void _Process(double delta)
    {
        if (!IsVisibleInTree())
        {
            return;
        }

        float dt = (float)delta;
        StandeeSize size = Size;
        StandeePose pose = _motion.Advance(dt, size.CardRestHeight);
        Position = pose.Position;
        Scale = pose.Scale;
        StandeeBody body = Build();
        body.Pose(pose, _motion.Beat, size.HaloScale);
        body.FadeHitFlash(dt);
        _cosmetics.Animate(pose, _motion.Beat);
    }

    /// <summary>Synchronizes visual state and target world position from a domain snapshot.</summary>
    public void SyncState(UnitSnapshot snapshot, Vector3 targetWorldPos, bool instant)
    {
        Build();
        Snapshot = snapshot;
        _cosmetics.RestAt(Size.CardRestHeight);
        _motion.Track(snapshot.Id, targetWorldPos);
        if (!_placed || instant)
        {
            _motion.Settle();
            if (!_motion.IsDropping)
            {
                Position = targetWorldPos;
            }

            _motion.Face(StandeeFacing.Of(snapshot.Faction));
            ShowFacing();
            _placed = true;
        }

        Show(snapshot);
    }

    /// <summary>Equips strictly cosmetic 3D attachments (Crown, Aura, Frame, Mantle) on this Commander standee.</summary>
    public void ApplyHeroCosmetics(IReadOnlyList<HeroCosmeticDefinition> cosmetics)
    {
        ArgumentNullException.ThrowIfNull(cosmetics);
        Build();
        if (_cosmetics.Wear(cosmetics, Size.CardRestHeight) && Snapshot is { } unit)
        {
            Show(unit);
        }
    }

    /// <summary>Applies active set-resonance visuals (outer harmonic sigil ring and heightened frame/crown pulse).</summary>
    public void ApplySetResonance(ActiveCosmeticSetSnapshot? activeSet)
    {
        Build();
        if (_cosmetics.ApplySetResonance(activeSet) && Snapshot is { } unit)
        {
            Show(unit);
        }
    }

    /// <summary>Applies or clears the player commander's frame echo on allied standees and banners.</summary>
    internal void ApplyCommanderFrameEcho(CommanderFrameEcho? echo)
    {
        if (Equals(_frameEcho, echo))
        {
            return;
        }

        _frameEcho = echo;
        if (Snapshot is { } unit)
        {
            Show(unit);
        }
    }

    /// <summary>Lifts or drops the standee visually when the player picks it up to reposition before a clash.</summary>
    public void SetPickedUp(bool pickedUp, Vector3? dragPreviewWorldPos) => _motion.Hold(pickedUp, dragPreviewWorldPos);

    /// <summary>
    /// Turns to face the target, then plays a directional 3-phase Anticipation -> Snap-Strike -> Follow-Through melee
    /// choreography.
    /// </summary>
    public void TriggerMeleeAttack(Vector3 targetWorldPos, bool isCritical)
    {
        TurnToward(targetWorldPos);
        _motion.Strike(targetWorldPos, isCritical);
    }

    /// <summary>
    /// Turns to face the target, then plays a crisp kickback, backward tilt, and horizontal squash-pop as it fires a
    /// ranged attack.
    /// </summary>
    public void TriggerRangedRecoil(Vector3 targetWorldPos)
    {
        TurnToward(targetWorldPos);
        _motion.Kick(targetWorldPos);
    }

    /// <summary>
    /// Turns to face the cast's target, when it has one at <paramref name="targetWorldPos"/>, then plays an energetic
    /// levitation hop and radiant scale swell.
    /// </summary>
    public void TriggerAbilityCast(Vector3? targetWorldPos)
    {
        if (targetWorldPos is { } target)
        {
            TurnToward(target);
        }

        _motion.Cast();
    }

    /// <summary>Triggers a crisp directional knockback recoil, impact tilt, and squash-pop away from the damage source.</summary>
    public void TriggerHitRecoil(Vector3 sourceWorldPos, float strength, bool isCritical) =>
        _motion.TakeHit(sourceWorldPos, strength, isCritical);

    /// <summary>Triggers an animated spawn drop-in from above with a subtle scale pop.</summary>
    public void TriggerSpawnDrop()
    {
        _motion.Drop();
        Position = _motion.DropStart;
        Scale = Vector3.One * SpawnDrop.StartScale;
    }

    /// <summary>Triggers a brief white or critical gold-white emissive hit flash on the standee card.</summary>
    public void TriggerHitFlash(bool isCritical) => Build().FlashHit(isCritical);

    /// <summary>Immediately teleports the standee to a new hex position with a scale burst.</summary>
    public void TriggerBlinkTo(Vector3 newWorldPos)
    {
        _motion.BlinkTo(newWorldPos);
        Position = newWorldPos;
    }

    /// <summary>Triggers a golden scale burst upon unit promotion.</summary>
    public void TriggerPromoteBurst() => _motion.Promote();

    // The standee's body, built the first time anything needs it: as the standee enters the tree, or when it is first
    // synced or dressed or flashed before that.
    private StandeeBody Build() => _body ??= new StandeeBody(_art, this);

    // Turns the standee, and the portrait on its card, to face point.
    private void TurnToward(Vector3 point)
    {
        _motion.TurnToward(point);
        ShowFacing();
    }

    // Shows the way the standee's motion faces it on its card.
    private void ShowFacing() => Build().Face(_motion.Facing);

    private void Show(UnitSnapshot unit) =>
        Build().Show(StandeeLook.Of(unit, _cosmetics.Frame, _cosmetics.SetResonance, _frameEcho), unit.Profile.DefId);
}
