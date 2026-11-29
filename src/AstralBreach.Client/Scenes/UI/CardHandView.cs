using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.UI;

/// <summary>
/// Fanned bottom-center card hand arc that smoothly animates card positions,
/// rotation angles, elastic hover/selection scale pops, neighbor parting, and Z-ordering.
/// </summary>
public partial class CardHandView : Control
{
    private const float MaxSpread = 760.0f;
    private const float CardSlotSpacing = 128.0f;
    private const float MaxFanAngleDeg = 8.0f;
    private const float ArcDropPx = 28.0f;
    private const float BottomPadding = 14.0f;
    private const float HoverLiftPx = 26.0f;
    private const float SelectedLiftPx = 38.0f;
    private const float NeighborPartPx = 14.0f;
    private const float LayoutInterpSpeed = 14.0f;

    private const float RestScale = 1.00f;
    private const float HoverScale = 1.06f;
    private const float SelectedScale = 1.09f;
    private const float ScaleSpringStiffness = 260.0f;
    private const float ScaleSpringDamping = 18.5f;
    private const float HoverPopImpulse = 0.85f;
    private const float SelectPopImpulse = 1.25f;

    private sealed class CardMotionState
    {
        public Vector2 TargetPos;
        public float TargetRot;
        public float TargetScale = RestScale;
        public float CurrentScale = RestScale;
        public float ScaleVelocity;
        public bool WasHovered;
        public bool WasSelected;
    }

    private readonly List<CardWidget> _orderedWidgets = [];
    private readonly Dictionary<CardInstanceId, CardWidget> _widgetsById = [];
    private readonly Dictionary<CardInstanceId, CardMotionState> _motionStates = [];

    private CardInstanceId? _selectedCardId;
    private CardInstanceId? _hoveredCardId;

    public event Action<CardSnapshot>? CardClicked;
    public event Action<CardSnapshot?>? CardHovered;

    public override void _Ready()
    {
        MouseFilter = MouseFilterEnum.Ignore;
        ClipContents = false;
        Resized += RecalculateTargets;
        RecalculateTargets();
    }

    public void SetHand(
        IReadOnlyList<CardSnapshot> hand,
        double currentEnergy,
        CardInstanceId? selectedCardId,
        int currentStars = 0)
    {
        ArgumentNullException.ThrowIfNull(hand);

        _selectedCardId = selectedCardId;

        var incomingIds = new HashSet<CardInstanceId>();
        var nextOrdered = new List<CardWidget>(hand.Count);

        for (int i = 0; i < hand.Count; i++)
        {
            CardSnapshot card = hand[i];
            incomingIds.Add(card.InstanceId);

            bool hasEnergy = card.IsXCost
                ? (int)Math.Floor(currentEnergy + 1e-9) + card.UpgradeLevel > 0
                : currentEnergy + 1e-9 >= card.EffectiveCost;
            bool hasStars = currentStars >= card.StarCost;
            bool affordable = hasEnergy && hasStars;
            bool selected = _selectedCardId.HasValue && _selectedCardId.Value == card.InstanceId;

            if (!_widgetsById.TryGetValue(card.InstanceId, out CardWidget? widget))
            {
                widget = new CardWidget();
                widget.CardSelected += OnCardWidgetSelected;
                widget.CardHoverChanged += OnCardWidgetHoverChanged;
                AddChild(widget);

                // CardHandView owns position, rotation, and elastic scale spring directly for conflict-free motion.
                widget.SetProcess(false);
                widget.PivotOffset = new Vector2(CardWidget.CardWidth * 0.5f, CardWidget.CardHeight * 0.5f);

                // Spawn newly drawn cards slightly below the hand so they glide up and spring into the arc.
                float spawnX = Size.X > 0 ? (Size.X - CardWidget.CardWidth) * 0.5f : 0.0f;
                float spawnY = Size.Y > 0 ? Size.Y - CardWidget.CardHeight + 48.0f : 48.0f;
                widget.Position = new Vector2(spawnX, spawnY);
                widget.Scale = new Vector2(0.88f, 0.88f);

                _widgetsById[card.InstanceId] = widget;
                _motionStates[card.InstanceId] = new CardMotionState
                {
                    CurrentScale = 0.88f,
                    ScaleVelocity = 0.65f,
                    TargetScale = RestScale
                };
            }

            widget.SetCard(card, affordable, selected);
            nextOrdered.Add(widget);
        }

        // Remove cards no longer in hand.
        var removedIds = _widgetsById.Keys.Where(id => !incomingIds.Contains(id)).ToList();
        foreach (CardInstanceId removedId in removedIds)
        {
            CardWidget stale = _widgetsById[removedId];
            stale.CardSelected -= OnCardWidgetSelected;
            stale.CardHoverChanged -= OnCardWidgetHoverChanged;
            _widgetsById.Remove(removedId);
            _motionStates.Remove(removedId);
            stale.QueueFree();

            if (_hoveredCardId.HasValue && _hoveredCardId.Value == removedId)
            {
                _hoveredCardId = null;
                CardHovered?.Invoke(null);
            }
        }

        _orderedWidgets.Clear();
        _orderedWidgets.AddRange(nextOrdered);

        RecalculateTargets();
    }

