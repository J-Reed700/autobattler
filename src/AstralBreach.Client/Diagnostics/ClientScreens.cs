using AstralBreach.Client.Scenes.UI;
using Godot;

namespace AstralBreach.Client.Diagnostics;

/// <summary>
/// Finds the client's screens under GameApp by their public types, so the smoke driver does not depend on
/// node names or on how the tree is nested. A refactor that renames or splits a screen breaks this class at
/// compile time, which is the intended early warning.
/// </summary>
public sealed class ClientScreens
{
    private readonly IReadOnlyList<(PrimaryScreen Kind, Control View)> _primaryScreens;

    public ClientScreens(Node host)
    {
        ArgumentNullException.ThrowIfNull(host);
        Title = FindSingle<TitleScreen>(host);
        ActMap = FindSingle<ActMapScreen>(host);
        Battle = FindSingle<BattleScreen>(host);
        ForgeCamp = FindSingle<ForgeCampView>(host);
        VoidMarket = FindSingle<VoidMarketView>(host);
        AnomalyShrine = FindSingle<AnomalyShrineView>(host);
        ReliquaryVault = FindSingle<ReliquaryVaultView>(host);
        ArmoryRelay = FindSingle<ArmoryRelayView>(host);
        ActTransition = FindSingle<ActTransitionScreen>(host);
        RunEnd = FindSingle<RunEndScreen>(host);
        Leaderboard = FindSingle<LeaderboardOverlay>(host);
        DeckViewer = FindSingle<DeckViewerOverlay>(host);
        Glossary = FindSingle<GlossaryStackOverlay>(host);

        _primaryScreens =
        [
            (PrimaryScreen.Title, Title),
            (PrimaryScreen.ActMap, ActMap),
            (PrimaryScreen.Battle, Battle),
            (PrimaryScreen.ForgeCamp, ForgeCamp),
            (PrimaryScreen.VoidMarket, VoidMarket),
            (PrimaryScreen.AnomalyShrine, AnomalyShrine),
            (PrimaryScreen.ReliquaryVault, ReliquaryVault),
            (PrimaryScreen.ArmoryRelay, ArmoryRelay),
            (PrimaryScreen.ActTransition, ActTransition),
            (PrimaryScreen.RunEnd, RunEnd)
        ];
    }

    public TitleScreen Title { get; }
    public ActMapScreen ActMap { get; }
    public BattleScreen Battle { get; }
    public ForgeCampView ForgeCamp { get; }
    public VoidMarketView VoidMarket { get; }
    public AnomalyShrineView AnomalyShrine { get; }
    public ReliquaryVaultView ReliquaryVault { get; }
    public ArmoryRelayView ArmoryRelay { get; }
    public ActTransitionScreen ActTransition { get; }
    public RunEndScreen RunEnd { get; }
    public LeaderboardOverlay Leaderboard { get; }
    public DeckViewerOverlay DeckViewer { get; }
    public GlossaryStackOverlay Glossary { get; }

    /// <summary>
    /// The single visible primary screen. Throws when none or several are visible: GameApp swaps screens
    /// synchronously, so the driver should never observe either state.
    /// </summary>
    public PrimaryScreen Current
    {
        get
        {
            List<PrimaryScreen> visible = _primaryScreens.Where(s => s.View.Visible).Select(s => s.Kind).ToList();
            return visible.Count == 1
                ? visible[0]
                : throw new SmokeTestFailure(
                    $"expected exactly one visible primary screen, found [{string.Join(", ", visible)}]");
        }
    }

    private static T FindSingle<T>(Node root)
        where T : Node
    {
        var found = new List<T>();
        CollectDescendants(root, found);
        return found.Count == 1
            ? found[0]
            : throw new SmokeTestFailure($"expected exactly one {typeof(T).Name} under {root.Name}, found {found.Count}");
    }

    private static void CollectDescendants<T>(Node node, List<T> found)
        where T : Node
    {
        foreach (Node child in node.GetChildren())
        {
            if (child is T match)
            {
                found.Add(match);
            }

            CollectDescendants(child, found);
        }
    }
}
