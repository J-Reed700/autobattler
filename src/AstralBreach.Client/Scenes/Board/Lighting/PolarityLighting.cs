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
    /// <summary>The energy of the key light while no polarity is active.</summary>
    public const float BaseKeyEnergy = 1.25f;

    private const float SolarKeyEnergy = 1.38f;
    private const float UmbralKeyEnergy = 1.14f;
    private const float EaseRate = 4.5f;

    private Color _actKeyColor;
    private Color _actPlayerRimColor;
    private bool _polarityActive;
    private BattlePolarity _polarity = BattlePolarity.Solar;

    /// <summary>Lights the board as <paramref name="theme"/> does, with no polarity active.</summary>
    public PolarityLighting(ActTheme theme)
    {
        ArgumentNullException.ThrowIfNull(theme);
        _actKeyColor = theme.KeyLight;
        _actPlayerRimColor = theme.PlayerRim;
        KeyColor = theme.KeyLight;
        PlayerRimColor = theme.PlayerRim;
    }

    public Color KeyColor { get; private set; }

    public float KeyEnergy { get; private set; } = BaseKeyEnergy;

    public Color PlayerRimColor { get; private set; }

    public void SetPolarity(BattlePolarity polarity, bool active)
    {
        _polarity = polarity;
        _polarityActive = active;
    }

    /// <summary>Takes the act's key and rim colors as the ones the polarity warms or cools; the lights keep what they show until they ease or snap.</summary>
    public void SetTheme(ActTheme theme)
    {
        ArgumentNullException.ThrowIfNull(theme);
        _actKeyColor = theme.KeyLight;
        _actPlayerRimColor = theme.PlayerRim;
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

        return _polarity switch
        {
            BattlePolarity.Solar => (
                _actKeyColor.Lerp(BoardPalette.SolarKeyTint, 0.52f),
                SolarKeyEnergy,
                _actPlayerRimColor.Lerp(AstralPalette.SolarAmber, 0.38f)),
            BattlePolarity.Umbral => (
                _actKeyColor.Lerp(BoardPalette.UmbralKeyTint, 0.52f),
                UmbralKeyEnergy,
                _actPlayerRimColor.Lerp(AstralPalette.UmbralViolet, 0.38f)),
            _ => throw new ArgumentOutOfRangeException(nameof(_polarity), _polarity, "Unsupported battle polarity.")
        };
    }
}
