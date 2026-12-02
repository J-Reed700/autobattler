using AstralBreach.Client.Scenes.Board.Standees.Look;
using Godot;

namespace AstralBreach.Client.Scenes.Board.Standees.Body;

/// <summary>
/// A card drawn with the standee shader, which frames the portrait in the rim color, mirrors it as its paint says, and
/// shows the unit's statuses, tier foil, shield and hit flash. A unit whose art is missing keeps the portrait the card
/// showed before, none on a new card.
/// </summary>
internal sealed class ShadedCardSurface : ICardSurface
{
    private readonly ShaderMaterial _material;

    public ShadedCardSurface(Shader shader)
    {
        _material = new ShaderMaterial { Shader = shader };
    }

    public Material Material => _material;

    public void Paint(CardPaint paint, Texture2D? portrait)
    {
        if (portrait is not null)
        {
            _material.SetShaderParameter("portrait_tex", portrait);
        }

        _material.SetShaderParameter("rim_color", paint.Rim);
        _material.SetShaderParameter("inner_glow_color", paint.InnerGlow);
        _material.SetShaderParameter("frozen_amount", paint.Statuses.Frozen);
        _material.SetShaderParameter("blight_amount", paint.Statuses.Blight);
        _material.SetShaderParameter("burn_amount", paint.Statuses.Burn);
        _material.SetShaderParameter("bleed_amount", paint.Statuses.Bleed);
        _material.SetShaderParameter("overload_amount", paint.Statuses.Overload);
        _material.SetShaderParameter("tier_glow", paint.TierGlow);
        _material.SetShaderParameter("shield_amount", paint.Shield);
        _material.SetShaderParameter("is_commander", paint.Commander);
        _material.SetShaderParameter("mirrored", paint.Mirrored);
    }

    public void ShowHitFlash(float amount, Color color)
    {
        _material.SetShaderParameter("hit_flash", amount);
        _material.SetShaderParameter("hit_flash_color", new Vector3(color.R, color.G, color.B));
    }
}
