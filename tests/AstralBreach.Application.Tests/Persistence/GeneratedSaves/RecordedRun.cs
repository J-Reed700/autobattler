using AstralBreach.Application.Ports;
using AstralBreach.Application.Services;
using AstralBreach.Domain.Primitives;
using AstralBreach.Infrastructure.Catalogs;

namespace AstralBreach.Application.Tests.Persistence.GeneratedSaves;

/// <summary>One autopiloted run that run saves are recorded from.</summary>
/// <param name="Commander">The commander the run is played with.</param>
/// <param name="Mode">The battle mode the run is played in.</param>
/// <param name="Seed">The run's seed.</param>
/// <param name="BreachDepth">The Breach Depth the run is played at.</param>
/// <param name="RotationOffset">Where the golden master's policy starts its rotation.</param>
/// <param name="SeeksApexFights">Whether the run seeks apex fights, as <see cref="ApexFightSeeker"/> plays them.</param>
internal sealed record RecordedRun(CommanderDefId Commander, BattleModeKind Mode, ulong Seed, int BreachDepth, int RotationOffset, bool SeeksApexFights)
{
    /// <summary>
    /// The generated saves' only run start, so a change to how a run starts is a one-line change here. The session saves
    /// to <paramref name="repository"/>, where the recorder reads its saves from.
    /// </summary>
    public RunSession Start(JsonContentCatalog catalog, IRunRepository repository) =>
        TestHelpers.StartRun(new NewRunRequest(Commander, Mode, Seed, BreachDepth), catalog, new BattleFactory(catalog), repository);
}
