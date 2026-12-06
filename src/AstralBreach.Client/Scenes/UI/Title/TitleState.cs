using AstralBreach.Application.Ports;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.Title;

/// <summary>
/// What the title keeps whether or not its scene is built: the content and progress it was configured with, whether a
/// saved run can be continued, and the player's picks for the next run.
/// </summary>
internal sealed class TitleState
{
    private IContentCatalog? _catalog;
    private MetaSnapshot? _meta;
    private CommanderDefId? _commander;

    /// <summary>The content the title offers, as the latest configure gave it.</summary>
    /// <exception cref="InvalidOperationException">The title hasn't been configured yet.</exception>
    public IContentCatalog Catalog =>
        _catalog ?? throw new InvalidOperationException("Configure the title screen with the content catalog before showing it.");

    /// <summary>The player's progress, as the latest configure or refresh gave it.</summary>
    /// <exception cref="InvalidOperationException">The title hasn't been given the player's progress yet.</exception>
    public MetaSnapshot Meta =>
        _meta ?? throw new InvalidOperationException("Configure the title screen with the player's progress before showing it.");

    /// <summary>Whether a saved run can be continued, as the latest configure said.</summary>
    public bool HasSavedRun { get; private set; }

    /// <summary>The commander the next run is led by.</summary>
    /// <exception cref="InvalidOperationException">No commander has been chosen, and the title hasn't been configured to offer any.</exception>
    public CommanderDefId Commander =>
        _commander ?? throw new InvalidOperationException("Configure the title screen with the content catalog before choosing a commander.");

    /// <summary>The battle mode the next run plays.</summary>
    public BattleModeKind Mode { get; private set; } = BattleModeKind.TacticalClash;

    /// <summary>The seed the title offers: the seed field's first text, or RANDOMIZE's latest roll. A blank field embarks with it.</summary>
    public ulong Seed { get; private set; } = 20261128UL;

    /// <summary>The Breach Depth the next run starts at, always one of the depths there are.</summary>
    public int BreachDepth { get; private set; }

    /// <summary>
    /// Takes the commanders to offer, whether a run can be continued, and the player's progress. A selected commander
    /// the catalog doesn't offer gives way to the first one the title lists.
    /// </summary>
    public void Configure(IContentCatalog catalog, bool hasSavedRun, MetaSnapshot meta)
    {
        ArgumentNullException.ThrowIfNull(catalog);
        ArgumentNullException.ThrowIfNull(meta);
        _catalog = catalog;
        HasSavedRun = hasSavedRun;
        _meta = meta;
        _commander = CommanderRoster.KeptSelection(_commander, catalog);
    }

    /// <summary>Takes the player's progress as it now stands.</summary>
    public void RefreshMeta(MetaSnapshot meta)
    {
        ArgumentNullException.ThrowIfNull(meta);
        _meta = meta;
    }

    public void SelectCommander(CommanderDefId commander) => _commander = commander;

    public void SelectMode(BattleModeKind mode) => Mode = mode;

    /// <summary>Moves the Breach Depth by <paramref name="delta"/>, stopping at the shallowest and the deepest.</summary>
    public void AdjustBreachDepth(int delta) =>
        BreachDepth = Math.Clamp(BreachDepth + delta, BreachDepthModifiers.MinBreachDepth, BreachDepthModifiers.MaxBreachDepth);

    /// <summary>Offers <paramref name="seed"/> as the title's seed.</summary>
    public void UseSeed(ulong seed) => Seed = seed;

    /// <summary>Applies a complete expedition setup loaded from the leaderboard.</summary>
    public void ApplySetup(CommanderDefId commander, BattleModeKind mode, ulong seed, int breachDepth)
    {
        if (!BreachDepthModifiers.IsBreachDepth(breachDepth))
        {
            throw new ArgumentOutOfRangeException(nameof(breachDepth), breachDepth, $"{breachDepth} is not a breach depth; {BreachDepthModifiers.PlayedRange}.");
        }

        _commander = commander;
        Mode = mode;
        Seed = seed;
        BreachDepth = breachDepth;
    }
}
