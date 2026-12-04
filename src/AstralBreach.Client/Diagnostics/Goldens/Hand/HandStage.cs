using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Diagnostics.Goldens.Widgets;
using AstralBreach.Client.Scenes.UI;
using Godot;

namespace AstralBreach.Client.Diagnostics.Goldens.Hand;

/// <summary>The hand golden's cast: the hand in its dock, the owner answering it, and the pointer over it.</summary>
internal sealed class HandStage
{
    // Above the command dock, where no control lies under the pointer.
    private static readonly Vector2 AboveTheDockOffset = new(0.0f, -60.0f);

    public HandStage(CardHandView hand, PanelContainer dock, HandOwner owner, WidgetPointer pointer)
    {
        Hand = hand;
        Dock = dock;
        Owner = owner;
        Pointer = pointer;
    }

    public CardHandView Hand { get; }

    public PanelContainer Dock { get; }

    public HandOwner Owner { get; }

    public WidgetPointer Pointer { get; }

    /// <summary>A viewport point above the dock, over no control, where the pointer has left the hand.</summary>
    public Vector2 AboveTheDock => Hand.GlobalPosition + new Vector2(Hand.Size.X * 0.5f, 0.0f) + AboveTheDockOffset;

    /// <summary>A viewport point inside the hand's rect but left of every card, over no card.</summary>
    public Vector2 BesideTheCards => Hand.GlobalPosition + new Vector2(8.0f, Hand.Size.Y * 0.5f);

    /// <summary>The viewport point over the centre of the card showing <paramref name="card"/>, as it stands now.</summary>
    public Vector2 CentreOf(CardSnapshot card)
    {
        CardWidget widget = Hand.GetChildren().OfType<CardWidget>()
            .SingleOrDefault(w => !w.IsQueuedForDeletion() && w.Card?.InstanceId == card.InstanceId)
            ?? throw new InvalidOperationException($"The hand shows no {card.InstanceId}.");
        return widget.GetGlobalTransform() * (widget.Size * 0.5f);
    }

    /// <summary>Moves the pointer over the centre of the card showing <paramref name="card"/>.</summary>
    public void PointAt(CardSnapshot card) => Pointer.MoveTo(CentreOf(card));
}
