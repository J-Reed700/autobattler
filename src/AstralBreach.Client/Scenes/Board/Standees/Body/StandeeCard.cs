using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.Board.Standees.Look;
using AstralBreach.Client.Scenes.Board.Standees.Motion;
using Godot;

namespace AstralBreach.Client.Scenes.Board.Standees.Body;

/// <summary>
/// The illustrated card standing on a standee's pedestal, pitched back toward the camera, which flashes when its unit
/// is hit. It is drawn with the standee shader; a shader that fails to load stays missing, since
/// <see cref="ArtRegistry"/> remembers the failure, and the card falls back to a <see cref="PlainCardSurface"/>.
/// </summary>
internal sealed class StandeeCard
{
    private const string ShaderPath = "res://Shaders/token_standee.gdshader";

    // The card's width and height as built, at the plain size.
    private const float BuiltSize = 1.28f;

    // How high the card's center stands as built.
    private const float BuiltHeight = 0.78f;

    private readonly MeshInstance3D _card;
    private readonly QuadMesh _quad = new() { Size = new Vector2(BuiltSize, BuiltSize) };
    private readonly ICardSurface _surface;
    private readonly HitFlash _flash = new();

    public StandeeCard(Node3D standee)
    {
        Shader? shader = ArtRegistry.LoadShaderSafe(ShaderPath);
        _surface = shader is not null ? new ShadedCardSurface(shader) : new PlainCardSurface();
        _card = new MeshInstance3D
        {
            Name = "StandeeCard",
            Mesh = _quad,
            MaterialOverride = _surface.Material,
            Position = new Vector3(0.0f, BuiltHeight, 0.0f),
            RotationDegrees = new Vector3(StandeeMotion.CardTiltDegrees, 0.0f, 0.0f)
        };
        standee.AddChild(_card);
    }

    /// <summary>Makes the card <paramref name="size"/> wide and high.</summary>
    public void Resize(float size) => _quad.Size = new Vector2(size, size);

    public void Pose(StandeePose pose)
    {
        _card.Position = pose.CardPosition;
        _card.RotationDegrees = pose.CardRotationDegrees;
        _card.Scale = pose.CardScale;
    }

    /// <summary>Paints the card with <paramref name="paint"/> and <paramref name="portrait"/>, null when the unit's art is missing.</summary>
    public void Paint(CardPaint paint, Texture2D? portrait)
    {
        _surface.Paint(paint, portrait);
        ShowHitFlash();
    }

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
