using System.Globalization;
using AstralBreach.Application.Ports;
using AstralBreach.Application.Services;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Tests.RunCharacterization;

/// <summary>
/// Issues every command of a characterized run and records, for each, its result and what it changed in the run's
/// state. The run is saved after every command, refused ones included, so a refusal that still touched the run shows;
/// each save is then resumed and saved again, which must give the same file.
/// </summary>
internal sealed class RunRecorder
{
    private readonly IContentCatalog _catalog;
    private readonly BattleFactory _battleFactory;
    private readonly IRunRepository _repository;
    private readonly string _savePath;
    private readonly List<string> _lines;
    private IReadOnlyDictionary<string, string> _saved = new Dictionary<string, string>();
    private IReadOnlyDictionary<string, string> _state = new Dictionary<string, string>();

    public RunRecorder(RunSession session, IContentCatalog catalog, IRunRepository repository, string savePath, List<string> lines)
    {
        Session = session;
        _catalog = catalog;
        _battleFactory = new BattleFactory(catalog);
        _repository = repository;
        _savePath = savePath;
        _lines = lines;
    }

    public RunSession Session { get; }

    public int Commands { get; private set; }

    /// <summary>Records the state the run starts in, in full.</summary>
    public void Start()
    {
        _lines.Add("0000 start");
        Capture();
    }

    public RunOperationResult Do(FormattableString command, Func<RunSession, RunOperationResult> action)
    {
        ArgumentNullException.ThrowIfNull(command);
        ArgumentNullException.ThrowIfNull(action);
        RunOperationResult result = action(Session);
        Session.Save();
        Commands++;
        _lines.Add(string.Create(CultureInfo.InvariantCulture, $"{Commands:D4} {command.ToString(CultureInfo.InvariantCulture)} -> {result.Error}"));
        Capture();
        return result;
    }

    /// <summary>Issues a command the run must refuse with <paramref name="expected"/>; recorded like any other.</summary>
    public void Refused(FormattableString command, RunOperationError expected, Func<RunSession, RunOperationResult> action)
    {
        RunOperationResult result = Do(command, action);
        if (result.Error != expected)
        {
            _lines.Add(string.Create(CultureInfo.InvariantCulture, $"      !! expected {expected}"));
        }
    }

    public void Note(string text) => _lines.Add("      " + text);

    private void Capture()
    {
        var state = new SortedDictionary<string, string>(StringComparer.Ordinal);
        if (File.Exists(_savePath))
        {
            string saved = File.ReadAllText(_savePath);
            _saved = SaveFileState.Read(saved);
            CheckResumes(saved);
        }
        else
        {
            SnapshotState.AddEnded(state, Session.GetSnapshot());
        }

        foreach ((string key, string value) in _saved)
        {
            state[key] = value;
        }

        SnapshotState.AddOutsideSave(state, Session);
        _lines.AddRange(StateChanges.Between(_state, state));
        _state = state;
    }

    private void CheckResumes(string saved)
    {
        SaveLoadResult<RunSession> resumed = SavedRunResumer.Resume(_catalog, _battleFactory, _repository, TestHelpers.NewPlayer(_catalog));
        if (!resumed.IsLoaded)
        {
            Note($"!! save does not resume: {resumed.Status} {resumed.Diagnostic}");
            return;
        }

        resumed.Value!.Save();
        if (File.ReadAllText(_savePath) != saved)
        {
            Note("!! the resumed run saves differently");
        }
    }
}
