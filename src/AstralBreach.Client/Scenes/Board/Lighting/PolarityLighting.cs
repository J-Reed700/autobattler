using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.Board.Lighting;

/// <summary>
/// The key light and player rim light the board shows. The act sets their base colors; while a battle's polarity is
/// active the key light warms toward Solar or cools toward Umbral and the rim takes the polarity's hue. The lights ease
/// toward that target frame by frame, or snap to it.
/// </summary>
internal sealed class PolarityLighting
{
    private const float BaseKeyEnergy = 1.25f;
    private const float SolarKeyEnergy = 1.38f;
    private const float UmbralKeyEnergy = 1.14f;
    private const float EaseRate = 4.5f;

    private Color _actKeyColor = BoardPalette.StarlightKey;
    private Color _actPlayerRimColor = AstralPalette.PlayerAccent;
    private bool _polarityActive;
    private BattlePolarity _polarity = BattlePolarity.Solar;

    public Color KeyColor { get; private set; } = BoardPalette.StarlightKey;

    public float KeyEnergy { get; private set; } = BaseKeyEnergy;

    public Color PlayerRimColor { get; private set; } = AstralPalette.PlayerAccent;

    public void SetPolarity(BattlePolarity polarity, bool active)
    {
        _polarity = polarity;
        _polarityActive = active;
    }

    public void SetActColors(Color keyColor, Color playerRimColor)
    {
        _actKeyColor = keyColor;
        _actPlayerRimColor = playerRimColor;
    }

    public void EaseTowardTarget(float dt)
    {
        (Color targetKeyCol, float targetKeyEnergy, Color targetRimCol) = Target();
        float t = Mathf.Clamp(dt * EaseRate, 0.0f, 1.0f);

        KeyColor = KeyColor.Lerp(targetKeyCol, t);
        KeyEnergy = Mathf.Lerp(KeyEnergy, targetKeyEnergy, t);
        PlayerRimColor = PlayerRimColor.Lerp(targetRimCol, t);
    }

    public void SnapToTarget()
    {
        (KeyColor, KeyEnergy, PlayerRimColor) = Target();
    }

    private (Color KeyColor, float KeyEnergy, Color PlayerRimColor) Target()
    {
        if (!_polarityActive)
        {
            return (_actKeyColor, BaseKeyEnergy, _actPlayerRimColor);
        }

        if (_polarity == BattlePolarity.Solar)
        {
            Color solarKey = _actKeyColor.Lerp(BoardPalette.SolarKeyTint, 0.52f);
            Color solarRim = _actPlayerRimColor.Lerp(AstralPalette.SolarAmber, 0.38f);
            return (solarKey, SolarKeyEnergy, solarRim);
        }

        Color umbralKey = _actKeyColor.Lerp(BoardPalette.UmbralKeyTint, 0.52f);
        Color umbralRim = _actPlayerRimColor.Lerp(AstralPalette.UmbralViolet, 0.38f);
        return (umbralKey, UmbralKeyEnergy, umbralRim);
    }
}
