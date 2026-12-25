using AstralBreach.Application.Ports;
using AstralBreach.Client.Diagnostics.Goldens.Rooms;
using AstralBreach.Client.Diagnostics.Goldens.Widgets;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using static AstralBreach.Client.Scenes.UI.CommanderBarkOverlay;

namespace AstralBreach.Client.Diagnostics.Goldens.Barks;

/// <summary>
/// The overlay's scenario: a commander's bark and a boss's taunt each watched frame by frame from ask to hide, the
/// commander's cooldown, every bark of every commander and every boss's taunt, the asks the overlay refuses, a reset
/// for the next battle, and last a fresh overlay asked for a bark before it joins the screen.
/// </summary>
internal sealed class BarkScenario
{
    // Every commander's and boss's table holds three lines, so three asks show each line once.
    private const int LinesPerTable = 3;

    private readonly BarkStage _stage;
    private readonly BarkWatch _watch;
    private readonly RoomPointer _pointer;
    private readonly IContentCatalog _catalog;
    private readonly CommanderDefinition _vaelis;
    private readonly UnitDefinition _sovereign;

    public BarkScenario(BarkStage stage, BarkWatch watch, RoomPointer pointer, IContentCatalog catalog)
    {
        _stage = stage;
        _watch = watch;
        _pointer = pointer;
        _catalog = catalog;
        _vaelis = catalog.GetCommander(new CommanderDefId("vaelis"));
        _sovereign = catalog.GetUnit(new UnitDefId("boss_scrapyard_sovereign"));
    }

    public IEnumerable<GoldenCue> Play() => WidgetCues.InTurn(
        Built, CommanderTiming, Cooldown, BossTiming, CommanderLines, BossLines, Speakers, Refusals, Reset, Replaced);

    private static IEnumerable<GoldenCue> Built()
    {
        yield return GoldenCue.Checkpoint("built in the battle screen: both slots hidden");
    }

    // The slide in ends 0.24 s after the ask, 14.4 frames; the fade starts at 2.8 s, 168 frames; the bark hides at 3.2 s,
    // 192 frames.
    private IEnumerable<GoldenCue> CommanderTiming()
    {
        AskNow(_vaelis, BarkTrigger.BattleStart);
        foreach (GoldenCue cue in BarkFrames.Each(0, 15, frame => frame switch
        {
            1 => "Vaelis's battle-start bark, a frame in: sliding in",
            15 => "Vaelis's bark slid in, holding",
            _ => null,
        }))
        {
            yield return cue;
        }

        // The pointer moves onto the bark as the click is asked for, so it is asked for once the bark holds still.
        foreach (GoldenCue cue in _pointer.ClickAt(_stage.BarkCentre(BarkStage.CommanderSlot)))
        {
            yield return cue;
        }

        yield return GoldenCue.Checkpoint("Vaelis's bark clicked: the click passed through it");
        yield return GoldenCue.Wait(149);
        foreach (GoldenCue cue in BarkFrames.Each(166, 194, frame => frame switch
        {
            180 => "Vaelis's bark fading",
            194 => "Vaelis's bark hidden",
            _ => null,
        }))
        {
            yield return cue;
        }
    }

    // 194 frames after Vaelis's forced bark; its cooldown lasts 6 s, 360 frames.
    private IEnumerable<GoldenCue> Cooldown()
    {
        Ask(_vaelis, BarkTrigger.BigHit);
        yield return GoldenCue.Checkpoint("a big hit 194 frames after Vaelis's bark: it cools down, no bark");
        yield return GoldenCue.Wait(159);
        Ask(_vaelis, BarkTrigger.BigHit);
        yield return GoldenCue.Checkpoint("a big hit 354 frames after: still cooling down, no bark");
        yield return GoldenCue.Wait(10);
        Ask(_vaelis, BarkTrigger.BigHit);
        yield return GoldenCue.Checkpoint("a big hit 365 frames after: cooled down, Vaelis barks");
        AskNow(_vaelis, BarkTrigger.Victory);
        yield return GoldenCue.Checkpoint("a forced victory bark a frame later, in the new cooldown: Vaelis barks");
    }

    // The taunt waits 0.45 s, 27 frames, then slides in; it fades from 195 frames after the ask and hides at 219.
    private IEnumerable<GoldenCue> BossTiming()
    {
        Taunt(_sovereign.Id, _sovereign.Name, 0.45f);
        foreach (GoldenCue cue in BarkFrames.Each(0, 44, frame => frame switch
        {
            1 => "the Scrapyard Sovereign's entrance taunt, a frame into its delay: hidden",
            27 => "the taunt at the end of its delay",
            30 => "the taunt sliding in",
            44 => "the taunt slid in, holding",
            _ => null,
        }))
        {
            yield return cue;
        }

        yield return GoldenCue.Wait(146);
        foreach (GoldenCue cue in BarkFrames.Each(190, 222, frame => frame switch
        {
            207 => "the taunt fading",
            222 => "the taunt hidden",
            _ => null,
        }))
        {
            yield return cue;
        }
    }

    private IEnumerable<GoldenCue> CommanderLines()
    {
        foreach (CommanderDefinition commander in _catalog.Commanders.Values.OrderBy(c => c.Id.Value, StringComparer.Ordinal))
        {
            foreach (BarkTrigger trigger in Enum.GetValues<BarkTrigger>())
            {
                for (int ask = 1; ask <= LinesPerTable; ask++)
                {
                    AskNow(commander, trigger);
                    yield return GoldenCue.Checkpoint($"{commander.Id} {trigger} bark, forced, {ask} of {LinesPerTable}");
                }
            }
        }
    }

