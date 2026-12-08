using System.Collections.Immutable;
using AstralBreach.Application.Ports;
using AstralBreach.Application.Services;
using AstralBreach.BalanceRunner.Bot;
using AstralBreach.BalanceRunner.Progression;
using AstralBreach.BalanceRunner.Scenarios;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.BalanceRunner.Simulation;

/// <summary>Plays one commander through the draft campaign: fight, draft a card, and refit after each act's boss.</summary>
internal sealed class DraftRunSimulator(
    IContentCatalog catalog,
    DraftWorld world,
    DraftedCardLevels cardLevels,
    StarterKit starterKit)
{
    // Constants that mix the trial seed, the commander and the fight into the run's and each battle's seed.
    private const ulong RunSeedMultiplier = 0x9E3779B97F4A7C15UL;
    private const ulong RunSeedCommanderStep = 1013UL;
    private const ulong BattleSeedMultiplier = 1000003UL;
    private const ulong BattleSeedFightStep = 97UL;
    private const ulong BattleSeedCommanderStep = 13UL;

    /// <summary>The run the trial with <paramref name="seed"/> plays; it ends at the first lost fight.</summary>
    public DraftTrialOutcome Simulate(DraftEntrant entrant, TrialConditions conditions, ulong seed)
    {
        CommanderDefinition commander = entrant.Commander;
        var rng = new DeterministicRng(unchecked((seed * RunSeedMultiplier) + ((ulong)(entrant.RosterIndex + 1) * RunSeedCommanderStep)));
        var run = new DraftRun(
            [.. starterKit.CardIds(commander).Select(BattleDeckCard.Unmodified)],
            starterKit.RelicIds(commander),
            catalog.GetUnit(commander.UnitDefId).BaseStats.MaxHp);

        for (int fightIndex = 0; fightIndex < DraftCampaign.Fights.Length; fightIndex++)
        {
            CampaignFight fight = DraftCampaign.Fights[fightIndex];
            ImmutableArray<EncounterDefinition> candidates = world.EncountersFor(fight);
            EncounterDefinition encounter = candidates[rng.NextInt(candidates.Length)];

            BattleTrialOutcome outcome = BotBattleRunner.Run(catalog, RequestFor(entrant, run, encounter, fight, conditions, BattleSeed(seed, fightIndex, entrant)));
            run.Record(outcome);

            if (!outcome.Won)
            {
                break;
            }

            CollectRewards(run, entrant, fightIndex, rng);
        }

        return run.ToOutcome();
    }

    private static ulong BattleSeed(ulong seed, int fightIndex, DraftEntrant entrant) =>
        unchecked((seed * BattleSeedMultiplier) + ((ulong)(fightIndex + 1) * BattleSeedFightStep) + ((ulong)entrant.RosterIndex * BattleSeedCommanderStep));

    private static BattleRunRequest RequestFor(
        DraftEntrant entrant,
        DraftRun run,
        EncounterDefinition encounter,
        CampaignFight fight,
        TrialConditions conditions,
        ulong battleSeed) =>
        new(
            Encounter: BattleEncounterSetup.AtFloor(encounter, fight.FloorIndex, conditions.Depth),
            Commander: new BattleCommanderSetup(entrant.Commander.UnitDefId, run.CurrentHp, run.MaxHp, EquippedItemIds: []),
            Deck: run.Deck,
            RelicIds: run.Relics,
            Mode: conditions.Mode,
            Seed: battleSeed);

    private void CollectRewards(DraftRun run, DraftEntrant entrant, int fightIndex, DeterministicRng rng)
    {
        DraftCard(run, entrant.DraftPool[rng.NextInt(entrant.DraftPool.Length)], fightIndex, rng);

        if (DraftCampaign.EndsAct(fightIndex))
        {
            run.AddRelic(RewardRelicPicker.Pick(run.Relics, world.RewardRelics, entrant.Commander.Id.Value, fightIndex + 1, rng));

            run.UpgradeRandomCard(rng);
            run.RestoreFullHp();
        }
        else if (fightIndex < DraftCampaign.Fights.Length - 1)
        {
            run.HealBetweenFights();
        }
    }

    /// <summary>
    /// Takes the reward card into the deck as the run would: at the upgrade level its owned relics give it, and at the
    /// starting tier the act's reward odds roll for it.
    /// </summary>
    internal void DraftCard(DraftRun run, CardDefId cardId, int fightIndex, DeterministicRng rng)
    {
        CardDefinition card = catalog.GetCard(cardId);
        int startingTier = CardStartingTierOdds.RollForReward(card, DraftCampaign.Fights[fightIndex].Act, rng);
        run.AddCard(cardId, cardLevels.LevelFor(cardId, run.Relics), startingTier);
    }
}
