using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.Board.Standees.Look;
using AstralBreach.Client.Scenes.Board.Standees.Motion;
using Godot;

namespace AstralBreach.Client.Scenes.Board.Standees.Body;

/// <summary>
/// The illustrated card standing on a standee's pedestal, pitched back toward the camera, which flashes when its unit
/// is hit. It is drawn with the standee shader.
/// </summary>
internal sealed class StandeeCard
{
    private readonly MeshInstance3D _card;
    private readonly ShadedCardSurface _surface;
    private readonly HitFlash _flash = new();

    /// <summary>Builds the card onto <paramref name="standee"/>, as big as <paramref name="size"/> and at its rest height until it is resized or posed.</summary>
    public StandeeCard(Node3D standee, StandeeSize size)
    {
        _surface = new ShadedCardSurface(ClientShaders.TokenStandee);
        _card = new MeshInstance3D
        {
            Name = "StandeeCard",
            Mesh = new QuadMesh { Size = new Vector2(size.CardSize, size.CardSize) },
            MaterialOverride = _surface.Material,
            Position = new Vector3(0.0f, size.CardRestHeight, 0.0f),
            RotationDegrees = new Vector3(StandeeMotion.CardTiltDegrees, 0.0f, 0.0f)
        };
        standee.AddChild(_card);
    }

    /// <summary>Makes the cutout quad <paramref name="size"/> wide and high.</summary>
    public void Resize(float size) => _card.Mesh = new QuadMesh { Size = new Vector2(size, size) };

    public void Pose(StandeePose pose)
    {
        _card.Position = pose.CardPosition;
        _card.RotationDegrees = pose.CardRotationDegrees;
        _card.Scale = pose.CardScale;
    }

    /// <summary>Paints the card with <paramref name="paint"/> and <paramref name="portrait"/>.</summary>
    public void Paint(CardPaint paint, Texture2D portrait)
    {
        _surface.Paint(paint, portrait);
        ShowHitFlash();
    }

    /// <summary>Turns the card's portrait to <paramref name="facing"/>.</summary>
    public void Face(StandeeFacing facing) => _surface.Face(facing);

    /// <summary>Flashes the card for a hit, gold-white for a <paramref name="critical"/> one.</summary>
    public void FlashHit(bool critical)
    {
        _flash.Start(critical);
        ShowHitFlash();
    }

    /// <summary>Fades the card's hit flash over <paramref name="delta"/> seconds.</summary>
    public void FadeHitFlash(float delta)
    {
        if (_flash.Fade(delta))
        {
            ShowHitFlash();
        }
    }

    private void ShowHitFlash() => _surface.ShowHitFlash(_flash.Amount, _flash.Color);
}
