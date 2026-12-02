using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.Board.Standees.Look;
using Godot;

namespace AstralBreach.Client.Scenes.Board.Standees.Body;

/// <summary>
/// A card drawn without the standee shader: the portrait, none when the unit's art is missing, mirrored as its paint
/// says, tinted frosty while the unit is frozen or green as blight builds, glowing faintly in its rim color and toward
/// the color of a hit flash.
/// </summary>
internal sealed class PlainCardSurface : ICardSurface
{
    private const float Glow = 0.35f;
    private const float FlashGlow = 2.2f;

    // How far full blight tints the card toward green.
    private const float BlightTint = 0.4f;

    private static readonly Color FrozenColor = new(0.65f, 0.92f, 1.0f, 1.0f);
    private static readonly Color BlightColor = new(0.65f, 0.95f, 0.45f, 1.0f);

    private readonly StandardMaterial3D _material = new()
    {
        Transparency = BaseMaterial3D.TransparencyEnum.Alpha,
        CullMode = BaseMaterial3D.CullModeEnum.Disabled,
        Roughness = 0.45f,
        Metallic = 0.1f,
        EmissionEnabled = true,
        Emission = AstralPalette.PlayerAccent,
        EmissionEnergyMultiplier = Glow
    };

    // The rim color the card was last painted with, which a hit flash glows from.
    private Color _rim = AstralPalette.PlayerAccent;

    public Material Material => _material;

    public void Paint(CardPaint paint, Texture2D? portrait)
    {
        _rim = paint.Rim;
        _material.AlbedoTexture = portrait;
        _material.Uv1Scale = new Vector3(paint.Mirrored ? -1.0f : 1.0f, 1.0f, 1.0f);
        _material.Uv1Offset = new Vector3(paint.Mirrored ? 1.0f : 0.0f, 0.0f, 0.0f);
        _material.AlbedoColor = paint.Statuses.Frozen > 0.0f
            ? FrozenColor
            : paint.Statuses.Blight > 0.0f
                ? Colors.White.Lerp(BlightColor, paint.Statuses.Blight * BlightTint)
                : Colors.White;
    }

    public void ShowHitFlash(float amount, Color color)
    {
        _material.Emission = _rim.Lerp(color, amount);
        _material.EmissionEnergyMultiplier = Glow + (amount * FlashGlow);
    }
}
