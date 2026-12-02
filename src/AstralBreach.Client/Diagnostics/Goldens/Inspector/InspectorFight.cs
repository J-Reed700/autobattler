using AstralBreach.Application.Commands;
using AstralBreach.Application.Ports;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Diagnostics.Goldens.Widgets;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Diagnostics.Goldens.Inspector;

/// <summary>
/// One of the inspector golden's seeded battles: the plays it makes, the clash it runs, and the units it hands the
/// inspector, each read from the battle's snapshot with its definition, as BattleScreen reads them.
/// </summary>
internal sealed class InspectorFight
{
    // A clash pulse runs about a hundred ticks, so a pulse still running after this many has stalled.
    private const int MaximumPulseTicks = 2000;

    private readonly IContentCatalog _catalog;
    private readonly WidgetBattle _battle;

    public InspectorFight(IContentCatalog catalog, WidgetBattle battle)
    {
        _catalog = catalog;
        _battle = battle;
    }

    /// <summary>Plays the hand card <paramref name="cardId"/>: a unit on the first open deploy hex, an order untargeted.</summary>
    public void Play(string cardId) => _battle.Play(cardId);

    /// <summary>Plays the hand card <paramref name="cardId"/> on the hex where unit <paramref name="unitId"/> stands now.</summary>
    /// <exception cref="InvalidOperationException">The battle refused the play, so the scenario lost its way.</exception>
    public void PlayOn(string cardId, int unitId)
    {
        CardSnapshot card = _battle.Card(cardId);
        CommandResult result = _battle.Session.Execute(new PlayCardCommand(card.InstanceId, UnitOf(unitId).Position));
        if (!result.Succeeded)
        {
            throw new InvalidOperationException($"The battle refused to play {cardId} on unit {UnitOf(unitId).Profile.Name}: {result.Error}.");
        }
    }

    /// <summary>Starts the clash pulse and runs <paramref name="ticks"/> of its ticks, one at a time, as the screen does.</summary>
    public void Clash(int ticks)
    {
        _battle.Session.Execute(new StartClashPulseCommand());
        for (int tick = 0; tick < ticks; tick++)
        {
            _battle.Session.Execute(new AdvanceTicksCommand(1));
        }
    }

    /// <summary>Starts the clash pulse and runs it to its end.</summary>
    /// <exception cref="InvalidOperationException">The pulse never ended.</exception>
    public void ClashToTheEnd()
    {
        _battle.Session.Execute(new StartClashPulseCommand());
        for (int tick = 0; _battle.Snapshot.Flow is { Phase: BattlePhase.ClashPulse, Outcome: BattleOutcome.InProgress }; tick++)
        {
            if (tick == MaximumPulseTicks)
            {
                throw new InvalidOperationException("The clash pulse never ended.");
            }

            _battle.Session.Execute(new AdvanceTicksCommand(1));
        }
    }

    /// <summary>Unit <paramref name="unitId"/> as the battle's snapshot holds it now, with its definition.</summary>
    public InspectedUnit Unit(int unitId, string label, params string[] clicks)
    {
        UnitSnapshot unit = UnitOf(unitId);
        return new InspectedUnit(label, unit, _catalog.GetUnit(unit.Profile.DefId), clicks);
    }

    private UnitSnapshot UnitOf(int unitId) =>
        _battle.Snapshot.Battlefield.Units.SingleOrDefault(u => u.Id == new UnitId(unitId))
            ?? throw new InvalidOperationException($"The battle holds no unit {unitId}.");
}
