using AstralBreach.Application.Ports;
using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Diagnostics.Goldens.Rooms;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Diagnostics.Goldens.Title;

/// <summary>
/// GameApp's part in the title golden. It places the title as GameApp does (see <see cref="ScreenPlacement"/>), holds
/// the profile the game was launched with, shows the title as GameApp's ShowTitleScreen does, and answers the title's
/// events as GameApp does: a started or continued run hides the title, and a dressed commander refreshes the player's
/// progress on it.
/// </summary>
internal sealed class TitleStage
{
    private readonly TitleScreen _title;
    private readonly IContentCatalog _catalog;
    private readonly BattleFactory _battleFactory;
    private TitleProfile? _profile;

    /// <param name="scene">The golden scene, which the title is placed in.</param>
    /// <param name="title">The title screen, placed hidden until the golden launches the game.</param>
    /// <param name="catalog">The game's content, as GameApp loads it.</param>
    public TitleStage(Node scene, TitleScreen title, IContentCatalog catalog)
    {
        ArgumentNullException.ThrowIfNull(scene);
        ArgumentNullException.ThrowIfNull(title);
        ArgumentNullException.ThrowIfNull(catalog);
        _title = title;
        _catalog = catalog;
        _battleFactory = new BattleFactory(catalog);
        ScreenPlacement.Place(scene, title);
    }

    private TitleProfile Profile => _profile ?? throw new InvalidOperationException("The golden hasn't launched the game with a profile yet.");

    /// <summary>Launches the game with <paramref name="profile"/>'s data, which opens on the title as GameApp's start does.</summary>
    public void Launch(TitleProfile profile)
    {
        ArgumentNullException.ThrowIfNull(profile);
        _profile = profile;
        ShowTitle();
    }

    /// <summary>GameApp's ShowTitleScreen: the screens hidden, then the title configured from the profile and shown.</summary>
    public void ShowTitle() => Show(Profile.Meta.GetSnapshot());

    /// <summary>
    /// Shows the title as <see cref="ShowTitle"/> does, with progress the golden made from the profile's, by
    /// <paramref name="make"/>, for a state no quick run reaches.
    /// </summary>
    public void ShowMade(Func<MetaSnapshot, MetaSnapshot> make)
    {
        ArgumentNullException.ThrowIfNull(make);
        Show(make(Profile.Meta.GetSnapshot()));
    }

    /// <summary>GameApp's answer to EMBARK: a new run, saved in the profile's slot, whose first screen hides the title.</summary>
    public void StartRun(CommanderDefId commanderId, BattleModeKind mode, ulong seed, int breachDepth)
    {
        _ = RunSession.StartNewRun(new NewRunRequest(commanderId, mode, seed, breachDepth), _catalog, _battleFactory, Profile.Slot);
        HideScreens();
    }

    /// <summary>GameApp's answer to CONTINUE SAVED RUN: the saved run resumed, its screen hiding the title.</summary>
    /// <exception cref="InvalidOperationException">The save can't be resumed after the title's inspection found it could.</exception>
    public void ContinueRun()
    {
        SaveLoadResult<RunSession> resume = SavedRunResumer.Resume(_catalog, _battleFactory, Profile.Slot, Profile.Meta);
        if (!resume.IsLoaded)
        {
            // GameApp warns and stays on the title, which only a save changed since the title inspected it can make it
            // do; nothing changes a golden's save behind the title.
            throw new InvalidOperationException($"The golden's saved run could not be continued ({resume.Status}): {resume.Diagnostic}");
        }

        HideScreens();
    }

    /// <summary>GameApp's answer to the wardrobe: the commander dressed or undressed, and the title shown the progress made.</summary>
    public void Dress(CommanderDefId commanderId, CosmeticSlot slot, CosmeticDefId? cosmeticId)
    {
        CosmeticRequest.Apply(Profile.Meta, _catalog, commanderId, slot, cosmeticId);
        _title.RefreshMeta(Profile.Meta.GetSnapshot());
    }

    private void Show(MetaSnapshot meta)
    {
        HideScreens();
        _title.Configure(_catalog, HasLoadableSavedRun(), meta);
        _title.Visible = true;
    }

    // GameApp's HideAllPrimaryScreens, as far as the title is concerned.
    private void HideScreens()
    {
        GlossaryHub.CloseAll();
        _title.Visible = false;
    }

    // GameApp warns about an unusable save and offers no CONTINUE; a golden's save is never unusable, so one fails loudly.
    private bool HasLoadableSavedRun()
    {
        SaveLoadResult<ResumableRun> inspection = SavedRunResumer.Inspect(_catalog, _battleFactory, Profile.Slot);
        if (inspection.IsUnusable)
        {
            throw new InvalidOperationException($"The golden's saved run can't be continued ({inspection.Status}): {inspection.Diagnostic}");
        }

        return inspection.IsLoaded;
    }
}
