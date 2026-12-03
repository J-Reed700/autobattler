using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Tests.RunCharacterization;

/// <summary>
/// Uses a forge camp: visits rotate between resting, upgrading and enchanting, each on a card picked by rotation;
/// a badly hurt run rests.
/// Every visit first issues the refusals the forge has.
/// </summary>
internal sealed class ForgeVisit(ExplorationContext context)
{
    private const int Options = 3;
    private int _visits = context.Run.RotationOffset;

    public void Play(RunSnapshot snapshot)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        Probe(snapshot);
        // A badly hurt run always rests, so it lives to reach the later acts.
        bool hurt = snapshot.Commander.CurrentHp * 2 < snapshot.Commander.MaxHp;
        int option = hurt ? 0 : _visits++ % Options;
        IReadOnlyList<RunCardSnapshot> deck = snapshot.Inventory.Deck;
        RunCardSnapshot[] upgradable = [.. deck.Where(static c => c.Forge.Upgrade is not null)];
        RunCardSnapshot[] enchantable = [.. deck.Where(static c => c.Forge.CanTakeEnchantment)];
        if (option == 1 && upgradable.Length > 0)
        {
            RunCardId card = upgradable[_visits % upgradable.Length].RunCardId;
            context.Recorder.Do($"forge upgrade card {card}", s => s.UseForgeUpgrade(card));
        }
        else if (option == 2 && enchantable.Length > 0)
        {
            RunCardId card = enchantable[_visits % enchantable.Length].RunCardId;
            EnchantmentDefId enchantment = context.Picks.Enchantments[_visits % context.Picks.Enchantments.Count];
            context.Recorder.Do($"forge enchant card {card} with {enchantment}", s => s.UseForgeEnchant(card, enchantment));
        }
        else
        {
            context.Recorder.Do($"forge rest", s => s.UseForgeRest());
        }
    }

    private void Probe(RunSnapshot snapshot)
    {
        RunRecorder recorder = context.Recorder;
        RunCardId noCard = ContentPicks.MissingRunCardId;
        EnchantmentDefId enchantment = context.Picks.Enchantments[0];
        EnchantmentDefId missing = ContentPicks.MissingEnchantment;
        RunCardId firstCard = snapshot.Inventory.Deck[0].RunCardId;
        recorder.Refused($"forge upgrade card {noCard}", RunOperationError.RunCardNotFound, s => s.UseForgeUpgrade(noCard));
        recorder.Refused($"forge enchant card {noCard} with {enchantment}", RunOperationError.RunCardNotFound,
            s => s.UseForgeEnchant(noCard, enchantment));
        recorder.Refused($"forge enchant card {firstCard} with {missing}", RunOperationError.UnknownEnchantment,
            s => s.UseForgeEnchant(firstCard, missing));
        if (snapshot.Inventory.Deck.FirstOrDefault(static c => c.Forge.Upgrade is null) is { } upgraded)
        {
            recorder.Refused($"forge upgrade card {upgraded.RunCardId} (upgraded)", RunOperationError.CardAlreadyUpgraded,
                s => s.UseForgeUpgrade(upgraded.RunCardId));
        }

        if (snapshot.Inventory.Deck.FirstOrDefault(static c => !c.Forge.CanTakeEnchantment) is { } spell)
        {
            recorder.Refused($"forge enchant card {spell.RunCardId} ({spell.Definition.Play.CardType})", RunOperationError.CardCannotBeEnchanted,
                s => s.UseForgeEnchant(spell.RunCardId, enchantment));
        }
    }
}
