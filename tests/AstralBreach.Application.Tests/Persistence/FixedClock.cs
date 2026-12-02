namespace AstralBreach.Application.Tests.Persistence;

/// <summary>A clock stopped at one moment, so a test knows the time a repository stamps.</summary>
internal sealed class FixedClock(DateTimeOffset now) : TimeProvider
{
    public override DateTimeOffset GetUtcNow() => now.ToUniversalTime();
}
