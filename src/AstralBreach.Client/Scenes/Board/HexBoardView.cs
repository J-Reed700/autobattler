using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Spatial;
using Godot;

namespace AstralBreach.Client.Scenes.Board;

/// <summary>
/// Interactive 7x6 landscape hex battlefield renderer.
/// Strictly presentation + pointer input -> emits high-level hex clicks/hovers to BattleScreen.
/// </summary>
public sealed partial class HexBoardView : Control
{
    private readonly HexLayout _layout = new(46.0f, Vector2.Zero);
    private readonly Dictionary<UnitId, UnitActor> _actors = [];
    private readonly Node2D _actorLayer = new();
    private readonly VfxManager _vfx = new();

    private BattleSession? _session;
    private BattleSnapshot? _snapshot;
    private CardSnapshot? _selectedCard;
    private bool _commanderStepMode;
    private HexCoord? _hoveredHex;
    private Vector2 _mousePos;
    private Vector2? _cardOriginGlobal;
    private float _animTime;

    public event Action<HexCoord>? HexClicked;
    public event Action<HexCoord?>? HexHovered;

    public override void _Ready()
    {
        MouseFilter = MouseFilterEnum.Stop;
        AddChild(_actorLayer);
        AddChild(_vfx);
        Resized += OnResized;
        RecalculateLayout();
    }

    public void BindSession(BattleSession session, BattleSnapshot snapshot, bool resetActors = false)
    {
        _session = session;
        _snapshot = snapshot;
        RecalculateLayout();
        SyncActors(snapshot, instant: resetActors);
        QueueRedraw();
    }

    public void SetInteractionState(CardSnapshot? selectedCard, bool commanderStepMode, Vector2? cardOriginGlobal)
    {
        _selectedCard = selectedCard;
        _commanderStepMode = commanderStepMode;
        _cardOriginGlobal = cardOriginGlobal;
        QueueRedraw();
    }

    public void ProcessVisualEvents(IReadOnlyList<IDomainEvent> events)
    {
        foreach (IDomainEvent ev in events)
        {
            switch (ev)
            {
                case AttackExecutedEvent atk:
                    if (_actors.TryGetValue(atk.AttackerId, out UnitActor? attacker) &&
                        _actors.TryGetValue(atk.TargetId, out UnitActor? target))
                    {
                        attacker.TriggerAttackLunge(target.Position);
                        _vfx.SpawnBeam(attacker.Position, target.Position, AstralPalette.TextPrimary, 2.2f, 0.16f);
                    }
                    break;

                case DamageDealtEvent dmg:
                    Vector2 hitPos = _layout.HexToPixel(dmg.TargetPosition);
                    if (_actors.TryGetValue(dmg.TargetId, out UnitActor? victim))
                    {
                        victim.TriggerHitFlash();
                        hitPos = victim.Position;
                    }

                    Color dmgCol = dmg.DamageType switch
                    {
                        DamageType.Flux => AstralPalette.FluxViolet,
                        DamageType.True => AstralPalette.Gold,
                        _ => AstralPalette.HpRed
                    };
                    string label = dmg.ShieldAbsorbed > 0 && dmg.HpDamage == 0
                        ? $"(-{dmg.ShieldAbsorbed} SHD)"
                        : $"-{dmg.FinalAmount}";
                    _vfx.SpawnFloatingText(hitPos, label, dmgCol, dmg.IsAbilityDamage ? 17 : 14);
                    break;

                case ShieldGainedEvent shd:
                    if (_actors.TryGetValue(shd.TargetId, out UnitActor? shdActor))
                    {
                        _vfx.SpawnRing(shdActor.Position, AstralPalette.ShieldCyan, 16, 40, 0.30f);
                        _vfx.SpawnFloatingText(shdActor.Position, $"+{shd.Amount} SHD", AstralPalette.ShieldCyan, 13);
                    }
                    break;

                case HealAppliedEvent heal:
                    if (_actors.TryGetValue(heal.TargetId, out UnitActor? healActor))
                    {
                        _vfx.SpawnFloatingText(healActor.Position, $"+{heal.Amount} HP", AstralPalette.HpGreen, 13);
                    }
                    break;

                case AbilityCastEvent cast:
                    if (_actors.TryGetValue(cast.CasterId, out UnitActor? casterActor))
                    {
                        _vfx.SpawnRing(casterActor.Position, AstralPalette.ManaBlue, 14, 62, 0.40f);
                        if (cast.PrimaryTargetId.HasValue && _actors.TryGetValue(cast.PrimaryTargetId.Value, out UnitActor? castTarget))
                        {
                            _vfx.SpawnBeam(casterActor.Position, castTarget.Position, AstralPalette.FluxViolet, 5.0f, 0.32f);
                        }
                    }
                    break;

                case StatusAppliedEvent st when st.TriggeredFreeze:
                    if (_actors.TryGetValue(st.TargetId, out UnitActor? frozenActor))
                    {
                        _vfx.SpawnRing(frozenActor.Position, AstralPalette.ShieldCyan, 10, 48, 0.45f);
                        _vfx.SpawnFloatingText(frozenActor.Position, "FROZEN!", AstralPalette.ShieldCyan, 16);
                    }
                    break;

                case UnitBlinkedEvent blink:
                    Vector2 fromPx = _layout.HexToPixel(blink.From);
                    Vector2 toPx = _layout.HexToPixel(blink.To);
                    _vfx.SpawnBeam(fromPx, toPx, AstralPalette.PlayerAccent, 3.5f, 0.35f);
                    _vfx.SpawnRing(toPx, AstralPalette.PlayerAccent, 12, 46, 0.35f);
                    if (_actors.TryGetValue(blink.UnitId, out UnitActor? blinkActor))
                    {
                        blinkActor.TriggerBlinkTo(toPx);
                    }
                    break;

                case UnitPromotedEvent promo:
                    Vector2 promoPos = _layout.HexToPixel(promo.Position);
                    _vfx.SpawnRing(promoPos, AstralPalette.Gold, 16, 68, 0.55f);
                    _vfx.SpawnFloatingText(promoPos, $"PROMOTED ★{promo.NewTier}!", AstralPalette.Gold, 18, 1.1f);
                    if (_actors.TryGetValue(promo.UnitId, out UnitActor? promoActor))
                    {
                        promoActor.TriggerPromoteBurst();
                    }
                    break;

                case UnitDiedEvent died:
                    Vector2 deathPos = _layout.HexToPixel(died.LastPosition);
                    _vfx.SpawnRing(deathPos, died.Faction == Faction.Player ? AstralPalette.HpRed : AstralPalette.FluxViolet, 8, 52, 0.42f);
                    break;
            }
        }
    }