    /// <summary>
    /// Returns the global screen coordinate of the selected card's top-center edge
    /// for drawing a targeting arc on the hex board.
    /// </summary>
    public Vector2? GetSelectedCardScreenOrigin()
    {
        if (!_selectedCardId.HasValue || !_widgetsById.TryGetValue(_selectedCardId.Value, out CardWidget? widget))
        {
            return null;
        }

        Vector2 localTopCenter = new(CardWidget.CardWidth * 0.5f, 0.0f);
        return widget.IsInsideTree()
            ? widget.GetGlobalTransform() * localTopCenter
            : widget.GlobalPosition + localTopCenter;
    }

    public override void _Process(double delta)
    {
        if (_orderedWidgets.Count == 0)
        {
            return;
        }

        float dt = Mathf.Min((float)delta, 0.05f);
        float t = Mathf.Clamp(dt * LayoutInterpSpeed, 0.0f, 1.0f);

        for (int i = 0; i < _orderedWidgets.Count; i++)
        {
            CardWidget widget = _orderedWidgets[i];
            if (widget.Card is null || !_motionStates.TryGetValue(widget.Card.InstanceId, out CardMotionState? state))
            {
                continue;
            }

            widget.Position = widget.Position.DistanceSquaredTo(state.TargetPos) > 0.25f
                ? widget.Position.Lerp(state.TargetPos, t)
                : state.TargetPos;

            widget.Rotation = Mathf.Abs(widget.Rotation - state.TargetRot) > 0.001f
                ? Mathf.LerpAngle(widget.Rotation, state.TargetRot, t)
                : state.TargetRot;

            // Elastic spring scale pop (Wildfrost / Balatro tactile bounce)
            float displacement = state.TargetScale - state.CurrentScale;
            if (Mathf.Abs(displacement) > 0.0008f || Mathf.Abs(state.ScaleVelocity) > 0.005f)
            {
                float accel = (displacement * ScaleSpringStiffness) - (state.ScaleVelocity * ScaleSpringDamping);
                state.ScaleVelocity += accel * dt;
                state.CurrentScale = Mathf.Clamp(state.CurrentScale + (state.ScaleVelocity * dt), 0.78f, 1.22f);
                widget.Scale = new Vector2(state.CurrentScale, state.CurrentScale);
            }
            else if (!Mathf.IsEqualApprox(state.CurrentScale, state.TargetScale))
            {
                state.CurrentScale = state.TargetScale;
                state.ScaleVelocity = 0.0f;
                widget.Scale = new Vector2(state.CurrentScale, state.CurrentScale);
            }
        }
    }

    private void OnCardWidgetSelected(CardSnapshot card)
    {
        CardClicked?.Invoke(card);
    }

