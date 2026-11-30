using Godot;

namespace AstralBreach.Client.Scenes.Board.Standees.Motion;

/// <summary>A burst that swells the card, as a unit is promoted or lands a blink, and fades over a moment.</summary>
internal sealed class PromoteBurst
{
    // How much of a full burst fades each second.
    private const float FadeRate = 2.4f;

    // How far a full burst swells the card past its size.
    private const float Swell = 0.28f;

    // What is left of the burst: 1 for a full one, 0 once it has faded.
    private float _strength;

    /// <summary>Starts a burst of <paramref name="strength"/>, 1 for a full one.</summary>
    public void Start(float strength) => _strength = strength;

    /// <summary>Fades the burst over <paramref name="delta"/> seconds and gives the card's scale for what is left.</summary>
    public float Advance(float delta)
    {
        if (_strength > 0.0f)
        {
            _strength = Mathf.Max(0.0f, _strength - (delta * FadeRate));
        }

        return 1.0f + (Swell * _strength);
    }
}
