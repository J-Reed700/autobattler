using AstralBreach.Application.Ports;
using AstralBreach.Infrastructure.Persistence;

namespace AstralBreach.Client.Startup;

/// <summary>
/// The run store a golden saves its run to: it lives in memory, so a golden can't touch the player's data, and it lets
/// the golden read back the run's latest save, which a golden keeps to enter a room again. Like <see cref="GameContent"/>
/// it is a composition root, so the golden rooms never name Infrastructure or call a port's members themselves.
/// </summary>
internal sealed class GoldenRunStore
{
    private readonly InMemoryRunRepository _repository;

    private GoldenRunStore(InMemoryRunRepository repository)
    {
        _repository = repository;
    }

    /// <summary>The port a session and the resumer save and load the run through.</summary>
    public IRunRepository Store => _repository;

    /// <summary>The run's latest save.</summary>
    /// <exception cref="InvalidOperationException">The run has saved nothing, or deleted its save.</exception>
    public SavedRun Latest => _repository.Latest;

    /// <summary>A store holding no save.</summary>
    public static GoldenRunStore Empty() => new(new InMemoryRunRepository());

    /// <summary>A store already holding <paramref name="saved"/>, for a session to continue from.</summary>
    public static GoldenRunStore Holding(SavedRun saved) => new(InMemoryRunRepository.Holding(saved));
}
