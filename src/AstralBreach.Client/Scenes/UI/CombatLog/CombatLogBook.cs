using AstralBreach.Application.Ports;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Events;

namespace AstralBreach.Client.Scenes.UI.CombatLog;

/// <summary>
/// Everything the log holds for a battle: its latest lines, the units it can name, the recent blows to the commander
/// and the blow that killed it.
/// </summary>
internal sealed class CombatLogBook
{
    private const int MaxEntries = 240;
    private const int MaxCommanderEvents = 12;

    private readonly CombatLogFormatters _formatters = new();
    private readonly List<CombatLogEntry> _entries = [];
    private readonly List<string> _commanderEvents = [];

    private CombatLogRoster? _roster;

    /// <summary>The blow that killed the commander this battle, in plain words, or null while the commander lives.</summary>
    public string? KillingBlowSummary { get; private set; }

    /// <summary>The latest blows to the commander, oldest first, in plain words.</summary>
    public IReadOnlyList<string> RecentCommanderEvents => _commanderEvents;

    /// <summary>How many lines the book has taken in all, counting those it has since let go.</summary>
    public int LinesLogged { get; private set; }

    /// <summary>Starts the log of a battle: forgets the last one and opens on the battle's first wave.</summary>
    public void Reset(IContentCatalog catalog, BattleSnapshot initialSnapshot)
    {
        _roster = new CombatLogRoster(catalog);
        _entries.Clear();
        _commanderEvents.Clear();
        KillingBlowSummary = null;
        _roster.Index(initialSnapshot);
        Append(new CombatLogEntry(
            CombatLogMarkup.BattleEngaged(initialSnapshot.Forecast.CurrentWave, initialSnapshot.Forecast.TotalWaves),
            IsCommanderFocus: true,
            CombatLogCategory.System));
    }

    /// <summary>Logs <paramref name="events"/> in order, naming units as <paramref name="currentSnapshot"/> shows them.</summary>
    /// <exception cref="InvalidOperationException">The log has not been reset for a battle.</exception>
    public void Record(BattleSnapshot currentSnapshot, IReadOnlyList<IDomainEvent> events)
    {
        CombatLogRoster roster = _roster ?? throw new InvalidOperationException("The combat log has not been reset for a battle.");
        roster.Index(currentSnapshot);
        foreach (IDomainEvent ev in events)
        {
            Take(_formatters.Format(ev, roster), roster);
        }
    }

    /// <summary>What the log shows under <paramref name="filter"/> and <paramref name="searchQuery"/>.</summary>
    public CombatLogDisplay Display(CombatLogFilter filter, string searchQuery)
    {
        ArgumentNullException.ThrowIfNull(searchQuery);
        string trimmed = searchQuery.Trim();
        bool filtered = filter != CombatLogFilter.All || trimmed.Length > 0;
        List<string> visibleLines = _entries
            .Where(entry => MatchesFilter(entry, filter) && MatchesSearch(entry, trimmed))
            .Select(entry => entry.BbLine)
            .ToList();
        string text = visibleLines.Count > 0 ? string.Join("\n", visibleLines) : CombatLogMarkup.NothingMatching(filter, trimmed);
        string count = filtered ? $"{visibleLines.Count}/{_entries.Count}" : $"{_entries.Count}";
        return new CombatLogDisplay(text, count);
    }

    private static bool MatchesFilter(CombatLogEntry entry, CombatLogFilter filter) => filter switch
    {
        CombatLogFilter.All => true,
        CombatLogFilter.Cast => entry.Category == CombatLogCategory.Cast,
        CombatLogFilter.Heal => entry.Category == CombatLogCategory.Heal,
        CombatLogFilter.Damage => entry.Category == CombatLogCategory.Damage,
        CombatLogFilter.Commander => entry.IsCommanderFocus,
        _ => throw new ArgumentOutOfRangeException(nameof(filter), filter, "Unknown combat log filter."),
    };

    private static bool MatchesSearch(CombatLogEntry entry, string trimmedQuery) =>
        trimmedQuery.Length == 0
        || CombatLogMarkup.StripBbCode(entry.BbLine).Contains(trimmedQuery, StringComparison.OrdinalIgnoreCase);

    private void Take(LoggedEvent logged, CombatLogRoster roster)
    {
        if (logged.Sighting is { } sighting)
        {
            roster.Sight(sighting);
        }

        if (logged.KillingBlow is not null)
        {
            KillingBlowSummary = logged.KillingBlow.ReplacesEarlier
                ? logged.KillingBlow.Summary
                : KillingBlowSummary ?? logged.KillingBlow.Summary;
        }

        if (logged.Entry is not null)
        {
            Append(logged.Entry);
        }

        if (logged.CommanderSummary is not null)
        {
            Remember(logged.CommanderSummary);
        }
    }

    private void Append(CombatLogEntry entry)
    {
        _entries.Add(entry);
        LinesLogged++;
        if (_entries.Count > MaxEntries)
        {
            _entries.RemoveAt(0);
        }
    }

    private void Remember(string commanderSummary)
    {
        _commanderEvents.Add(commanderSummary);
        if (_commanderEvents.Count > MaxCommanderEvents)
        {
            _commanderEvents.RemoveAt(0);
        }
    }
}
