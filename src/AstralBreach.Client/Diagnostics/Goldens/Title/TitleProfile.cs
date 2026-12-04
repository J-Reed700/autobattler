using AstralBreach.Application.Ports;
using AstralBreach.Application.Services;
using AstralBreach.Client.Diagnostics.Goldens.Trophies;
using AstralBreach.Client.Startup;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Diagnostics.Goldens.Title;

/// <summary>
/// The player's data a golden launches the game with: their progression, which never saves, and the slot their run is
/// saved in, kept in memory. So a golden can't touch the player's own data.
/// </summary>
internal sealed class TitleProfile
{
    // The first lost expedition: a fresh run that falls in its first battle.
    private const ulong LostSeed = 11;
    private const int LostBreachDepth = 2;
    private static readonly CommanderDefId LostCommander = new("kaelen");
    private static readonly DateTimeOffset FirstLossAt = new(2026, 11, 2, 9, 0, 0, TimeSpan.Zero);
    private static readonly DateTimeOffset SecondLossAt = new(2026, 11, 3, 9, 0, 0, TimeSpan.Zero);

    private TitleProfile(MetaProgression meta, GoldenRunStore slot)
    {
        Meta = meta;
        Slot = slot;
    }

    /// <summary>The player's progression: what they own and the expeditions they finished.</summary>
    public MetaProgression Meta { get; }

    /// <summary>The slot the player's run is saved in, which CONTINUE resumes.</summary>
    public GoldenRunStore Slot { get; }

    /// <summary>A first launch: nothing owned, no expedition finished and none saved.</summary>
    public static TitleProfile FirstLaunch(IContentCatalog catalog)
    {
        ArgumentNullException.ThrowIfNull(catalog);
        return new TitleProfile(MetaProgression.Unsaved(catalog), GoldenRunStore.Empty());
    }

    /// <summary>
    /// A player who finished two expeditions and lost both: a fresh Kaelen run, lost in its first battle, and then the
    /// trophy walk's run, lost after its three elites dropped the trophies the player owns. No run is saved.
    /// </summary>
    /// <exception cref="InvalidOperationException">A seeded run no longer goes the way the profile needs.</exception>
    public static TitleProfile Seasoned(IContentCatalog catalog)
    {
        ArgumentNullException.ThrowIfNull(catalog);
        TrophyWalk walk = TrophyWalk.Take(catalog);
        RunSession lost = RunSession.StartNewRun(
            new NewRunRequest(LostCommander, BattleModeKind.TacticalClash, LostSeed, LostBreachDepth),
            catalog,
            new BattleFactory(catalog),
            GoldenRunStore.Empty().Store);
        LostExpedition.Record(lost, walk.Meta, FirstLossAt);
        LostExpedition.Record(walk.Run, walk.Meta, SecondLossAt);
        return new TitleProfile(walk.Meta, GoldenRunStore.Empty());
    }
}