    public override void _Process(double delta)
    {
        _animTime += (float)delta;
        if (_snapshot is not null && (_selectedCard is not null || _commanderStepMode || _snapshot.UpcomingBreaches.Count > 0))
        {
            QueueRedraw();
        }
    }

    public override void _GuiInput(InputEvent @event)
    {
        if (@event is InputEventMouseMotion motion)
        {
            _mousePos = motion.Position;
            UpdateHover(motion.Position);
        }
        else if (@event is InputEventMouseButton btn && btn.Pressed && btn.ButtonIndex == MouseButton.Left)
        {
            _mousePos = btn.Position;
            UpdateHover(btn.Position);
            if (_hoveredHex.HasValue)
            {
                HexClicked?.Invoke(_hoveredHex.Value);
                AcceptEvent();
            }
        }
    }

    public override void _Draw()
    {
        // Deep astral backdrop & subtle geometric grid lines
        DrawRect(new Rect2(Vector2.Zero, Size), AstralPalette.VoidBg);
        DrawLine(new Vector2(Size.X * 0.5f, 12), new Vector2(Size.X * 0.5f, Size.Y - 12), new Color(0.32f, 0.26f, 0.50f, 0.22f), 2.0f);

        if (_session is null || _snapshot is null)
        {
            return;
        }

        UnitSnapshot? commander = _snapshot.Units.FirstOrDefault(u => u.UnitClass == UnitClass.Commander && u.Faction == Faction.Player);
        float pulse = 0.65f + (0.35f * Mathf.Sin(_animTime * 4.5f));

        foreach (HexCoord hex in _session.Battle.Grid.AllHexes)
        {
            Vector2 center = _layout.HexToPixel(hex);
            Vector2[] poly = _layout.GetHexPolygon(center, 0.94f);

            (Color fill, Color stroke) = GetZoneColors(hex);
            DrawColoredPolygon(poly, fill);

            // Overlay interactive targeting highlights
            HexHighlightKind highlight = ClassifyHighlight(hex, commander);
            if (highlight != HexHighlightKind.None)
            {
                Color hlColor = highlight switch
                {
                    HexHighlightKind.Promote => new Color(AstralPalette.PromoteGlow.R, AstralPalette.PromoteGlow.G, AstralPalette.PromoteGlow.B, 0.35f + (0.20f * pulse)),
                    HexHighlightKind.CommanderStep => new Color(AstralPalette.CommanderStepGlow.R, AstralPalette.CommanderStepGlow.G, AstralPalette.CommanderStepGlow.B, 0.30f + (0.18f * pulse)),
                    _ => new Color(AstralPalette.ValidTargetGlow.R, AstralPalette.ValidTargetGlow.G, AstralPalette.ValidTargetGlow.B, 0.26f + (0.16f * pulse))
                };
                DrawColoredPolygon(poly, hlColor);
                stroke = highlight switch
                {
                    HexHighlightKind.Promote => AstralPalette.Gold,
                    HexHighlightKind.CommanderStep => AstralPalette.HpGreen,
                    _ => AstralPalette.PlayerAccent
                };
            }

            // Upcoming Enemy Breach telegraph ring
            if (_snapshot.UpcomingBreaches.Any(b => b.Position == hex))
            {
                DrawArc(center, _layout.HexRadius * 0.55f, 0, Mathf.Tau, 24, new Color(AstralPalette.BreachWarning.R, AstralPalette.BreachWarning.G, AstralPalette.BreachWarning.B, 0.55f + (0.35f * pulse)), 2.5f, true);
                DrawString(ThemeDB.FallbackFont, center + new Vector2(-22, 4), "BREACH", HorizontalAlignment.Center, 44, 10, AstralPalette.BreachWarning);
            }

            bool isHovered = _hoveredHex.HasValue && _hoveredHex.Value == hex;
            DrawPolyline([.. poly, poly[0]], isHovered ? AstralPalette.HoverOutline : stroke, isHovered ? 3.2f : 1.6f, true);

            // Action cue label on hovered valid hex
            if (isHovered && highlight != HexHighlightKind.None)
            {
                string cue = highlight switch
                {
                    HexHighlightKind.Promote => "PROMOTE ★",
                    HexHighlightKind.CommanderStep => "STEP HERE",
                    _ => _selectedCard?.CardType switch
                    {
                        CardType.Unit => "DEPLOY",
                        CardType.Banner => "ANCHOR",
                        CardType.Augment => "AUGMENT",
                        _ => "CAST"
                    }
                };
                Color cueCol = highlight == HexHighlightKind.Promote ? AstralPalette.Gold : AstralPalette.TextPrimary;
                DrawString(ThemeDB.FallbackFont, center + new Vector2(-36, -_layout.HexRadius * 0.58f), cue, HorizontalAlignment.Center, 72, 11, cueCol);
            }
        }

        // Targeting arc from selected card to cursor
        if (_selectedCard is not null && _cardOriginGlobal.HasValue)
        {
            Vector2 localOrigin = _cardOriginGlobal.Value - GlobalPosition;
            Vector2 mid = ((localOrigin + _mousePos) * 0.5f) + new Vector2(0, -55.0f);
            Color arcColor = AstralPalette.ForCardType(_selectedCard.CardType);
            DrawQuadraticBezier(localOrigin, mid, _mousePos, arcColor, 3.0f);
            DrawCircle(_mousePos, 6.0f, arcColor);
        }
    }

