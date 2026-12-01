using AstralBreach.Application.Ports;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.Inspector;
using AstralBreach.Domain.Content;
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

    private (UnitSnapshot Unit, UnitDefinition Def)? _pendingUnit;
    private CardSnapshot? _pendingCard;

    /// <summary>Builds the dossier's frame, then shows whatever was asked for before it joined the tree.</summary>
    public override void _Ready()
    {
        _frame ??= new DossierFrame(this);
        MouseFilter = MouseFilterEnum.Pass;
        CustomMinimumSize = new Vector2(PanelMinWidth, 0.0f);

        if (_pendingUnit.HasValue)
        {
            ShowUnit(_pendingUnit.Value.Unit, _pendingUnit.Value.Def);
        }
        else if (_pendingCard is not null)
        {
            ShowCard(_pendingCard);
        }
        else
        {
            Clear();
        }
    }

    /// <summary>Binds the catalog the dossier looks a unit's augments, a card's deployed unit and their gear up in.</summary>
    public void BindCatalog(IContentCatalog? catalog)
    {
        _catalog = catalog;
    }

    /// <summary>Shows the dossier of <paramref name="unit"/>, whose definition is <paramref name="def"/>.</summary>
    public void ShowUnit(UnitSnapshot unit, UnitDefinition def)
    {
        ArgumentNullException.ThrowIfNull(unit);
        ArgumentNullException.ThrowIfNull(def);

        _pendingUnit = (unit, def);
        _pendingCard = null;

        if (_frame is null)
        {
            return;
        }

        UnitDossierModel dossier = UnitDossierMapper.Map(unit, def, _catalog);
        _frame.Reset(dossier.Header.Accent);
        UnitDossierView.Show(_frame.Content, dossier);
    }

    /// <summary>Shows the dossier of <paramref name="card"/>.</summary>
    public void ShowCard(CardSnapshot card)
    {
        ArgumentNullException.ThrowIfNull(card);

        _pendingCard = card;
        _pendingUnit = null;

        if (_frame is null)
        {
            return;
        }

        CardDossierModel dossier = CardDossierMapper.Map(card, _catalog);
        _frame.Reset(dossier.Header.Accent);
        CardDossierView.Show(_frame.Content, dossier);
    }

    /// <summary>Shows the empty dossier, which asks the player to hover a unit or a card.</summary>
    public void Clear()
    {
        _pendingUnit = null;
        _pendingCard = null;

        if (_frame is null)
        {
            return;
        }

        _frame.Reset(AstralPalette.HairlineStrong);
        DossierPlaceholder.Show(_frame.Content);
    }
}
