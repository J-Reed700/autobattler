using System.Collections.Immutable;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.HandFan;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.UI;

/// <summary>
/// Fanned bottom-center card hand arc that smoothly animates card positions,
/// rotation angles, elastic hover/selection scale pops, neighbor parting, and Z-ordering.
/// </summary>
public partial class CardHandView : Control
{
    private readonly HandFanLayout _layout = new(new Vector2(CardWidget.CardWidth, CardWidget.CardHeight));
    private readonly List<HandFanSlot> _orderedSlots = [];
    private readonly Dictionary<CardInstanceId, HandFanSlot> _slotsById = [];

    private CardInstanceId? _selectedCardId;
    private CardInstanceId? _hoveredCardId;
    private HeroCosmeticDefinition? _commanderFrame;
    private ActiveCosmeticSetSnapshot? _activeSet;

    private readonly ArtLibrary _art;

    public CardHandView(ArtLibrary art)
    {
        ArgumentNullException.ThrowIfNull(art);
        _art = art;
    }

    public event Action<CardSnapshot>? CardClicked;
    public event Action<CardSnapshot?>? CardHovered;
    public event Action<CardSnapshot>? CardDragStarted;
    public event Action<Vector2>? CardDragMoved;
    public event Action<CardSnapshot, Vector2>? CardDragEnded;

    public override void _Ready()
    {
        MouseFilter = MouseFilterEnum.Ignore;
        ClipContents = false;
        Resized += RecalculateTargets;
        RecalculateTargets();
    }

    public override void _ExitTree() => Resized -= RecalculateTargets;

    public void SetHand(IReadOnlyList<CardSnapshot> hand, CardInstanceId? selectedCardId)
    {
        ArgumentNullException.ThrowIfNull(hand);

        _selectedCardId = selectedCardId;

        var incomingIds = new HashSet<CardInstanceId>();
        var nextOrdered = new List<HandFanSlot>(hand.Count);

        for (int i = 0; i < hand.Count; i++)
        {
            CardSnapshot card = hand[i];
            incomingIds.Add(card.InstanceId);

            bool selected = _selectedCardId.HasValue && _selectedCardId.Value == card.InstanceId;

            if (!_slotsById.ContainsKey(card.InstanceId))
            {
                AddSlot(card.InstanceId);
            }

            HandFanSlot slot = _slotsById[card.InstanceId];
            slot.Widget.SetCard(card, selected);
            nextOrdered.Add(slot);
        }

        RemoveSlotsNotIn(incomingIds);

        _orderedSlots.Clear();
        _orderedSlots.AddRange(nextOrdered);

        RecalculateTargets();
    }

    /// <summary>Updates Commander Frame and active set resonance styling applied to Heroic hand cards.</summary>
    public void SetCommanderCosmetics(HeroCosmeticDefinition? frame, ActiveCosmeticSetSnapshot? activeSet)
    {
        _commanderFrame = frame;
        _activeSet = activeSet;
        foreach (HandFanSlot slot in _orderedSlots)
        {
            slot.Widget.SetCommanderCosmetics(frame, activeSet);
        }
    }

    private void AddSlot(CardInstanceId cardId)
    {
        var widget = new CardWidget(_art);
        widget.SetCommanderCosmetics(_commanderFrame, _activeSet);
        widget.CardSelected += OnCardWidgetSelected;
        widget.CardHoverChanged += OnCardWidgetHoverChanged;
        widget.CardDragStarted += OnCardWidgetDragStarted;
        widget.CardDragMoved += OnCardWidgetDragMoved;
        widget.CardDragEnded += OnCardWidgetDragEnded;
        AddChild(widget);
        _slotsById[cardId] = new HandFanSlot(cardId, widget, _layout.SpawnPoint(Size));
    }

    // Remove cards no longer in hand.
    private void RemoveSlotsNotIn(HashSet<CardInstanceId> incomingIds)
    {
        var removedIds = _slotsById.Keys.Where(id => !incomingIds.Contains(id)).ToList();
        foreach (CardInstanceId removedId in removedIds)
        {
            CardWidget stale = _slotsById[removedId].Widget;
            stale.CardSelected -= OnCardWidgetSelected;
            stale.CardHoverChanged -= OnCardWidgetHoverChanged;
            stale.CardDragStarted -= OnCardWidgetDragStarted;
            stale.CardDragMoved -= OnCardWidgetDragMoved;
            stale.CardDragEnded -= OnCardWidgetDragEnded;
            _slotsById.Remove(removedId);
            stale.QueueFree();

            if (_hoveredCardId.HasValue && _hoveredCardId.Value == removedId)
            {
                _hoveredCardId = null;
                CardHovered?.Invoke(null);
            }
        }
    }

    /// <summary>
    /// Returns the global screen coordinate of the selected card's top-center edge
    /// for drawing a targeting arc on the hex board.
    /// </summary>
    public Vector2? GetSelectedCardScreenOrigin()
    {
        if (!_selectedCardId.HasValue || !_slotsById.TryGetValue(_selectedCardId.Value, out HandFanSlot? slot))
        {
            return null;
        }

        CardWidget widget = slot.Widget;
        Vector2 localTopCenter = new(CardWidget.CardWidth * 0.5f, 0.0f);
        return widget.IsInsideTree()
            ? widget.GetGlobalTransform() * localTopCenter
            : widget.GlobalPosition + localTopCenter;
    }

    public override void _Process(double delta)
    {
        if (!IsVisibleInTree() || _orderedSlots.Count == 0)
        {
            return;
        }

        float stepSeconds = HandFanEasing.StepSeconds(delta);
        float blend = HandFanEasing.Blend(stepSeconds);

        for (int i = 0; i < _orderedSlots.Count; i++)
        {
            _orderedSlots[i].Glide(stepSeconds, blend);
        }
    }

    private void OnCardWidgetSelected(CardSnapshot card)
    {
        CardClicked?.Invoke(card);
    }

    private void OnCardWidgetDragStarted(CardSnapshot card) => CardDragStarted?.Invoke(card);

    private void OnCardWidgetDragMoved(Vector2 globalPosition) => CardDragMoved?.Invoke(globalPosition);

    private void OnCardWidgetDragEnded(CardSnapshot card, Vector2 globalPosition) => CardDragEnded?.Invoke(card, globalPosition);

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
        List<HandFanCard> cards = _orderedSlots.ConvertAll(FanCardOf);
        ImmutableArray<HandFanPose> poses = _layout.Arrange(Size, cards);
        for (int i = 0; i < poses.Length; i++)
        {
            _orderedSlots[i].Aim(poses[i], cards[i]);
        }
    }

    private HandFanCard FanCardOf(HandFanSlot slot) => new(
        slot.Widget.IsSelected || (_selectedCardId.HasValue && _selectedCardId.Value == slot.CardId),
        slot.Widget.IsHovered || (_hoveredCardId.HasValue && _hoveredCardId.Value == slot.CardId));
}