    private void OnResized()
    {
        RecalculateLayout();
        if (_snapshot is not null)
        {
            SyncActors(_snapshot, instant: true);
        }
        QueueRedraw();
    }

    private void RecalculateLayout()
    {
        if (Size.X <= 10 || Size.Y <= 10)
        {
            return;
        }

        float maxRadiusW = (Size.X - 60.0f) / (Mathf.Sqrt(3.0f) * (BattlefieldGrid.DefaultColumns + 0.8f));
        float maxRadiusH = (Size.Y - 40.0f) / (1.5f * (BattlefieldGrid.DefaultRows - 1) + 2.4f);
        _layout.HexRadius = Mathf.Clamp(Mathf.Min(maxRadiusW, maxRadiusH), 26.0f, 54.0f);
        _layout.Origin = _layout.ComputeCenteredOrigin(new Rect2(Vector2.Zero, Size));
    }

    private void SyncActors(BattleSnapshot snapshot, bool instant)
    {
        var aliveIds = new HashSet<UnitId>();
        foreach (UnitSnapshot unit in snapshot.Units)
        {
            aliveIds.Add(unit.Id);
            if (!_actors.TryGetValue(unit.Id, out UnitActor? actor))
            {
                actor = new UnitActor();
                _actorLayer.AddChild(actor);
                _actors[unit.Id] = actor;
            }

            actor.SyncState(unit, _layout.HexToPixel(unit.Position), instant);
        }

        var deadIds = _actors.Keys.Where(id => !aliveIds.Contains(id)).ToList();
        foreach (UnitId deadId in deadIds)
        {
            _actors[deadId].QueueFree();
            _actors.Remove(deadId);
        }
    }

