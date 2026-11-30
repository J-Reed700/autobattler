namespace AstralBreach.Client.Presentation.Audio;

/// <summary>
/// Which pooled voice plays next. Starting at the rotation point it takes the first idle voice; when every voice
/// is busy it steals the one at the rotation point. Claiming a voice moves the rotation point just past it.
/// </summary>
public sealed class VoiceRotation
{
    private readonly int _voiceCount;
    private int _next;

    public VoiceRotation(int voiceCount)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(voiceCount);
        _voiceCount = voiceCount;
    }

    public int Select(Func<int, bool> isBusy)
    {
        ArgumentNullException.ThrowIfNull(isBusy);
        for (int i = 0; i < _voiceCount; i++)
        {
            int index = (_next + i) % _voiceCount;
            if (!isBusy(index))
            {
                return index;
            }
        }

        return _next;
    }

    public void Claim(int index)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(index);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(index, _voiceCount);
        _next = (index + 1) % _voiceCount;
    }
}
