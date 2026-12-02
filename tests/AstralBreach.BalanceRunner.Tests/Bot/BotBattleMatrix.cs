using System.Collections.Immutable;
using System.Globalization;
using AstralBreach.Application.Ports;
using AstralBreach.Application.Services;
using AstralBreach.BalanceRunner.Progression;
using AstralBreach.BalanceRunner.Scenarios;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Deck;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.BalanceRunner.Tests.Bot;

/// <summary>
/// The battles the bot's golden records: every roster commander with each act's deck against an encounter of each tier of
/// that act, in both modes and with several seeds; every card added to its faction's deck, once as drafted and once
/// upgraded; and the staged battles of <see cref="BotSituationBattles"/>.
/// </summary>
internal static class BotBattleMatrix
{
    private const int Depth = 1;

    private const int InjectionAct = 2;

    private static readonly ImmutableArray<BattleModeKind> Modes = [BattleModeKind.TacticalClash, BattleModeKind.RealtimeBlitz];

    private static readonly ImmutableArray<ulong> Seeds = [1, 2];

    private static readonly ImmutableArray<int> Acts = [1, 2, 3];

    public static ImmutableArray<BotBattleCase> Cases(IContentCatalog catalog)
    {
        var profiles = new ProgressionProfileBuilder(catalog, ProgressionScenario.Resolve(catalog), new StarterKit(catalog));
        CommanderRoster roster = CommanderRoster.Resolve(catalog);
        ImmutableArray<BotBattleCase>.Builder cases = ImmutableArray.CreateBuilder<BotBattleCase>();

        foreach (CommanderDefinition commander in roster.Commanders)
        {
            foreach (int act in Acts)
            {
                ProgressionProfile profile = profiles.Build(commander, act);
                foreach (EncounterDefinition encounter in OnePerTier(catalog, act))
                {
                    cases.AddRange(Fights(commander, act, profile, encounter, injected: "", Seeds));
                }
            }
        }

        EncounterDefinition injectionEncounter = OnePerTier(catalog, InjectionAct).First();
        foreach (CardDefinition card in catalog.Cards.Values.OrderBy(c => c.Id.Value, StringComparer.Ordinal))
        {
            CommanderDefinition commander = roster.AuditCommanderFor(card.FactionTag);
            ProgressionProfile built = profiles.Build(commander, InjectionAct);
            ProgressionProfile profile = built with
            {
                Deck = [.. built.Deck, BattleDeckCard.Unmodified(card.Id), new BattleDeckCard(card.Id, CardInstance.UpgradedLevel, null, [])],
            };
            cases.AddRange(Fights(commander, InjectionAct, profile, injectionEncounter, $" | +{card.Id.Value}", [Seeds[0]]));
        }

        cases.AddRange(BotSituationBattles.Cases(catalog, profiles));
        cases.AddRange(BotInjectedCardBattles.Cases(catalog, profiles));
        return cases.ToImmutable();
    }

    private static IEnumerable<EncounterDefinition> OnePerTier(IContentCatalog catalog, int act) =>
        catalog.Encounters.Values
            .Where(e => e.ActNumber == act)
            .GroupBy(e => e.Tier)
            .OrderBy(g => g.Key)
            .Select(g => g.OrderBy(e => e.Id.Value, StringComparer.Ordinal).First());

    private static IEnumerable<BotBattleCase> Fights(
        CommanderDefinition commander,
        int act,
        ProgressionProfile profile,
        EncounterDefinition encounter,
        string injected,
        ImmutableArray<ulong> seeds)
    {
        foreach (BattleModeKind mode in Modes)
        {
            foreach (ulong seed in seeds)
            {
                string key = string.Create(
                    CultureInfo.InvariantCulture,
                    $"{commander.Id.Value} | act {act} | {encounter.Id.Value} | {mode} | seed {seed}{injected}");
                yield return new BotBattleCase(
                    key,
                    profile.RequestFor(TrialEncounters.AtTierFloor(encounter, Depth), commander.UnitDefId, mode, seed));
            }
        }
    }
}