    private void UpdateHover(Vector2 localPos)
    {
        if (_session is null)
        {
            return;
        }

        HexCoord candidate = _layout.PixelToHex(localPos);
        HexCoord? resolved = _session.Battle.Grid.IsInBounds(candidate) ? candidate : null;
        if (resolved != _hoveredHex)
        {
            _hoveredHex = resolved;
            HexHovered?.Invoke(_hoveredHex);
            QueueRedraw();
        }
    }

    private (Color Fill, Color Stroke) GetZoneColors(HexCoord hex)
    {
        if (_session is null)
        {
            return (AstralPalette.NeutralZoneFill, AstralPalette.NeutralZoneStroke);
        }

        if (_session.Battle.Grid.IsInStartingZone(Faction.Player, hex))
        {
            return (AstralPalette.PlayerZoneFill, AstralPalette.PlayerZoneStroke);
        }

        if (_session.Battle.Grid.IsInStartingZone(Faction.Enemy, hex))
        {
            return (AstralPalette.EnemyZoneFill, AstralPalette.EnemyZoneStroke);
        }

        return (AstralPalette.NeutralZoneFill, AstralPalette.NeutralZoneStroke);
    }

    private enum HexHighlightKind
    {
        None,
        ValidTarget,
        Promote,
        CommanderStep
    }

    private HexHighlightKind ClassifyHighlight(HexCoord hex, UnitSnapshot? commander)
    {
        if (_session is null || _snapshot is null)
        {
            return HexHighlightKind.None;
        }

        if (_commanderStepMode && commander is not null && _snapshot.CommanderStepAvailable)
        {
            return commander.Position.DistanceTo(hex) == 1 && !_session.Battle.Grid.IsOccupied(hex)
                ? HexHighlightKind.CommanderStep
                : HexHighlightKind.None;
        }

        if (_selectedCard is null)
        {
            return HexHighlightKind.None;
        }

        UnitSnapshot? occ = _snapshot.Units.FirstOrDefault(u => u.Position == hex);
        return _selectedCard.TargetRule switch
        {
            CardTargetRule.DeployOrPromoteHex =>
                occ is not null && occ.Faction == Faction.Player && occ.DefId == _selectedCard.DeployUnitDefId
                    ? HexHighlightKind.Promote
                    : _session.Battle.IsValidPlayerDeployHex(hex)
                        ? HexHighlightKind.ValidTarget
                        : HexHighlightKind.None,

            CardTargetRule.EmptyDeployHex =>
                _session.Battle.IsValidPlayerDeployHex(hex) ? HexHighlightKind.ValidTarget : HexHighlightKind.None,

            CardTargetRule.AnyAlly =>
                occ is not null && occ.Faction == Faction.Player ? HexHighlightKind.ValidTarget : HexHighlightKind.None,

            CardTargetRule.AnyEnemy =>
                occ is not null && occ.Faction == Faction.Enemy ? HexHighlightKind.ValidTarget : HexHighlightKind.None,

            CardTargetRule.AnyUnit =>
                occ is not null ? HexHighlightKind.ValidTarget : HexHighlightKind.None,

            CardTargetRule.AnyHex => HexHighlightKind.ValidTarget,

            CardTargetRule.OpenHexForCommander =>
                occ is null ? HexHighlightKind.ValidTarget : HexHighlightKind.None,

            _ => HexHighlightKind.None
        };
    }

    private void DrawQuadraticBezier(Vector2 p0, Vector2 p1, Vector2 p2, Color color, float width)
    {
        const int segments = 20;
        var pts = new Vector2[segments + 1];
        for (int i = 0; i <= segments; i++)
        {
            float t = (float)i / segments;
            float u = 1.0f - t;
            pts[i] = (u * u * p0) + (2.0f * u * t * p1) + (t * t * p2);
        }

        DrawPolyline(pts, color, width, true);
    }
}
