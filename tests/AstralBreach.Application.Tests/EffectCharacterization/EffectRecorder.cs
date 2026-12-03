using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Content.Promotions;
using AstralBreach.Domain.Deck;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;
using System.Text;
using static System.FormattableString;

namespace AstralBreach.Application.Tests.EffectCharacterization;

/// <summary>
/// Runs one effect execution and renders what it did: what it noted, the dispatched event stream in order, the
/// <see cref="StateHasher"/> hash, and every unit's full state. StateHasher leaves out unit stats, and stat
/// buffs publish no events, so the unit lines are what catch a changed buff.
/// </summary>
internal static class EffectRecorder
{
    // A spawn can use up a unit id without placing a unit, so ids may skip; this many misses in a row ends them.
    private const int UnitIdGapLimit = 16;

    public static EffectTrace Record(BattleAggregate battle, Action execute)
    {
        ArgumentNullException.ThrowIfNull(execute);
        return Record(battle, _ => execute());
    }

    /// <summary>Records an execution that notes what it reported, such as a card play's outcome.</summary>
    public static EffectTrace Record(BattleAggregate battle, Action<PlayNotes> execute)
    {
        ArgumentNullException.ThrowIfNull(battle);
        ArgumentNullException.ThrowIfNull(execute);
        var log = new EffectEventLog();
        battle.EventBus.RegisterListener(log);
        var notes = new PlayNotes();
        string outcome = Run(execute, notes);
        var text = new StringBuilder();
        foreach (string note in notes.All)
        {
            text.Append("note: ").AppendLine(note);
        }

        text.Append("outcome: ").AppendLine(outcome);
        battle.EventBus.Flush();
        IReadOnlyList<IDomainEvent> events = log.Events;
        foreach (IDomainEvent domainEvent in events)
        {
            text.Append("event: ").AppendLine(Invariant($"{domainEvent}"));
        }

        AppendBattle(text, battle);
        AppendUnits(text, battle);
        return new EffectTrace(events.Count, text.ToString());
    }

    private static string Run(Action<PlayNotes> execute, PlayNotes notes)
    {
        // A throwing effect is behavior too: record which exception, so a change in it shows in the golden. A
        // HarnessFaultException is not behavior, so it passes through and fails the test with its message.
        try
        {
            execute(notes);
            return "ok";
        }
        catch (InvalidOperationException ex)
        {
            return "throws " + ex.GetType().Name;
        }
        catch (ArgumentException ex)
        {
            return "throws " + ex.GetType().Name;
        }
    }

    private static void AppendBattle(StringBuilder text, BattleAggregate battle)
    {
        text.AppendLine(Invariant(
            $"battle: hash={StateHasher.ComputeHash(battle):x16} tick={battle.CurrentTick} phase={battle.Phase} outcome={battle.Outcome} energy={battle.Energy:R}/{battle.MaxEnergy} banked={battle.BankedEnergyForNextPhase} stars={battle.Stars} polarity={battle.Polarity} conduit={battle.Conduit}"));
        text.AppendLine(Invariant($"deck: hand=[{Pile(battle.Deck.Hand)}] draw=[{Pile(battle.Deck.DrawPile)}] discard=[{Pile(battle.Deck.DiscardPile)}]"));
        text.AppendLine(Invariant($"  piles: deployed=[{Pile(battle.Deck.DeployedPile)}] exhausted=[{Pile(battle.Deck.ExhaustedPile)}] fractured=[{Pile(battle.Deck.FracturedPile)}]"));
        text.AppendLine(Invariant($"traits: [{string.Join(" ", battle.SynergiesOf(Faction.Player).Active.Select(t => $"{t.Trait}:{t.UniqueUnitCount}/{t.ActiveTier}/{t.NextThreshold}"))}]"));
    }

    private static string Pile(IReadOnlyList<CardInstance> cards) =>
        string.Join(",", cards.Select(c => Invariant($"{c.Id.Value}:{c.Definition.Id}")));

    // Every unit by id, then the living ones in the order the battle iterates them.
    private static void AppendUnits(StringBuilder text, BattleAggregate battle)
    {
        int misses = 0;
        for (int id = 1; misses < UnitIdGapLimit; id++)
        {
            if (battle.GetUnit(new UnitId(id)) is Unit unit)
            {
                AppendUnit(text, battle, unit);
                misses = 0;
            }
            else
            {
                misses++;
            }
        }

        text.AppendLine(Invariant($"order: [{string.Join(",", battle.GetAliveUnits().Select(u => u.Id.Value))}]"));
    }

    private static void AppendUnit(StringBuilder text, BattleAggregate battle, Unit unit)
    {
        string position = battle.Grid.GetUnitPosition(unit.Id)?.ToString() ?? "-";
        string statuses = string.Join(",", unit.Statuses.AllStacks.OrderBy(s => s.Key).Select(s => Invariant($"{s.Key}:{s.Value}")));
        string augments = string.Join(",", unit.AttachedAugments.Select(a => a.Id));
        text.AppendLine(Invariant(
            $"unit: {unit.Id} {unit.Definition.Id} {unit.Faction} alive={unit.IsAlive} hp={unit.CurrentHp} shield={unit.Shield} mana={unit.Mana:R} tier={unit.Tier} at={position} statuses=[{statuses}] frozen={unit.Statuses.FreezeRemainingTicks}"));
        text.AppendLine(Invariant(
            $"  stats: {Describe(unit.Stats)} thorns={unit.ThornsDamage} execute={unit.ExecuteThresholdPercent:R} forges={unit.ForgeCount} escalation={unit.EscalationMultiplier:R} augments=[{augments}] items={unit.EquippedItems.Count}"));
        text.AppendLine(Invariant(
            $"  timers: attack={unit.AttackCooldownTicks:R} move={unit.MoveCooldownTicks} dash={unit.SkirmishDashCooldownTicks} blinked={unit.HasPerformedOpeningBlink} unlocked={Unlocked(unit.UnlockedTierBonuses)}"));
    }

    // The typed bonuses as they stand, so the recording does not depend on any wording of them.
    private static string Unlocked(UnlockedTierBonuses unlocked)
    {
        string veteran = unlocked.Veteran is VeteranBonus v ? Invariant($"{v.Kind}:{v.Amount:R}") : "-";
        string apex = unlocked.Apex is ApexBonus a ? Invariant($"{a.AbilityMultiplier:R}/{a.CritChance:R}/{a.Armor}") : "-";
        return $"{veteran}|{apex}";
    }

    private static string Describe(UnitStats s) => Invariant(
        $"maxHp={s.MaxHp} attack={s.Offense.Attack} flux={s.Offense.Flux} haste={s.Offense.Haste:R} armor={s.Armor} maxMana={s.Mana.Max} regen={s.Mana.Regen:R} crit={s.Offense.CritChance:R}x{s.Offense.CritMultiplier:R} leech={s.Leech:R} range={s.Range} move={s.MoveTicks}");
}
