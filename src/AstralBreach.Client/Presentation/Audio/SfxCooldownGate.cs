using AstralBreach.Audio.Cues;

namespace AstralBreach.Client.Presentation.Audio;

/// <summary>
/// Per-cue voice throttling: a cue played again inside its cooldown is dropped, so a burst of identical combat
/// events can't stack one sound into clipping. The clock is injected, which keeps the window testable.
/// </summary>
public sealed class SfxCooldownGate
{
    private readonly Func<long> _nowMs;
    private readonly Dictionary<SfxCueId, long> _lastPlayMs = [];

    public SfxCooldownGate(Func<long> nowMs)
    {
        ArgumentNullException.ThrowIfNull(nowMs);
        _nowMs = nowMs;
    }

    /// <summary>
    /// Admits a play of <paramref name="id"/> unless it last played less than <paramref name="cooldownMs"/> ago. An
    /// admitted play starts a new window; a dropped one does not. A cooldown of 0 never throttles.
    /// </summary>
    /// <returns>Whether the play goes ahead.</returns>
    public bool TryAdmit(SfxCueId id, int cooldownMs)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(cooldownMs);
        long nowMs = _nowMs();
        if (cooldownMs > 0
            && _lastPlayMs.TryGetValue(id, out long lastMs)
            && (nowMs - lastMs) < cooldownMs)
        {
            return false;
        }

        _lastPlayMs[id] = nowMs;
        return true;
    }
}
