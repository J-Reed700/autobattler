using AstralBreach.Application.Ports;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.RunEnd;

/// <summary>
/// What the run end keeps whether or not its scene is built, so that a summary given before then shows once it is: the
/// summary, the catalog its trophy is drawn from, the Hero cosmetics the player owns and wears, and newly unlocked
/// prestige mastery cosmetics.
/// </summary>
internal sealed class RunEndState
{
    private RunEndModel? _summary;
    private IContentCatalog? _catalog;

    /// <summary>Whether the run end has been given a summary yet.</summary>
    public bool Summarised => _summary is not null;

    /// <summary>What the latest summary shows.</summary>
    /// <exception cref="InvalidOperationException">The run end hasn't been given a summary yet.</exception>
    public RunEndModel Shown => _summary ?? throw NotSummarised();

    /// <summary>The catalog the latest summary was given.</summary>
    /// <exception cref="InvalidOperationException">The run end hasn't been given a summary yet.</exception>
    public IContentCatalog Catalog => _catalog ?? throw NotSummarised();

    /// <summary>The Hero cosmetics the player owns and wears, as last given; none before then.</summary>
    public HeroCosmeticsSnapshot Cosmetics { get; private set; } = HeroCosmeticsSnapshot.Empty;

    /// <summary>Prestige mastery cosmetics newly unlocked by this finished run.</summary>
    public IReadOnlyList<CosmeticDefId> MasteryUnlocks { get; private set; } = [];

    /// <summary>Takes what a summary shows, the catalog it was given, and the Hero cosmetics it was given.</summary>
    public void Summarise(RunEndModel summary, IContentCatalog catalog, HeroCosmeticsSnapshot cosmetics) =>
        Summarise(summary, catalog, cosmetics, []);

    /// <summary>Takes what a summary shows, including newly unlocked prestige mastery cosmetics.</summary>
    public void Summarise(
        RunEndModel summary,
        IContentCatalog catalog,
        HeroCosmeticsSnapshot cosmetics,
        IReadOnlyList<CosmeticDefId> masteryUnlocks)
    {
        ArgumentNullException.ThrowIfNull(summary);
        ArgumentNullException.ThrowIfNull(catalog);
        ArgumentNullException.ThrowIfNull(cosmetics);
        ArgumentNullException.ThrowIfNull(masteryUnlocks);
        _summary = summary;
        _catalog = catalog;
        Cosmetics = cosmetics;
        MasteryUnlocks = masteryUnlocks;
    }

    /// <summary>Takes the Hero cosmetics the commander now wears.</summary>
    public void Dress(HeroCosmeticsSnapshot cosmetics)
    {
        ArgumentNullException.ThrowIfNull(cosmetics);
        Cosmetics = cosmetics;
    }

    private static InvalidOperationException NotSummarised() => new("The run end hasn't been given a summary yet.");
}
