using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Tests.Scenes.Board.Effects;

/// <summary>
/// The side each content unit fights on. A unit's side is fixed when it enters a battle: encounters spawn the enemy's
/// units, the player fields the units cards deploy and the commanders, and a summon fights for its summoner, whether a
/// unit or one of the player's cards, relics, items and enchantments.
/// </summary>
internal sealed class ContentSides
{
    // The swarm trait raises a bone drone for the player when one of the player's units dies.
    private static readonly UnitDefId BoneDrone = new("bone_drone");

    // A forge construct effect that names no unit builds this one.
    private static readonly UnitDefId DefaultConstruct = new("forge_colossus_construct");

    private readonly IContentDefinitions _content;

    public ContentSides(IContentDefinitions content)
    {
        _content = content;
        EnemyUnits = WithSummons(content.Encounters.Values.SelectMany(encounter => encounter.Spawns).Select(spawn => spawn.UnitDefId));
        PlayerUnits = WithSummons(content.Cards.Values.Select(card => card.DeployUnitDefId).OfType<UnitDefId>()
            .Concat(content.Commanders.Values.Select(commander => commander.UnitDefId))
            .Concat(PlayerEffects().Select(SummonOf).OfType<UnitDefId>())
            .Append(BoneDrone));
    }

    public IReadOnlySet<UnitDefId> EnemyUnits { get; }

    public IReadOnlySet<UnitDefId> PlayerUnits { get; }

    private static UnitDefId? SummonOf(EffectSpec effect) => effect.EffectKey switch
    {
        "summon_unit" => effect.SummonUnitDefId,
        "forge_construct" => effect.SummonUnitDefId ?? DefaultConstruct,
        _ => null,
    };

    private HashSet<UnitDefId> WithSummons(IEnumerable<UnitDefId> fielded)
    {
        HashSet<UnitDefId> side = [.. fielded];
        var unvisited = new Queue<UnitDefId>(side);
        while (unvisited.TryDequeue(out UnitDefId unit))
        {
            foreach (UnitDefId summon in UnitEffects(unit).Select(SummonOf).OfType<UnitDefId>().Where(side.Add))
            {
                unvisited.Enqueue(summon);
            }
        }

        return side;
    }

    private IEnumerable<EffectSpec> PlayerEffects() =>
        _content.Cards.Values.SelectMany(card => (card.OrderEffects ?? []).Concat(AugmentEffects(card.AugmentDefId)))
            .Concat(_content.Relics.Values.SelectMany(relic => relic.Trigger?.Effects ?? []))
            .Concat(_content.Items.Values.SelectMany(item => AugmentEffects(item.GrantedAugmentId)))
            .Concat(_content.Enchantments.Values.SelectMany(enchantment => AugmentEffects(enchantment.GrantedAugmentId)));

    private IEnumerable<EffectSpec> UnitEffects(UnitDefId unit)
    {
        UnitDefinition definition = _content.Units[unit];
        return (definition.ActiveAbility?.Effects ?? [])
            .Concat((definition.InnateTriggers ?? []).SelectMany(trigger => trigger.Effects))
            .Concat(AugmentEffects(definition.Tier2UnlockTriggerId));
    }

    private IEnumerable<EffectSpec> AugmentEffects(AugmentDefId? augment) =>
        augment is { } id ? _content.Augments[id].Effects : [];
}
