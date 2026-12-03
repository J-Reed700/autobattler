using AstralBreach.Application.Ports;
using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Primitives;
using static System.FormattableString;

namespace AstralBreach.Application.Tests.EffectCharacterization;

/// <summary>
/// Runs each effect owner through the production call that runs it, with the context that call builds: a card
/// through the card play service at the hexes a player aims it, a unit's ability through the tick service as
/// the unit's first cast, and a trigger through its listener, attached where content attaches it and fired by
/// its own event, once with its bearer standing and once after its bearer has fallen.
/// </summary>
internal sealed class OwnerPlays
{
    private static readonly HexCoord PlayerSpawnHex = HexCoord.FromOffset(1, 3);
    private static readonly HexCoord EnemySpawnHex = HexCoord.FromOffset(5, 3);

    private readonly EffectArena _arena;
    private readonly IContentCatalog _content;
    private readonly ICombatTickService _ticks;
    private readonly UnitFactions _factions;
    private readonly TriggerHomes _homes;

    public OwnerPlays(EffectArena arena, IContentCatalog content, ICombatTickService ticks)
    {
        _arena = arena ?? throw new ArgumentNullException(nameof(arena));
        _content = content ?? throw new ArgumentNullException(nameof(content));
        _ticks = ticks ?? throw new ArgumentNullException(nameof(ticks));
        _factions = new UnitFactions(content);
        _homes = new TriggerHomes(content, _factions);
    }

    public IEnumerable<OwnerPlay> For(EffectAddress owner, ArenaLayout layout)
    {
        ArgumentNullException.ThrowIfNull(owner);
        return owner.Owner switch
        {
            EffectOwner.Card => Cards(new CardDefId(owner.OwnerId), layout),
            EffectOwner.Unit => Casts(new UnitDefId(owner.OwnerId), layout),
            EffectOwner.Augment => Triggers(new AugmentDefId(owner.OwnerId), layout),
            _ => throw new HarnessFaultException($"The harness has no owner kind {owner.Owner}.")
        };
    }

    private IEnumerable<OwnerPlay> Cards(CardDefId card, ArenaLayout layout)
    {
        CardTargetRule rule = _content.GetCard(card).Play.TargetRule;
        for (int choice = 0; choice < PlayTargets.Count(rule); choice++)
        {
            int aim = choice;
            yield return new OwnerPlay(
                Invariant($"{layout}/aim-{aim}"),
                () => _arena.Build(layout, card, extraRelic: null),
                (arena, notes) => EffectSeam.PlayCard(arena.Battle, _arena.HandCardId, PlayTargets.Pick(rule, arena, aim), notes));
        }
    }

    private IEnumerable<OwnerPlay> Casts(UnitDefId unit, ArenaLayout layout) =>
        _factions.For(unit).Select(faction => new OwnerPlay(
            Invariant($"{layout}/{faction}"),
            () => _arena.Build(layout),
            (arena, notes) => Cast(arena, unit, faction, notes)));

    // A unit casts on the first tick it has full mana and an enemy to target; it acts last, as the newest unit.
    private void Cast(ArenaRoster arena, UnitDefId unit, Faction faction, PlayNotes notes)
    {
        BattleAggregate battle = arena.Battle;
        if (Summon(arena, unit, faction) is not Unit caster)
        {
            notes.Add("no room");
            return;
        }

        battle.GrantMana(null, caster.Id, caster.Stats.Mana.Max);
        if (battle.Phase == BattlePhase.Command)
        {
            battle.BeginClashPulse(BattleAggregate.DefaultPulseDurationTicks);
        }

        _ticks.StepTick(battle);
        notes.Add(Invariant($"caster {caster.Id.Value} mana={caster.Mana:R}"));
    }

    // A relic's trigger has no bearer to fall, so it plays once.
    private IEnumerable<OwnerPlay> Triggers(AugmentDefId trigger, ArenaLayout layout)
    {
        TriggerHome home = _homes.For(trigger);
        TriggerShape shape = TriggerSeam.ShapeOf(_content, trigger);
        string label = Invariant($"{layout}/{home.Faction}");
        yield return new OwnerPlay(
            label,
            () => _arena.Build(layout, handCard: null, home.Relic),
            (arena, notes) => TriggerEvents.Raise(arena, shape, Attach(arena, home, trigger), home.Faction, notes));
        if (home.Relic is null)
        {
            yield return new OwnerPlay(
                label + "/fallen",
                () => _arena.Build(layout),
                (arena, notes) => TriggerEvents.Raise(arena, shape, AttachAndFell(arena, home, trigger, notes), home.Faction, notes));
        }
    }

    // A relic's listener comes with the battle; an innate one with its unit; a doctrine's or an augment's through
    // attaching it, which registers a doctrine's trigger to its bearer as the bearer's arrival does.
    private static Unit? Attach(ArenaRoster arena, TriggerHome home, AugmentDefId trigger)
    {
        if (home.Relic.HasValue)
        {
            return null;
        }

        if (home.InnateOf is UnitDefId unit)
        {
            return Summon(arena, unit, home.Faction);
        }

        // An item's trigger rides on the commander who carries the item, and a doctrine's on the enemy caster, its
        // bearer; a layout without one has no bearer. Any other augment goes on the caster, or on the commander in a
        // layout where the commander stands alone.
        Unit? bearer = home.Faction == Faction.Enemy ? arena.CasterEnemy
            : home.OnCommander || arena.Caster is null ? arena.Commander
            : arena.Caster;
        if (bearer is not null)
        {
            arena.Battle.TryAttachAugment(bearer.Id, trigger);
        }

        return bearer;
    }

    // The bearer falls before its trigger's event comes, so what a fallen owner's trigger still does shows.
    private static Unit? AttachAndFell(ArenaRoster arena, TriggerHome home, AugmentDefId trigger, PlayNotes notes)
    {
        if (Attach(arena, home, trigger) is not Unit bearer)
        {
            notes.Add("no bearer");
            return null;
        }

        ArenaPlacement.Kill(arena.Battle, bearer);
        return bearer;
    }

    // A unit enters beside its side's caster, as a deployment lands near the units already fighting; a layout
    // without that caster has the side's spawn hex free instead.
    private static Unit? Summon(ArenaRoster arena, UnitDefId unit, Faction faction)
    {
        Unit? beside = faction == Faction.Player ? arena.Caster : arena.CasterEnemy;
        HexCoord near = beside is not null ? arena.PositionOf(beside)
            : faction == Faction.Player ? PlayerSpawnHex
            : EnemySpawnHex;
        return arena.Battle.TrySummonUnitNear(unit, faction, near);
    }
}
