using Godot;

namespace AstralBreach.Client.Scenes.UI.CardFace;

/// <summary>The hand card's own colors.</summary>
internal static class CardFacePalette
{
    /// <summary>The body of a card the player can pay for, at rest: darker than the elevated surface it lifts to.</summary>
    public static readonly Color RestingBody = new(0.068f, 0.080f, 0.104f, 0.98f);

    /// <summary>The dark gold fill of a Star cost the player can pay.</summary>
    public static readonly Color EmberCostFill = new(0.18f, 0.13f, 0.04f, 0.96f);

    /// <summary>The dark red fill of a Star cost the player can't pay yet.</summary>
    public static readonly Color EmberCostShortFill = new(0.20f, 0.08f, 0.10f, 0.96f);

    /// <summary>The cool grey wash over a card the player can't pay for.</summary>
    public static readonly Color UnaffordableTint = new(0.76f, 0.78f, 0.84f, 0.90f);
}