    private void OnCardWidgetHoverChanged(CardSnapshot card, bool isHovered)
    {
        if (isHovered)
        {
            _hoveredCardId = card.InstanceId;
            RecalculateTargets();
            CardHovered?.Invoke(card);
        }
        else if (_hoveredCardId.HasValue && _hoveredCardId.Value == card.InstanceId)
        {
            _hoveredCardId = null;
            RecalculateTargets();
            CardHovered?.Invoke(null);
        }
    }

    private void RecalculateTargets()
    {
        int count = _orderedWidgets.Count;
        if (count == 0)
        {
            return;
        }

        float availableWidth = Size.X > CardWidget.CardWidth + 40.0f
            ? Size.X - CardWidget.CardWidth - 40.0f
            : MaxSpread;
        float maxSpread = Mathf.Min(MaxSpread, availableWidth);
        float totalSpan = count <= 1 ? 0.0f : Mathf.Min(maxSpread, (count - 1) * CardSlotSpacing);

        float centerX = (Size.X > 0.0f ? Size.X * 0.5f : 640.0f) - (CardWidget.CardWidth * 0.5f);
        float baseY = Size.Y > 0.0f ? Size.Y - CardWidget.CardHeight - BottomPadding : 0.0f;

        float activeMaxAngleDeg = count <= 1
            ? 0.0f
            : Mathf.Min(MaxFanAngleDeg, (count - 1) * 2.0f);

        int focusIndex = -1;
        for (int i = 0; i < count; i++)
        {
            CardWidget w = _orderedWidgets[i];
            if (w.Card is null)
            {
                continue;
            }

            if (w.IsHovered || (_hoveredCardId.HasValue && _hoveredCardId.Value == w.Card.InstanceId))
            {
                focusIndex = i;
                break;
            }

            if (focusIndex < 0 && (w.IsSelected || (_selectedCardId.HasValue && _selectedCardId.Value == w.Card.InstanceId)))
            {
                focusIndex = i;
            }
        }

        for (int i = 0; i < count; i++)
        {
            CardWidget widget = _orderedWidgets[i];
            if (widget.Card is null)
            {
                continue;
            }

            float normalized = count <= 1 ? 0.0f : ((float)i / (count - 1)) * 2.0f - 1.0f;

            float x = centerX + (normalized * totalSpan * 0.5f);
            float y = baseY + (normalized * normalized * ArcDropPx);
            float rot = Mathf.DegToRad(normalized * activeMaxAngleDeg);
            int zIndex = i;

            bool isSelected = widget.IsSelected || (_selectedCardId.HasValue && _selectedCardId.Value == widget.Card.InstanceId);
            bool isHovered = widget.IsHovered || (_hoveredCardId.HasValue && _hoveredCardId.Value == widget.Card.InstanceId);

            // Subtle fan parting so neighboring cards make room for the hovered/selected card.
            if (focusIndex >= 0 && i != focusIndex)
            {
                int deltaIdx = i - focusIndex;
                float falloff = 1.0f / (Mathf.Abs(deltaIdx) + 0.35f);
                x += Mathf.Sign(deltaIdx) * NeighborPartPx * falloff;
            }

            float targetScale = RestScale;
            if (isSelected)
            {
                y = baseY - SelectedLiftPx;
                rot = 0.0f;
                zIndex = 60;
                targetScale = SelectedScale;
            }
            else if (isHovered)
            {
                y = baseY - HoverLiftPx;
                rot = 0.0f;
                zIndex = 50;
                targetScale = HoverScale;
            }

            widget.ZIndex = zIndex;

            if (!_motionStates.TryGetValue(widget.Card.InstanceId, out CardMotionState? state))
            {
                state = new CardMotionState();
                _motionStates[widget.Card.InstanceId] = state;
            }

            if (isSelected && !state.WasSelected)
            {
                state.ScaleVelocity += SelectPopImpulse;
            }
            else if (isHovered && !state.WasHovered && !isSelected)
            {
                state.ScaleVelocity += HoverPopImpulse;
            }

            state.WasHovered = isHovered;
            state.WasSelected = isSelected;
            state.TargetPos = new Vector2(x, y);
            state.TargetRot = rot;
            state.TargetScale = targetScale;
        }
    }
}
