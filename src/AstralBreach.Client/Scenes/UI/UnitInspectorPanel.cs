using AstralBreach.Application.Ports;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.Inspector;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.UI;

/// <summary>
/// Matte obsidian side dossier displaying a hovered unit's combat telemetry
/// or a hovered card with clickable Keyword Glossary micro-tags.
/// </summary>
public partial class UnitInspectorPanel : PanelContainer
{
    private const float PanelMinWidth = 296.0f;

    private DossierFrame? _frame;
    private IContentCatalog? _catalog;
    private CommanderCosmeticLook _commanderCosmetics = CommanderCosmeticLook.Empty;
    private (UnitSnapshot Unit, UnitDefinition Def)? _shownUnit;

    private readonly ArtLibrary _art;

    public UnitInspectorPanel(ArtLibrary art)
    {
        ArgumentNullException.ThrowIfNull(art);
        _art = art;
    }

    /// <summary>Builds the dossier's frame and shows the empty dossier.</summary>
    public override void _Ready()
    {
        _frame = new DossierFrame(this);
        MouseFilter = MouseFilterEnum.Pass;
        CustomMinimumSize = new Vector2(PanelMinWidth, 0.0f);
        Clear();
    }

    /// <summary>
    /// Binds the catalog the dossier looks a unit's augments, a card's deployed unit and their gear up in. The dossier
    /// shows a unit or a card only once one is bound.
    /// </summary>
    public void BindCatalog(IContentCatalog catalog)
    {
        ArgumentNullException.ThrowIfNull(catalog);
        _catalog = catalog;
    }

    /// <summary>Sets the equipped cosmetics shown when inspecting the player's Commander.</summary>
    public void SetCommanderCosmetics(CommanderCosmeticLook cosmetics)
    {
        ArgumentNullException.ThrowIfNull(cosmetics);
        _commanderCosmetics = cosmetics;
        if (_shownUnit is { Unit: { Faction: Faction.Player, Profile.UnitClass: UnitClass.Commander } unit, Def: var def }
            && _frame is not null
            && _catalog is not null)
        {
            ShowUnit(unit, def);
        }
    }

    /// <summary>Shows the dossier of <paramref name="unit"/>, whose definition is <paramref name="def"/>.</summary>
    /// <exception cref="InvalidOperationException">The inspector has not joined the tree, or has no catalog bound.</exception>
    public void ShowUnit(UnitSnapshot unit, UnitDefinition def)
    {
        ArgumentNullException.ThrowIfNull(unit);
        ArgumentNullException.ThrowIfNull(def);

        DossierFrame frame = Frame();
        _shownUnit = (unit, def);
        UnitDossierModel dossier = UnitDossierMapper.Map(unit, def, BoundCatalog(), _commanderCosmetics);
        frame.Reset(dossier.Header.Accent);
        UnitDossierView.Show(_art, frame.Content, dossier);
    }

    /// <summary>Shows the dossier of <paramref name="card"/>.</summary>
    /// <exception cref="InvalidOperationException">The inspector has not joined the tree, or has no catalog bound.</exception>
    public void ShowCard(CardSnapshot card)
    {
        ArgumentNullException.ThrowIfNull(card);

        DossierFrame frame = Frame();
        _shownUnit = null;
        CardDossierModel dossier = CardDossierMapper.Map(card, BoundCatalog());
        frame.Reset(dossier.Header.Accent);
        CardDossierView.Show(_art, frame.Content, dossier);
    }

    /// <summary>Shows the empty dossier, which asks the player to hover a unit or a card.</summary>
    /// <exception cref="InvalidOperationException">The inspector has not joined the tree.</exception>
    public void Clear()
    {
        DossierFrame frame = Frame();
        _shownUnit = null;
        frame.Reset(AstralPalette.HairlineStrong);
        DossierPlaceholder.Show(frame.Content);
    }

    private DossierFrame Frame() =>
        _frame ?? throw new InvalidOperationException("The inspector shows a dossier only once it has joined the tree.");

    private IContentCatalog BoundCatalog() =>
        _catalog ?? throw new InvalidOperationException("The inspector shows a unit or a card only once BindCatalog has bound a catalog.");
}
