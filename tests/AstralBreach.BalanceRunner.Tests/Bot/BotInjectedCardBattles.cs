using System.Collections.Immutable;
using System.Globalization;
using AstralBreach.Application.Ports;
using AstralBreach.Application.Services;
using AstralBreach.BalanceRunner.Progression;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Deck;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.BalanceRunner.Tests.Bot;

/// <summary>
/// Cards added, once as drafted and once upgraded, to the deck of a commander other than the one the matrix gives
/// them to: in each of these battles the bot meets a choice that the matrix's own battle for the card never puts to it.
/// </summary>
internal static class BotInjectedCardBattles
{
    private const int Depth = 1;

    private const ulong Seed = 1;

    private const BattleModeKind Tactical = BattleModeKind.TacticalClash;

    private static readonly ImmutableArray<Injection> Injections =
    [
        // An aura whose best bearer has the most allies beside it, but not the most within two hexes.
        new("card_arm_solar_aura_core", "vaelis", 1, "enc_01_skirmish", Tactical),

        // A mana refill with a unit already full of mana on the board.
        new("card_chrono_overclock", "varek", 2, "enc_act2_boss_forge_colossus", Tactical),

        // A spend-all-energy order beside a cheaper order of the same priority.
        new("card_astral_nova", "varek", 2, "enc_act2_boss_forge_colossus", Tactical),

        // A polarity choice with the commander's health just below the share at which the bot wants shields.
        new("card_bastion_protocol", "selene", 1, "enc_03_obsidian_warden", Tactical),
    ];

    public static IEnumerable<BotBattleCase> Cases(IContentCatalog catalog, ProgressionProfileBuilder profiles)
    {
        foreach (Injection injection in Injections)
        {
            CommanderDefinition commander = catalog.GetCommander(new CommanderDefId(injection.Commander));
            EncounterDefinition encounter = catalog.GetEncounter(new EncounterDefId(injection.Encounter));
            ProgressionProfile built = profiles.Build(commander, injection.Act);
            var card = new CardDefId(injection.Card);
            ProgressionProfile profile = built with
            {
                Deck = [.. built.Deck, BattleDeckCard.Unmodified(card), new BattleDeckCard(card, CardInstance.UpgradedLevel, null, [])],
            };
            string key = string.Create(
                CultureInfo.InvariantCulture,
                $"Injected | {injection.Commander} | act {injection.Act} | {injection.Encounter} | {injection.Mode} | seed {Seed} | +{injection.Card}");
            yield return new BotBattleCase(
                key,
                profile.RequestFor(TrialEncounters.AtTierFloor(encounter, Depth), commander.UnitDefId, injection.Mode, Seed));
        }
    }

    private sealed record Injection(string Card, string Commander, int Act, string Encounter, BattleModeKind Mode);
}
