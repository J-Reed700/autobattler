using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.UI.HandFan;

/// <summary>One card standing in the hand: moves its widget toward the pose the fan gives it.</summary>
internal sealed class HandFanSlot
{
    private readonly CardScaleSpring _spring = CardScaleSpring.Drawn();
    private HandFanPose _target;

    /// <summary>
    /// Takes over the motion of <paramref name="widget"/>, which shows the card just drawn as
    /// <paramref name="cardId"/>, and places it at <paramref name="spawnPoint"/>.
    /// </summary>
    public HandFanSlot(CardInstanceId cardId, CardWidget widget, Vector2 spawnPoint)
    {
        CardId = cardId;
        Widget = widget;

        // CardHandView owns position, rotation, and elastic scale spring directly for conflict-free motion.
        widget.SetProcess(false);
        widget.PivotOffset = new Vector2(CardWidget.CardWidth * 0.5f, CardWidget.CardHeight * 0.5f);

        // Spawn newly drawn cards slightly below the hand so they glide up and spring into the arc.
        widget.Position = spawnPoint;
        widget.Scale = new Vector2(_spring.Scale, _spring.Scale);
    }

    /// <summary>The card the slot holds.</summary>
    public CardInstanceId CardId { get; }

    /// <summary>The widget showing the card.</summary>
    public CardWidget Widget { get; }

    /// <summary>Sends the card toward <paramref name="pose"/>, drawn at its depth at once.</summary>
    public void Aim(HandFanPose pose, HandFanCard card)
    {
        Widget.ZIndex = pose.ZIndex;
        _spring.Aim(pose.Scale, card);
        _target = pose;
    }

    /// <summary>Moves the card one frame of <paramref name="stepSeconds"/> on toward its pose.</summary>
    public void Glide(float stepSeconds, float blend)
    {
        Widget.Position = HandFanEasing.Toward(Widget.Position, _target.Position, blend);
        Widget.Rotation = HandFanEasing.TurnToward(Widget.Rotation, _target.Rotation, blend);

        // Elastic spring scale pop (Wildfrost / Balatro tactile bounce)
        if (_spring.IsMoving)
        {
            _spring.Advance(stepSeconds);
            Widget.Scale = new Vector2(_spring.Scale, _spring.Scale);
        }
    }
}
