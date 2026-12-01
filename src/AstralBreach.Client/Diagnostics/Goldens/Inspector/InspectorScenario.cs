using AstralBreach.Application.Ports;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Diagnostics.Goldens.HandCard;
using AstralBreach.Client.Diagnostics.Goldens.Widgets;

namespace AstralBreach.Client.Diagnostics.Goldens.Inspector;

/// <summary>
/// The inspector's scenario: built and cleared in its dock, then shown every unit and card, with a click on each kind
/// of keyword badge, cleared again, and last, fresh inspectors given their owner's calls before they join the dock.
/// </summary>
internal sealed class InspectorScenario
{
    private readonly InspectorDock _dock;
    private readonly InspectorClicks _clicks;
    private readonly IContentCatalog _catalog;
    private InspectedUnit? _lastUnit;
    private CardSnapshot? _lastCard;

    public InspectorScenario(InspectorDock dock, InspectorClicks clicks, IContentCatalog catalog)
    {
        _dock = dock;
        _clicks = clicks;
        _catalog = catalog;
    }

    public IEnumerable<GoldenCue> Play() => WidgetCues.InTurn(Built, Units, Cards, Cleared, Replaced);

    private IEnumerable<GoldenCue> Built()
    {
        yield return GoldenCue.Checkpoint("built in the dock and cleared, its catalog bound");
        foreach (GoldenCue cue in _clicks.Dossier("cleared"))
        {
            yield return cue;
        }
    }

    private IEnumerable<GoldenCue> Units()
    {
        IReadOnlyList<InspectedUnit> real = [.. new InspectorBattles(_catalog).All()];
        foreach (InspectedUnit unit in real.Concat(new InspectorSynthesized(real).All()))
        {
            _dock.Inspector.ShowUnit(unit.Unit, unit.Definition);
            _lastUnit = unit;
            yield return GoldenCue.Checkpoint(unit.Label);
            foreach (GoldenCue cue in unit.Clicks.SelectMany(badge => _clicks.Badge(badge, unit.Label)))
            {
                yield return cue;
            }
        }

        // The same unit again changes nothing.
        _dock.Inspector.ShowUnit(_lastUnit!.Unit, _lastUnit.Definition);
        yield return GoldenCue.Checkpoint("the last unit shown again");
        foreach (GoldenCue cue in _clicks.Dossier("a unit shown"))
        {
            yield return cue;
        }
    }

    private IEnumerable<GoldenCue> Cards()
    {
        foreach ((string label, CardSnapshot card) in new HandCardKinds(_catalog).All())
        {
            _dock.Inspector.ShowCard(card);
            _lastCard = card;
            yield return GoldenCue.Checkpoint($"card: {label}");
            foreach (GoldenCue cue in InspectorCardClicks.For(label).SelectMany(badge => _clicks.Badge(badge, label)))
            {
                yield return cue;
            }
        }

        // The same card again changes nothing.
        _dock.Inspector.ShowCard(_lastCard!);
        yield return GoldenCue.Checkpoint("the last card shown again");
    }

    private IEnumerable<GoldenCue> Cleared()
    {
        _dock.Inspector.Clear();
        yield return GoldenCue.Checkpoint("cleared after a card");
        _dock.Inspector.Clear();
        yield return GoldenCue.Checkpoint("cleared again, unchanged");
    }

    // What a fresh inspector shows once it joins the dock, given its owner's calls before it does.
    private IEnumerable<GoldenCue> Replaced()
    {
        InspectedUnit unit = _lastUnit!;
        CardSnapshot card = _lastCard!;
        _dock.Replace(fresh => fresh.ShowUnit(unit.Unit, unit.Definition));
        yield return GoldenCue.Checkpoint("a fresh inspector shown a unit before it joined the dock");
        _dock.Replace(fresh => fresh.ShowCard(card));
        yield return GoldenCue.Checkpoint("a fresh inspector shown a card before it joined the dock");
        _dock.Replace(fresh =>
        {
            fresh.ShowUnit(unit.Unit, unit.Definition);
            fresh.ShowCard(card);
        });
        yield return GoldenCue.Checkpoint("a fresh inspector shown a unit, then a card, before it joined the dock");
        _dock.Replace(fresh =>
        {
            fresh.ShowCard(card);
            fresh.ShowUnit(unit.Unit, unit.Definition);
        });
        yield return GoldenCue.Checkpoint("a fresh inspector shown a card, then a unit, before it joined the dock");
        _dock.Replace(fresh =>
        {
            fresh.ShowCard(card);
            fresh.Clear();
        });
        yield return GoldenCue.Checkpoint("a fresh inspector shown a card, then cleared, before it joined the dock");
        _dock.Replace(_ => { });
        yield return GoldenCue.Checkpoint("a fresh inspector shown nothing before it joined the dock");
    }
}
