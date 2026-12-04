using AstralBreach.Application.Ports;
using AstralBreach.Application.Snapshots;

namespace AstralBreach.Client.Scenes.UI.ActTransition;

/// <summary>
/// What the act transition keeps whether or not its scene is built, so that a refresh before then shows once it is: what
/// the latest refresh shows, the catalog its boss trophy is drawn from, and the Hero cosmetics the player owns and wears.
/// </summary>
internal sealed class ActTransitionState
{
    private ActTransitionModel? _model;
    private IContentCatalog? _catalog;

    /// <summary>Whether the act transition has been refreshed yet.</summary>
    public bool Refreshed => _model is not null;

    /// <summary>What the latest refresh shows.</summary>
    /// <exception cref="InvalidOperationException">The act transition hasn't been refreshed yet.</exception>
    public ActTransitionModel Shown => _model ?? throw NotRefreshed();

    /// <summary>The catalog the latest refresh was given.</summary>
    /// <exception cref="InvalidOperationException">The act transition hasn't been refreshed yet.</exception>
    public IContentCatalog Catalog => _catalog ?? throw NotRefreshed();

    /// <summary>The Hero cosmetics the player owns and wears, as last given; none before then.</summary>
    public HeroCosmeticsSnapshot Cosmetics { get; private set; } = HeroCosmeticsSnapshot.Empty;

    /// <summary>Takes what a refresh shows, the catalog it was given and the Hero cosmetics it was given.</summary>
    public void Refresh(ActTransitionModel model, IContentCatalog catalog, HeroCosmeticsSnapshot cosmetics)
    {
        ArgumentNullException.ThrowIfNull(model);
        ArgumentNullException.ThrowIfNull(catalog);
        ArgumentNullException.ThrowIfNull(cosmetics);
        _model = model;
        _catalog = catalog;
        Cosmetics = cosmetics;
    }

    /// <summary>Takes the Hero cosmetics the commander now wears.</summary>
    public void Dress(HeroCosmeticsSnapshot cosmetics)
    {
        ArgumentNullException.ThrowIfNull(cosmetics);
        Cosmetics = cosmetics;
    }

    private static InvalidOperationException NotRefreshed() => new("The act transition hasn't been refreshed yet.");
}
