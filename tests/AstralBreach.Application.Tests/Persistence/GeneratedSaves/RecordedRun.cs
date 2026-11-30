using AstralBreach.Application.Ports;
using AstralBreach.Application.Services;
using AstralBreach.Domain.Primitives;
using AstralBreach.Infrastructure.Catalogs;

namespace AstralBreach.Application.Tests.Persistence.GeneratedSaves;

/// <summary>One autopiloted run that run saves are recorded from.</summary>
internal sealed record RecordedRun(CommanderDefId Commander, BattleModeKind Mode, ulong Seed, int BreachDepth, int RotationOffset, bool SeeksApexElites)
{
    /// <summary>
    /// The generated saves' only run start, so a change to how a run starts is a one-line change here. The session saves
    /// to <paramref name="repository"/>, where the recorder reads its saves from.
    /// </summary>
    public RunSession Start(JsonContentCatalog catalog, IRunRepository repository) =>
        RunSession.StartNewRun(new NewRunRequest(Commander, Mode, Seed, BreachDepth), catalog, new BattleFactory(catalog), repository);
}
