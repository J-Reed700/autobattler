using AstralBreach.Client.Scenes.Board.Standees.Look;
using AstralBreach.Client.Scenes.Board.Standees.Motion;
using Godot;

namespace AstralBreach.Client.Scenes.Board.Standees.Body;

/// <summary>
/// A transparent cutout drawn with the standee shader, which outlines and tints the silhouette, turns it the way its
/// standee faces, and shows the unit's statuses, tier foil, shield and hit flash.
/// </summary>
internal sealed class ShadedCardSurface
{
    private readonly ShaderMaterial _material;

    public ShadedCardSurface(Shader shader)
    {
        _material = new ShaderMaterial { Shader = shader };
    }

    public Material Material => _material;

    public void Paint(CardPaint paint, Texture2D portrait)
    {
        _material.SetShaderParameter("portrait_tex", portrait);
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
        _material.SetShaderParameter("frame_style", paint.Frame.StyleCode);
        _material.SetShaderParameter("frame_primary", paint.Frame.Primary);
        _material.SetShaderParameter("frame_secondary", paint.Frame.Secondary);
        _material.SetShaderParameter("set_resonance", paint.Frame.SetResonance);
    }

    /// <summary>Turns the portrait to <paramref name="facing"/>: unit art is drawn facing left, so facing right mirrors it.</summary>
    public void Face(StandeeFacing facing) => _material.SetShaderParameter("mirrored", facing.FacesRight);

    public void ShowHitFlash(float amount, Color color)
    {
        _material.SetShaderParameter("hit_flash", amount);
        _material.SetShaderParameter("hit_flash_color", new Vector3(color.R, color.G, color.B));
    }
}
