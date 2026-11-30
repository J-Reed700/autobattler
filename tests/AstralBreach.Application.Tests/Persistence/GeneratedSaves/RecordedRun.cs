using AstralBreach.Application.Services;
using AstralBreach.Domain.Primitives;
using AstralBreach.Infrastructure.Catalogs;

namespace AstralBreach.Application.Tests.Persistence.GeneratedSaves;

/// <summary>One autopiloted run that run saves are recorded from.</summary>
internal sealed record RecordedRun(CommanderDefId Commander, BattleModeKind Mode, ulong Seed, int BreachDepth, int RotationOffset, bool SeeksApexElites)
{
    /// <summary>
    /// The generated saves' only call to <see cref="RunSession.StartNewRun"/>, so a change to its signature is a
    /// one-line change here.
    /// </summary>
    public RunSession Start(JsonContentCatalog catalog) =>
        RunSession.StartNewRun(Commander, Mode, Seed, catalog, new BattleFactory(catalog), breachDepth: BreachDepth);
}