    // BattleScreen's two asks, as a battle opens and as a boss arrives mid-battle, then one with no delay: every boss,
    // those the overlay has no lines for falling back on its shared taunts.
    private IEnumerable<GoldenCue> BossLines()
    {
        (float Delay, string When)[] asks = [(0.45f, "as its battle opens"), (0.25f, "as it arrives"), (0.0f, "with no delay")];
        IEnumerable<UnitDefinition> bosses = _catalog.Units.Values
            .Where(unit => unit.Profile.UnitClass == UnitClass.Boss)
            .OrderBy(unit => unit.Id.Value, StringComparer.Ordinal);
        foreach (UnitDefinition boss in bosses)
        {
            foreach ((float delay, string when) in asks)
            {
                Taunt(boss.Id, boss.Name, delay);
                yield return GoldenCue.Checkpoint($"{boss.Id}'s entrance taunt {when}");
            }
        }
    }

    // Synthesized: BattleScreen always names a boss by its definition's name, and content ids are lower case.
    private IEnumerable<GoldenCue> Speakers()
    {
        Taunt(new UnitDefId("boss_void_harvester"), "  Void Harvester  ", 0.0f);
        yield return GoldenCue.Checkpoint("synthesized: a taunt with a padded name: trimmed");
        Taunt(new UnitDefId("BOSS_APEX_LEVIATHAN"), "Apex Leviathan", 0.0f);
        yield return GoldenCue.Checkpoint("synthesized: a taunt for a boss id in upper case: its lines found");
        AskNow(new UnitDefId("Commander_Vaelis"), _vaelis.FactionTag, BarkTrigger.Victory);
        yield return GoldenCue.Checkpoint("synthesized: a forced bark for a commander id in mixed case: its lines found");
    }

    // Synthesized: BattleScreen names every boss and passes every commander's faction, so these are broken content.
    private IEnumerable<GoldenCue> Refusals()
    {
        _watch.Refused<ArgumentException>(_stage.Overlay, overlay => overlay.ShowBossEntranceTaunt(_sovereign.Id, "   ", 0.0f, PromotionStage.Base));
        yield return GoldenCue.Checkpoint("synthesized: a taunt with a blank name: refused");
        _watch.Refused<ArgumentOutOfRangeException>(_stage.Overlay, overlay => overlay.BarkNow(_vaelis.UnitDefId, (FactionTag)99, BarkTrigger.Victory));
        yield return GoldenCue.Checkpoint("synthesized: a forced bark with an undefined faction tag: refused");
        _watch.Refused<KeyNotFoundException>(
            _stage.Overlay,
            overlay => overlay.BarkNow(new UnitDefId("commander_unknown"), _vaelis.FactionTag, BarkTrigger.BattleStart));
        yield return GoldenCue.Checkpoint("synthesized: a forced bark for a commander the overlay has no lines for: refused");
    }

    private IEnumerable<GoldenCue> Reset()
    {
        AskNow(_vaelis, BarkTrigger.BattleStart);
        Taunt(_sovereign.Id, _sovereign.Name, 0.0f);
        yield return GoldenCue.Wait(29);
        yield return GoldenCue.Checkpoint("both barks holding");
        _stage.Overlay.ResetForBattle();
        yield return GoldenCue.Checkpoint("reset for the next battle: both slots hidden");
        Ask(_vaelis, BarkTrigger.BigHit);
        yield return GoldenCue.Checkpoint("a big hit after the reset: no cooldown, Vaelis barks");
        Taunt(_sovereign.Id, _sovereign.Name, 0.45f);
        yield return GoldenCue.Wait(10);
        _stage.Overlay.ResetForBattle();
        yield return GoldenCue.Wait(30);
        yield return GoldenCue.Checkpoint("a taunt reset during its delay: it never shows");
    }

    private IEnumerable<GoldenCue> Replaced()
    {
        _stage.Replace(fresh => _watch.Call(
            fresh,
            overlay => overlay.BarkNow(_vaelis.UnitDefId, _vaelis.FactionTag, BarkTrigger.BattleStart)));
        yield return GoldenCue.Checkpoint("synthesized: a fresh overlay asked for a bark before it joined the screen: it fills the screen");
        Taunt(_sovereign.Id, _sovereign.Name, 0.0f);
        yield return GoldenCue.Wait(19);
        yield return GoldenCue.Checkpoint("synthesized: its boss taunt holding, on the screen's right");
    }

    private void Ask(CommanderDefinition commander, BarkTrigger trigger) => _watch.Call(
        _stage.Overlay,
        overlay => overlay.TryBark(commander.UnitDefId, commander.FactionTag, trigger));

    private void AskNow(CommanderDefinition commander, BarkTrigger trigger) => _watch.Call(
        _stage.Overlay,
        overlay => overlay.BarkNow(commander.UnitDefId, commander.FactionTag, trigger));

    // A bark now for the commander with the id <commanderId>.
    private void AskNow(UnitDefId commanderId, FactionTag factionTag, BarkTrigger trigger) => _watch.Call(
        _stage.Overlay,
        overlay => overlay.BarkNow(commanderId, factionTag, trigger));

    private void Taunt(UnitDefId bossId, string name, float delaySeconds) => _watch.Call(
        _stage.Overlay,
        overlay => overlay.ShowBossEntranceTaunt(bossId, name, delaySeconds, PromotionStage.Base));
}
