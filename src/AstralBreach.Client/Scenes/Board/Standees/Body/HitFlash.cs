using Godot;

namespace AstralBreach.Client.Scenes.Board.Standees.Body;

/// <summary>
/// The flash of a hit on a standee's card: white, or gold-white and slower to fade for a critical hit.
/// </summary>
internal sealed class HitFlash
{
    private const float FadeRate = 4.5f;
    private const float CriticalFadeRate = 3.2f;

    private static readonly Color CriticalColor = new(1.0f, 0.88f, 0.35f);

    // How much of a full flash fades each second.
    private float _fadeRate = FadeRate;

    /// <summary>How bright the flash is: 1 as it strikes, 0 once it has faded.</summary>
    public float Amount { get; private set; }

    public Color Color { get; private set; } = Colors.White;

    public void Start(bool critical)
    {
        Amount = 1.0f;
        Color = critical ? CriticalColor : Colors.White;
        _fadeRate = critical ? CriticalFadeRate : FadeRate;
    }

    /// <summary>Fades the flash over <paramref name="delta"/> seconds; false when there was none left to fade.</summary>
    public bool Fade(float delta)
    {
        if (Amount <= 0.0f)
        {
            return false;
        }

        Amount = Mathf.Max(0.0f, Amount - (delta * _fadeRate));
        return true;
    }
}
