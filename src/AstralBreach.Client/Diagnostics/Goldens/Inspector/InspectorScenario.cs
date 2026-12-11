using AstralBreach.Application.Ports;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Diagnostics.Goldens.HandCard;
using AstralBreach.Client.Diagnostics.Goldens.Widgets;

namespace AstralBreach.Client.Diagnostics.Goldens.Inspector;

/// <summary>
/// The inspector's scenario: built and cleared in its dock, then shown every unit and card, with a click on each kind
/// of keyword badge, and cleared again.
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

    public IEnumerable<GoldenCue> Play() => WidgetCues.InTurn(Built, Units, Cards, Cleared);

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
        var seenLabels = new HashSet<string>(StringComparer.Ordinal);
        foreach ((string label, CardSnapshot card) in new HandCardKinds(_catalog).All())
        {
            seenLabels.Add(label);
            _dock.Inspector.ShowCard(card);
            _lastCard = card;
            yield return GoldenCue.Checkpoint($"card: {label}");
            foreach (GoldenCue cue in InspectorCardClicks.For(label).SelectMany(badge => _clicks.Badge(badge, label)))
            {
                yield return cue;
            }
        }

        string[] unmatched = [.. InspectorCardClicks.ExpectedLabels.Where(label => !seenLabels.Contains(label))];
        if (unmatched.Length > 0)
        {
            throw new InvalidOperationException(
                $"InspectorCardClicks names card labels never shown by the scenario: {string.Join(", ", unmatched)}.");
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
}
