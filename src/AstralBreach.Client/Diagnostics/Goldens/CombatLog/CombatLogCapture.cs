using Godot;

namespace AstralBreach.Client.Diagnostics.Goldens.CombatLog;

/// <summary>
/// The log golden's state: the scene's node tree, then what the log tells BattleScreen, its killing blow and recent
/// commander events, and its text line by line, which the tree shows only as a hash once it is long.
/// </summary>
internal sealed class CombatLogCapture
{
    private const string KillingBlowKey = "killing blow summary";
    private const string CommanderEventsKey = "recent commander events";
    private const string LinesKey = "log text lines";

    private readonly NodeTreeDump _dump = new();
    private readonly Node _scene;
    private readonly CombatLogStage _stage;

    public CombatLogCapture(Node scene, CombatLogStage stage)
    {
        _scene = scene;
        _stage = stage;
    }

    public GoldenState Capture() => _dump.Capture(_scene).Append([KillingBlow(), CommanderEvents(), Lines()]);

    // Quoted as the dump quotes a short string, so an empty line or one with spaces at its end reads as it is.
    private static string Quoted(string text) =>
        "\"" + text.Replace("\\", "\\\\", StringComparison.Ordinal).Replace("\"", "\\\"", StringComparison.Ordinal) + "\"";

    private static string Listed(string key, IReadOnlyCollection<string> lines) =>
        $"{key}: {lines.Count}{string.Concat(lines.Select(line => "\n  " + line))}";

    private GoldenBlock KillingBlow() =>
        new(KillingBlowKey, $"{KillingBlowKey}: {(_stage.Log.KillingBlowSummary is { } summary ? Quoted(summary) : "none")}");

    private GoldenBlock CommanderEvents() =>
        new(CommanderEventsKey, Listed(CommanderEventsKey, _stage.Log.RecentCommanderEvents.Select(Quoted).ToList()));

    private GoldenBlock Lines() => new(LinesKey, Listed(LinesKey, _stage.Text.Text.Split('\n').Select(Quoted).ToList()));
}
