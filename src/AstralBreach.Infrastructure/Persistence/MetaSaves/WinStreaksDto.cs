using AstralBreach.Domain.Meta;

namespace AstralBreach.Infrastructure.Persistence.MetaSaves;

/// <summary>Save-file shape of <see cref="WinStreaks"/>.</summary>
internal sealed class WinStreaksDto
{
    public required int Current { get; init; }
    public required int Best { get; init; }

    public static WinStreaksDto FromDomain(WinStreaks streaks)
    {
        ArgumentNullException.ThrowIfNull(streaks);
        return new WinStreaksDto
        {
            Current = streaks.Current,
            Best = streaks.Best
        };
    }

    public WinStreaks ToDomain() => new(Current, Best);
}
