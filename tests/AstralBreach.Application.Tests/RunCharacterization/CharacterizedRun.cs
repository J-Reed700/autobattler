using System.Collections.Frozen;
using System.Globalization;
using AstralBreach.Application.Ports;
using AstralBreach.Application.Services;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Tests.RunCharacterization;

/// <summary>
/// One run the characterization plays: who leads it, how its battles play, its seed and Breach Depth, the cosmetics the
/// player owns while it is played, where the explorer's rotations start and the content it is played with.
/// <see cref="CharacterizedRuns"/> lists them.
/// </summary>
internal sealed record CharacterizedRun(
    CommanderDefId Commander,
    BattleModeKind Mode,
    ulong Seed,
    int BreachDepth,
    CosmeticOwnership Owned,
    int RotationOffset,
    ContentShape Content)
{
    public string Header => string.Create(
        CultureInfo.InvariantCulture,
        $"=== run {Commander} {Mode} seed={Seed:X16} depth={BreachDepth} owned={Owned} rotation={RotationOffset} content={Content}");

    public NewRunRequest Request => new(Commander, Mode, Seed, BreachDepth);

    /// <summary>The content this run is played with, shaped from the game's <paramref name="full"/> content.</summary>
    public IContentCatalog ContentFrom(IContentCatalog full) => SparseContent.Shape(full, Content, Commander);

    /// <summary>The cosmetics the player owns while this run is played, as the meta profile would pass them.</summary>
    public IReadOnlySet<CosmeticDefId> OwnedCosmetics(IContentCatalog catalog)
    {
        ArgumentNullException.ThrowIfNull(catalog);
        CosmeticDefId[] ids = [.. catalog.Cosmetics.Keys.OrderBy(static id => id.Value, StringComparer.Ordinal)];
        return Owned switch
        {
            CosmeticOwnership.None => FrozenSet<CosmeticDefId>.Empty,
            CosmeticOwnership.EveryOther => ids.Where(static (_, i) => i % 2 == 0).ToFrozenSet(),
            _ => ids.ToFrozenSet()
        };
    }
}
