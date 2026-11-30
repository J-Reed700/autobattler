using AstralBreach.Client.Scenes.Board.Standees.Look;
using Godot;

namespace AstralBreach.Client.Scenes.Board.Standees.Body;

/// <summary>The material a standee's card is drawn with, painted with its unit's look and the flash of a hit.</summary>
internal interface ICardSurface
{
    Material Material { get; }

    /// <summary>Paints the card with <paramref name="paint"/> and <paramref name="portrait"/>, null when the unit's art is missing.</summary>
    void Paint(CardPaint paint, Texture2D? portrait);

    /// <summary>Shows a hit flash of <paramref name="color"/> at <paramref name="amount"/>, 0 for none and 1 for full.</summary>
    void ShowHitFlash(float amount, Color color);
}
