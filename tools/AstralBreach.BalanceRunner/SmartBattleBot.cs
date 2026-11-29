using AstralBreach.Application.Commands;
using AstralBreach.Application.Ports;
using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Battle.Modes;
using AstralBreach.Domain.Combat.ValueObjects;
using AstralBreach.Domain.Deck;
using AstralBreach.Domain.Items;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;
using AstralBreach.Domain.Spatial;

namespace AstralBreach.BalanceRunner;

internal sealed record BattleRunRequest(
    EncounterDefinition Encounter,
    UnitDefId CommanderUnitId,
    int CommanderStartingHp,
    int? CommanderMaxHpOverride,
    IReadOnlyList<RunCardEntry> RunDeckCards,
    IReadOnlyList<RelicDefId> RelicIds,
    IReadOnlyList<ItemDefId> CommanderEquippedItemIds,
    BattleModeKind Mode,
    int BreachDepth,
    ulong Seed,
    int? FloorIndexOverride = null);

internal sealed record BattleTrialOutcome(
    bool Won,
    int HpLeft,
    int MaxHp,
    double HpLeftPercent,
    int Pulses,
    BattleTelemetryCollector Telemetry);

/// <summary>
/// Deterministic tactical simulation bot capable of playing all 141 cards across all 6 Commanders
/// (including Persistent Stars, Forging, Eclipse Polarity/Conduit, Kinetic Shifts/Collisions,
/// Tier Promotions, and Armaments) and collecting combat telemetry via <see cref="BattleTelemetryCollector"/>.
/// </summary>
internal static class SmartBattleBot
{
    private const int MaxTacticalPulses = 12;
    private const int MaxBlitzTicks = 1680;
    private const int BlitzStepTicks = 20;

    private static readonly UnitDefId ForgeColossusId = new("forge_colossus_construct");
    private static readonly int[] MiddleFirstRows = [2, 3, 1, 4, 0, 5];
    private static readonly int[] FrontlineColPreference = [2, 1, 0];
    private static readonly int[] BacklineColPreference = [1, 0, 2];

    public static int GetDefaultFloorIndex(EncounterTier tier) => tier switch
    {
        EncounterTier.Boss => 11,
        EncounterTier.Elite => 7,
        _ => 4
    };

    public static BattleTrialOutcome RunBattle(IContentCatalog catalog, BattleRunRequest request)
    {
        var factory = new BattleFactory(catalog);
        int floorIndex = request.FloorIndexOverride ?? GetDefaultFloorIndex(request.Encounter.Tier);

        var config = new BattleSetupConfig(
            EncounterId: request.Encounter.Id,
            CommanderUnitId: request.CommanderUnitId,
            CommanderCurrentHp: request.CommanderStartingHp,
            DeckCardIds: request.RunDeckCards.Select(c => c.CardDefId).ToList(),
            Seed: request.Seed,
            Mode: request.Mode,
            RelicIds: request.RelicIds,
            RunDeckCards: request.RunDeckCards,
            CommanderMaxHpOverride: request.CommanderMaxHpOverride,
            CommanderEquippedItemIds: request.CommanderEquippedItemIds,
            BreachDepth: request.BreachDepth,
            ActNumber: request.Encounter.ActNumber,
            FloorIndex: floorIndex);

        BattleSession session = factory.CreateBattle(config);
        var collector = new BattleTelemetryCollector(session.Battle);

        if (request.Mode == BattleModeKind.TacticalClash)
        {
            for (int pulse = 0; pulse < MaxTacticalPulses; pulse++)
            {
                BattleSnapshot snap = session.GetSnapshot();
                if (snap.Outcome != BattleOutcome.InProgress)
                {
                    break;
                }

                if (snap.Phase == BattlePhase.Command)
                {
                    PlaySmartCommandPhase(session, catalog, collector);
                    session.Execute(new StartClashPulseCommand());
                }

                session.Execute(new AdvanceTicksCommand(BattleAggregate.DefaultPulseDurationTicks));
            }
        }
        else
        {
            PlaySmartCommandPhase(session, catalog, collector);

            while (session.Battle.Outcome == BattleOutcome.InProgress &&
                   session.Battle.CurrentTick < MaxBlitzTicks)
            {
                session.Execute(new AdvanceTicksCommand(BlitzStepTicks));
                if (session.Battle.Outcome == BattleOutcome.InProgress &&
                    session.Battle.Energy >= 1.0 - 1e-9)
                {
                    PlaySmartCommandPhase(session, catalog, collector);
                }
            }
        }

        BattleSnapshot finalSnap = session.GetSnapshot();
        bool won = finalSnap.Outcome == BattleOutcome.Victory;
        int hpLeft = won ? finalSnap.CommanderHp : 0;
        int maxHp = Math.Max(1, finalSnap.CommanderMaxHp);
        double hpLeftPct = won ? (hpLeft * 100.0) / maxHp : 0.0;
        int pulses = Math.Max(1, finalSnap.PulseNumber);

        return new BattleTrialOutcome(won, hpLeft, maxHp, hpLeftPct, pulses, collector);
    }

    public static void PlaySmartCommandPhase(
        BattleSession session,
        IContentCatalog catalog,
        BattleTelemetryCollector? collector = null)
    {
        var unplayableThisPass = new HashSet<CardInstanceId>();

        for (int plays = 0; plays < 24; plays++)
        {
            BattleSnapshot snap = session.GetSnapshot();
            if (snap.Outcome != BattleOutcome.InProgress)
            {
                return;
            }

            List<CardSnapshot> candidates = snap.Hand
                .Where(c => !unplayableThisPass.Contains(c.InstanceId) && CanAffordCard(c, snap.Energy, session.Battle.Stars))
                .OrderBy(c => GetCardSortTier(c, snap, catalog))
                .ThenByDescending(c => c.CardType is CardType.Unit or CardType.Banner && c.IsLegendaryHero ? 1 : 0)
                .ThenByDescending(c => c.CardType is CardType.Unit or CardType.Banner ? (int)c.Rarity : 0)
                .ThenBy(c => c.IsXCost ? 1 : 0)
                .ThenBy(c => c.EffectiveCost)
                .ThenBy(c => c.InstanceId.Value)
                .ToList();

            if (candidates.Count == 0)
            {
                return;
            }

            bool playedAny = false;
            foreach (CardSnapshot card in candidates)
            {
                HexCoord? target = ChooseTargetHex(session, snap, catalog, card, out bool shouldPlay);
                if (!shouldPlay)
                {
                    unplayableThisPass.Add(card.InstanceId);
                    continue;
                }

                CommandResult res = session.Execute(new PlayCardCommand(card.InstanceId, target));
                if (res.Succeeded)
                {
                    collector?.RecordCardPlayed(card.DefId);
                    playedAny = true;
                    unplayableThisPass.Clear();
                    break;
                }

                unplayableThisPass.Add(card.InstanceId);
            }

            if (!playedAny)
            {
                return;
            }
        }
    }

    private static bool CanAffordCard(CardSnapshot card, double availableEnergy, int availableStars)
    {
        if (card.StarCost > availableStars)
        {
            return false;
        }

        if (card.IsXCost)
        {
            return (int)Math.Floor(availableEnergy + 1e-9) + card.UpgradeLevel > 0;
        }

        return card.EffectiveCost <= availableEnergy + 1e-9;
    }

    private static int GetCardSortTier(CardSnapshot card, BattleSnapshot snap, IContentCatalog catalog)
    {
        if (card.CardType == CardType.Order)
        {
            CardDefinition def = catalog.GetCard(card.DefId);

            // 0-cost economy, star hoarders, and draw orders always play first.
            if (!card.IsXCost &&
                card.EffectiveCost == 0 &&
                card.TargetRule != CardTargetRule.OpenHexForCommander &&
                (card.StarsGranted > 0 || HasAnyEffect(def, "grant_energy_player", "draw_cards_player", "damage_target_kill_refund")))
            {
                return 0;
            }

            // Flip polarity first when we are NOT in our desired polarity so subsequent Eclipse cards fire optimally.
            if (HasAnyEffect(def, "shift_polarity") && !HasAnyEffect(def, "promote_and_shield_ally"))
            {
                List<UnitSnapshot> allies = snap.Units.Where(u => u.Faction == Faction.Player).ToList();
                List<UnitSnapshot> enemies = snap.Units.Where(u => u.Faction == Faction.Enemy).ToList();
                BattlePolarity desired = DetermineDesiredPolarity(snap, allies, enemies);
                return snap.Polarity != desired ? 0 : 4;
            }

            // Deploy Forge Colossus via Forge orders before units so duplicate Colossus cards can immediately promote it!
            if (HasAnyEffect(def, "forge_construct"))
            {
                bool hasColossus = snap.Units.Any(u => u.Faction == Faction.Player && u.DefId == ForgeColossusId);
                return !hasColossus && card.StarCost == 0 ? 0 : 2;
            }

            // Build Conduit before Eclipse damage/shield/detonate payoffs.
            if (HasAnyEffect(def, "gain_conduit"))
            {
                return 2;
            }

            // Promote Champions after deploying them.
            if (HasAnyEffect(def, "promote_and_shield_ally", "promote_target_ally"))
            {
                return 2;
            }
        }

        return card.CardType switch
        {
            CardType.Unit or CardType.Banner => 1,
            CardType.Augment => 2,
            _ => 3
        };
    }

    private static HexCoord? ChooseTargetHex(
        BattleSession session,
        BattleSnapshot snap,
        IContentCatalog catalog,
        CardSnapshot card,
        out bool shouldPlay)
    {
        shouldPlay = false;
        CardDefinition cardDef = catalog.GetCard(card.DefId);

        if (cardDef.StarCost > session.Battle.Stars)
        {
            return null;
        }

        switch (card.CardType)
        {
            case CardType.Unit:
                return ChooseUnitTarget(session, snap, catalog, card, out shouldPlay);

            case CardType.Banner:
                return ChooseBannerTarget(session, snap, out shouldPlay);

            case CardType.Augment:
                return ChooseAugmentTarget(snap, catalog, card, cardDef, out shouldPlay);

            case CardType.Order:
                return ChooseOrderTarget(session, snap, catalog, card, cardDef, out shouldPlay);

            default:
                return null;
        }
    }

    private static HexCoord? ChooseUnitTarget(
        BattleSession session,
        BattleSnapshot snap,
        IContentCatalog catalog,
        CardSnapshot card,
        out bool shouldPlay)
    {
        shouldPlay = false;
        if (!card.DeployUnitDefId.HasValue)
        {
            return null;
        }

        UnitDefId unitDefId = card.DeployUnitDefId.Value;
        UnitDefinition unitDef = catalog.GetUnit(unitDefId);
        List<UnitSnapshot> allies = snap.Units.Where(u => u.Faction == Faction.Player).ToList();

        if (allies.Count >= 3 || unitDefId == ForgeColossusId)
        {
            UnitSnapshot? existingMatch = FindBestPromotionCandidate(allies, unitDefId);
            if (existingMatch is not null)
            {
                shouldPlay = true;
                return existingMatch.Position;
            }
        }

        bool isFrontliner = unitDef.MovementArchetype is MovementArchetype.Bulwark
                                or MovementArchetype.Vanguard
                                or MovementArchetype.Swarm
                            && unitDef.BaseStats.Range < 3;

        int[] colPreference = isFrontliner ? FrontlineColPreference : BacklineColPreference;
        HexCoord? openHex = FindBestDeployHex(session.Battle, colPreference);
        if (openHex.HasValue)
        {
            shouldPlay = true;
            return openHex.Value;
        }

        UnitSnapshot? fallbackPromote = FindBestPromotionCandidate(allies, unitDefId);
        if (fallbackPromote is not null)
        {
            shouldPlay = true;
            return fallbackPromote.Position;
        }

        return null;
    }

    private static UnitSnapshot? FindBestPromotionCandidate(IReadOnlyList<UnitSnapshot> allies, UnitDefId unitDefId) =>
        allies
            .Where(u => u.DefId == unitDefId)
            .OrderByDescending(u => u.Tier)
            .ThenByDescending(u => u.CurrentHp)
            .ThenBy(u => u.Id.Value)
            .FirstOrDefault();

    private static HexCoord? ChooseBannerTarget(
        BattleSession session,
        BattleSnapshot snap,
        out bool shouldPlay)
    {
        shouldPlay = false;
        UnitSnapshot? commander = snap.Units.FirstOrDefault(u => u.UnitClass == UnitClass.Commander);
        if (commander is not null)
        {
            HexCoord? adjacentToCommander = session.Battle.Grid
                .GetValidNeighbors(commander.Position)
                .Where(session.Battle.IsValidPlayerDeployHex)
                .OrderByDescending(h => h.ToOffset().Col)
                .ThenBy(h => Array.IndexOf(MiddleFirstRows, h.ToOffset().Row))
                .Select(static h => (HexCoord?)h)
                .FirstOrDefault();

            if (adjacentToCommander.HasValue)
            {
                shouldPlay = true;
                return adjacentToCommander.Value;
            }
        }

        HexCoord? fallback = FindBestDeployHex(session.Battle, BacklineColPreference);
        if (fallback.HasValue)
        {
            shouldPlay = true;
            return fallback.Value;
        }

        return null;
    }

    private static HexCoord? ChooseAugmentTarget(
        BattleSnapshot snap,
        IContentCatalog catalog,
        CardSnapshot card,
        CardDefinition cardDef,
        out bool shouldPlay)
    {
        List<UnitSnapshot> allies = snap.Units.Where(u => u.Faction == Faction.Player).ToList();
        if (allies.Count == 0)
        {
            shouldPlay = false;
            return null;
        }

        TriggerDefinition? augDef = cardDef.AugmentDefId.HasValue &&
            catalog.Augments.TryGetValue(cardDef.AugmentDefId.Value, out TriggerDefinition? found)
                ? found
                : null;
        string slotCategory = card.AugmentSlotCategory ?? augDef?.SlotCategory ?? "Augment";

        List<UnitSnapshot> nonBanners = allies.Where(u => u.UnitClass != UnitClass.Banner).ToList();
        List<UnitSnapshot> champions = nonBanners.Where(u => u.UnitClass == UnitClass.Champion).ToList();
        UnitSnapshot? target;

        if (string.Equals(slotCategory, "Weapon", StringComparison.OrdinalIgnoreCase))
        {
            // Weapons go onto the highest-ATK living Champion (or highest-Flux Champion for Flux weapons).
            bool prefersFlux = augDef is not null && augDef.BonusFlux > augDef.BonusAttack;
            IEnumerable<UnitSnapshot> pool = champions.Count > 0 ? champions : (nonBanners.Count > 0 ? nonBanners : allies);
            target = prefersFlux
                ? pool
                    .OrderByDescending(u => u.MaxMana > 0 ? 1 : 0)
                    .ThenByDescending(u => u.Flux > 0 ? u.Flux : GetBaseFlux(catalog, u.DefId))
                    .ThenByDescending(u => u.Attack > 0 ? u.Attack : GetBaseAttack(catalog, u.DefId))
                    .ThenByDescending(u => u.Tier)
                    .ThenBy(u => u.Id.Value)
                    .FirstOrDefault()
                : pool
                    .OrderByDescending(u => u.Attack > 0 ? u.Attack : GetBaseAttack(catalog, u.DefId))
                    .ThenByDescending(u => u.Tier)
                    .ThenByDescending(u => u.MaxHp)
                    .ThenBy(u => u.Id.Value)
                    .FirstOrDefault();
        }
        else if (string.Equals(slotCategory, "Armor", StringComparison.OrdinalIgnoreCase))
        {
            // Armor goes onto Bulwark/frontliner or Commander.
            IEnumerable<UnitSnapshot> pool = nonBanners.Count > 0 ? nonBanners : allies;
            target = pool
                .OrderByDescending(u => u.MovementArchetype == MovementArchetype.Bulwark ? 3
                    : u.MovementArchetype == MovementArchetype.Vanguard ? 2
                    : u.UnitClass == UnitClass.Commander ? 1
                    : 0)
                .ThenByDescending(u => u.Position.ToOffset().Col)
                .ThenByDescending(u => u.MaxHp)
                .ThenBy(u => u.Id.Value)
                .FirstOrDefault();
        }
        else if (string.Equals(slotCategory, "Aura", StringComparison.OrdinalIgnoreCase))
        {
            // Auras go onto the central unit with the most adjacent allies.
            target = allies
                .OrderByDescending(u => allies.Count(other => other.Id != u.Id && u.Position.DistanceTo(other.Position) <= 1))
                .ThenByDescending(u => allies.Count(other => other.Id != u.Id && u.Position.DistanceTo(other.Position) <= 2))
                .ThenByDescending(u => u.UnitClass is UnitClass.Champion or UnitClass.Commander ? 1 : 0)
                .ThenByDescending(u => u.MaxHp)
                .ThenBy(u => u.Id.Value)
                .FirstOrDefault();
        }
        else
        {
            target = nonBanners
                .OrderByDescending(u => u.UnitClass == UnitClass.Champion ? 2 : u.UnitClass == UnitClass.Commander ? 1 : 0)
                .ThenByDescending(u => u.MaxHp)
                .ThenByDescending(u => GetBaseAttack(catalog, u.DefId))
                .ThenBy(u => u.Id.Value)
                .FirstOrDefault()
                ?? allies
                    .OrderByDescending(u => u.MaxHp)
                    .ThenBy(u => u.Id.Value)
                    .FirstOrDefault();
        }

        if (target is null)
        {
            shouldPlay = false;
            return null;
        }

        shouldPlay = true;
        return target.Position;
    }

    private static HexCoord? ChooseOrderTarget(
        BattleSession session,
        BattleSnapshot snap,
        IContentCatalog catalog,
        CardSnapshot card,
        CardDefinition cardDef,
        out bool shouldPlay)
    {
        shouldPlay = false;

        int selfDamage = GetTotalEffectAmount(cardDef, "damage_commander_self");
        if (selfDamage > 0 && !ShouldPlaySelfDamageCard(snap, card, cardDef, selfDamage))
        {
            return null;
        }

        List<UnitSnapshot> enemies = snap.Units.Where(u => u.Faction == Faction.Enemy).ToList();
        List<UnitSnapshot> allies = snap.Units.Where(u => u.Faction == Faction.Player).ToList();

        switch (cardDef.TargetRule)
        {
            case CardTargetRule.None:
                return ChooseNoTargetOrder(snap, allies, enemies, card, cardDef, out shouldPlay);

            case CardTargetRule.AnyEnemy:
                return ChooseAnyEnemyTarget(session, snap, catalog, allies, enemies, cardDef, out shouldPlay);

            case CardTargetRule.AnyAlly:
                return ChooseAnyAllyTarget(session, snap, catalog, allies, enemies, cardDef, out shouldPlay);

            case CardTargetRule.AnyHex:
                return ChooseAnyHexTarget(session, allies, enemies, cardDef, out shouldPlay);

            case CardTargetRule.OpenHexForCommander:
            {
                UnitSnapshot? commander = allies.FirstOrDefault(u => u.UnitClass == UnitClass.Commander);
                if (commander is null || enemies.Count == 0)
                {
                    return null;
                }

                bool enemyAdjacent = enemies.Any(e => commander.Position.DistanceTo(e.Position) <= 1);
                if (!enemyAdjacent)
                {
                    return null;
                }

                HexCoord? escapeHex = session.Battle.Grid.AllHexes
                    .Where(h => !session.Battle.Grid.IsOccupied(h) && h.ToOffset().Col <= 2)
                    .OrderByDescending(h => enemies.Min(e => h.DistanceTo(e.Position)))
                    .ThenBy(h => h.ToOffset().Col)
                    .Select(static h => (HexCoord?)h)
                    .FirstOrDefault();

                if (escapeHex.HasValue)
                {
                    shouldPlay = true;
                    return escapeHex.Value;
                }

                return null;
            }

            case CardTargetRule.AnyUnit:
            {
                UnitSnapshot? anyEnemy = enemies
                    .OrderBy(u => u.CurrentHp)
                    .ThenBy(u => u.Id.Value)
                    .FirstOrDefault();
                if (anyEnemy is not null)
                {
                    shouldPlay = true;
                    return anyEnemy.Position;
                }

                return null;
            }

            default:
                return null;
        }
    }

    private static HexCoord? ChooseNoTargetOrder(
        BattleSnapshot snap,
        List<UnitSnapshot> allies,
        List<UnitSnapshot> enemies,
        CardSnapshot card,
        CardDefinition cardDef,
        out bool shouldPlay)
    {
        shouldPlay = false;

        if (cardDef.IsXCost && (int)Math.Floor(snap.Energy + 1e-9) + card.UpgradeLevel <= 0)
        {
            return null;
        }

        // Starfall Barrage: fire when Stars >= 3 and multiple enemies alive, or when lethal on remaining enemies.
        if (HasAnyEffect(cardDef, "damage_all_enemies_per_star"))
        {
            if (enemies.Count == 0)
            {
                return null;
            }

            EffectSpec? starSpec = FindEffect(cardDef, "damage_all_enemies_per_star");
            int baseDmg = starSpec?.Amount ?? 14;
            int perStar = starSpec?.Range ?? 6;
            int starsAfterCost = Math.Max(0, snap.Stars - card.StarCost);
            int projectedDamage = baseDmg + (perStar * starsAfterCost);
            bool isLethalAll = enemies.All(e => e.CurrentHp + e.Shield <= projectedDamage);

            if ((snap.Stars >= 3 && enemies.Count >= 2) || isLethalAll || snap.Stars >= 5)
            {
                shouldPlay = true;
                return null;
            }

            return null;
        }

        // Phase Shift: shift polarity smartly into desired polarity (or double-flip if holding 2+ copies).
        if (HasAnyEffect(cardDef, "shift_polarity"))
        {
            BattlePolarity desired = DetermineDesiredPolarity(snap, allies, enemies);
            int copiesInHand = snap.Hand.Count(c => c.DefId == card.DefId);
            if (snap.Polarity != desired || copiesInHand >= 2)
            {
                shouldPlay = true;
                return null;
            }

            return null;
        }

        // Eclipse Convergence: play whenever its current polarity produces value.
        if (HasAnyEffect(cardDef, "eclipse_polarity_nova"))
        {
            if (snap.Polarity == BattlePolarity.Solar && enemies.Count == 0)
            {
                return null;
            }

            shouldPlay = true;
            return null;
        }

        shouldPlay = true;
        return null;
    }

    private static HexCoord? ChooseAnyEnemyTarget(
        BattleSession session,
        BattleSnapshot snap,
        IContentCatalog catalog,
        List<UnitSnapshot> allies,
        List<UnitSnapshot> enemies,
        CardDefinition cardDef,
        out bool shouldPlay)
    {
        shouldPlay = false;
        if (enemies.Count == 0)
        {
            return null;
        }

        if (HasAnyEffect(cardDef, "detonate_blight_target"))
        {
            UnitSnapshot blightTarget = enemies
                .OrderByDescending(u => u.Statuses.GetValueOrDefault(StatusType.Blight, 0))
                .ThenBy(u => u.CurrentHp)
                .ThenBy(u => u.Id.Value)
                .First();

            if (blightTarget.Statuses.GetValueOrDefault(StatusType.Blight, 0) < 2)
            {
                return null;
            }

            shouldPlay = true;
            return blightTarget.Position;
        }

        // Corona Detonation: detonate PlasmaBurn when target has >= 4 stacks or detonation is lethal.
        if (HasAnyEffect(cardDef, "detonate_plasma_burn"))
        {
            EffectSpec? detSpec = FindEffect(cardDef, "detonate_plasma_burn");
            int radius = Math.Max(1, detSpec?.Radius ?? 1);
            int perStack = Math.Max(1, (detSpec?.Amount ?? 6) + (snap.Conduit / 2));

            UnitSnapshot burnTarget = enemies
                .OrderByDescending(u => u.Statuses.GetValueOrDefault(StatusType.PlasmaBurn, 0))
                .ThenByDescending(u => enemies.Count(other => other.Id != u.Id && u.Position.DistanceTo(other.Position) <= radius))
                .ThenBy(u => u.CurrentHp)
                .ThenBy(u => u.Id.Value)
                .First();

            int stacks = burnTarget.Statuses.GetValueOrDefault(StatusType.PlasmaBurn, 0);
            bool lethal = stacks > 0 && (stacks * perStack >= burnTarget.CurrentHp + burnTarget.Shield);
            if (stacks < 4 && !lethal)
            {
                return null;
            }

            shouldPlay = true;
            return burnTarget.Position;
        }

        // Solar Flare / Eclipse Polarity Strike: cluster enemies in Solar, any enemy in Umbral.
        if (HasAnyEffect(cardDef, "eclipse_polarity_strike"))
        {
            EffectSpec? strikeSpec = FindEffect(cardDef, "eclipse_polarity_strike");
            int radius = Math.Max(1, strikeSpec?.Radius ?? 1);
            UnitSnapshot eclipseTarget = snap.Polarity == BattlePolarity.Solar
                ? enemies
                    .OrderByDescending(u => enemies.Count(other => u.Position.DistanceTo(other.Position) <= radius))
                    .ThenBy(u => u.CurrentHp + u.Shield)
                    .ThenBy(u => u.Id.Value)
                    .First()
                : enemies
                    .OrderBy(u => u.CurrentHp + u.Shield)
                    .ThenBy(u => u.Id.Value)
                    .First();

            shouldPlay = true;
            return eclipseTarget.Position;
        }

        // Shockwave Pulse / Knockback Target: prioritize knocking enemies into walls or other enemies!
        if (HasAnyEffect(cardDef, "knockback_target"))
        {
            EffectSpec? kbSpec = FindEffect(cardDef, "knockback_target");
            int pushDistance = Math.Max(1, kbSpec?.Range ?? 2);
            UnitSnapshot? commander = allies.FirstOrDefault(u => u.UnitClass == UnitClass.Commander);
            HexCoord awayFrom = commander?.Position ?? HexCoord.FromOffset(0, 3);

            UnitSnapshot kbTarget = enemies
                .OrderByDescending(e => EvaluateKnockbackScore(session.Battle, e, awayFrom, pushDistance))
                .ThenBy(e => e.CurrentHp + e.Shield)
                .ThenBy(e => e.Position.DistanceTo(awayFrom))
                .ThenBy(e => e.Id.Value)
                .First();

            shouldPlay = true;
            return kbTarget.Position;
        }

        // Gravity Hook: pull high-value backline / ranged enemies forward into melee range.
        if (HasAnyEffect(cardDef, "pull_enemy_and_expose"))
        {
            UnitSnapshot pullTarget = enemies
                .OrderByDescending(e => e.Position.ToOffset().Col)
                .ThenByDescending(e => GetBaseRange(catalog, e.DefId))
                .ThenBy(e => e.CurrentHp + e.Shield)
                .ThenBy(e => e.Id.Value)
                .First();

            shouldPlay = true;
            return pullTarget.Position;
        }

        UnitSnapshot target = enemies
            .OrderBy(u => u.CurrentHp)
            .ThenBy(u => u.Id.Value)
            .First();

        shouldPlay = true;
        return target.Position;
    }

    private static HexCoord? ChooseAnyAllyTarget(
        BattleSession session,
        BattleSnapshot snap,
        IContentCatalog catalog,
        List<UnitSnapshot> allies,
        List<UnitSnapshot> enemies,
        CardDefinition cardDef,
        out bool shouldPlay)
    {
        shouldPlay = false;
        if (allies.Count == 0)
        {
            return null;
        }

        if (HasAnyEffect(cardDef, "sacrifice_ally_for_burst"))
        {
            UnitSnapshot? sacrifice = allies
                .Where(u => u.UnitClass != UnitClass.Commander)
                .OrderBy(u => u.UnitClass == UnitClass.Swarm ? 0 : 1)
                .ThenBy(u => u.CurrentHp)
                .ThenBy(u => u.Id.Value)
                .FirstOrDefault();

            if (sacrifice is null)
            {
                return null;
            }

            shouldPlay = true;
            return sacrifice.Position;
        }

        // Promotion orders: target highest-cost living Tier 1 Champion (then Tier 2 Champion, then Swarm).
        if (HasAnyEffect(cardDef, "promote_and_shield_ally", "promote_target_ally"))
        {
            UnitSnapshot? promoteTarget = allies
                .Where(u => u.UnitClass != UnitClass.Commander && u.UnitClass != UnitClass.Banner)
                .OrderByDescending(u => u.UnitClass == UnitClass.Champion && u.Tier == 1 ? 3
                    : u.UnitClass == UnitClass.Champion && u.Tier == 2 ? 2
                    : u.Tier == 1 ? 1
                    : 0)
                .ThenByDescending(u => GetUnitCardEnergyCost(catalog, u.DefId))
                .ThenByDescending(u => u.MaxHp + (u.Attack * 4))
                .ThenBy(u => u.Id.Value)
                .FirstOrDefault();

            if (promoteTarget is null)
            {
                return null;
            }

            shouldPlay = true;
            return promoteTarget.Position;
        }

        // Conduit Surge: pick ally surrounded by the most mana-using allies.
        if (HasAnyEffect(cardDef, "gain_conduit") && HasAnyEffect(cardDef, "grant_mana_adjacent_allies"))
        {
            UnitSnapshot surgeTarget = allies
                .OrderByDescending(u => allies.Count(other => other.Id != u.Id && other.MaxMana > 0 && u.Position.DistanceTo(other.Position) <= 1))
                .ThenByDescending(u => u.MaxMana > 0 ? 1 : 0)
                .ThenByDescending(u => u.MaxHp)
                .ThenBy(u => u.Id.Value)
                .First();

            shouldPlay = true;
            return surgeTarget.Position;
        }

        // Vector Swap: swap a frontliner/champion with Commander for Shield + ATK + Shift triggers + draw.
        if (HasAnyEffect(cardDef, "swap_allies_and_buff"))
        {
            if (allies.Count < 2)
            {
                return null;
            }

            UnitSnapshot? commander = allies.FirstOrDefault(u => u.UnitClass == UnitClass.Commander);
            bool commanderHurtAndPressured = commander is not null &&
                snap.CommanderHp < snap.CommanderMaxHp * 0.55 &&
                enemies.Any(e => commander.Position.DistanceTo(e.Position) <= 1);

            List<UnitSnapshot> partners = allies
                .Where(u => u.UnitClass != UnitClass.Commander && u.UnitClass != UnitClass.Banner)
                .ToList();
            if (partners.Count == 0)
            {
                partners = allies.Where(u => u.UnitClass != UnitClass.Commander).ToList();
            }

            if (partners.Count == 0)
            {
                return null;
            }

            UnitSnapshot swapTarget = commanderHurtAndPressured
                ? partners
                    .OrderByDescending(u => enemies.Count > 0 ? enemies.Min(e => u.Position.DistanceTo(e.Position)) : 0)
                    .ThenBy(u => u.Position.ToOffset().Col)
                    .ThenBy(u => u.Id.Value)
                    .First()
                : partners
                    .OrderBy(u => enemies.Count(e => u.Position.DistanceTo(e.Position) <= 1) >= 3 ? 1 : 0)
                    .ThenByDescending(u => u.MovementArchetype is MovementArchetype.Vanguard or MovementArchetype.Bulwark ? 2 : 1)
                    .ThenByDescending(u => u.MaxHp)
                    .ThenBy(u => u.Id.Value)
                    .First();

            shouldPlay = true;
            return swapTarget.Position;
        }

        // Kinetic Ram: dash a melee frontliner into the densest enemy cluster!
        if (HasAnyEffect(cardDef, "dash_and_cleave"))
        {
            if (enemies.Count == 0)
            {
                return null;
            }

            EffectSpec? dashSpec = FindEffect(cardDef, "dash_and_cleave");
            int maxSteps = Math.Max(1, dashSpec?.Range ?? 2);
            List<UnitSnapshot> dashPool = allies
                .Where(u => u.UnitClass != UnitClass.Banner)
                .ToList();

            if (dashPool.Count == 0)
            {
                return null;
            }

            UnitSnapshot dashTarget = dashPool
                .OrderByDescending(u => ScoreDashCandidate(session.Battle, u, enemies, maxSteps))
                .ThenByDescending(u => u.MovementArchetype is MovementArchetype.Vanguard or MovementArchetype.Bulwark ? 2 : u.UnitClass == UnitClass.Commander ? 1 : 0)
                .ThenByDescending(u => u.MaxHp)
                .ThenBy(u => u.Id.Value)
                .First();

            shouldPlay = true;
            return dashTarget.Position;
        }

        bool isHeal = HasAnyEffect(cardDef, "heal_target");
        bool isCleanse = HasAnyEffect(cardDef, "cleanse_target_ally");
        bool alsoBuffsOrShields = HasAnyEffect(
            cardDef,
            "grant_shield_target",
            "buff_target_ally_stats",
            "buff_target_ally_haste",
            "fill_mana_target_ally");
        if (isHeal || isCleanse)
        {
            UnitSnapshot? patient = allies
                .Where(u => u.CurrentHp < u.MaxHp || (isCleanse && HasNegativeStatus(u)))
                .OrderByDescending(u => isCleanse && HasNegativeStatus(u) ? 1 : 0)
                .ThenByDescending(u => u.MaxHp - u.CurrentHp)
                .ThenBy(u => u.CurrentHp)
                .ThenBy(u => u.Id.Value)
                .FirstOrDefault();

            if (patient is not null)
            {
                shouldPlay = true;
                return patient.Position;
            }

            if (!alsoBuffsOrShields)
            {
                return null;
            }
        }

        bool isFillMana = HasAnyEffect(cardDef, "fill_mana_target_ally");

        UnitSnapshot? buffTarget = allies
            .Where(u => u.UnitClass != UnitClass.Banner)
            .OrderByDescending(u => isFillMana && u.MaxMana > 0 && u.Mana < u.MaxMana ? 1 : 0)
            .ThenByDescending(u => u.UnitClass == UnitClass.Champion ? 2 : u.UnitClass == UnitClass.Swarm ? 1 : 0)
            .ThenByDescending(u => u.MaxHp)
            .ThenByDescending(u => GetBaseAttack(catalog, u.DefId))
            .ThenBy(u => u.Id.Value)
            .FirstOrDefault();

        if (buffTarget is null)
        {
            return null;
        }

        shouldPlay = true;
        return buffTarget.Position;
    }

    private static HexCoord? ChooseAnyHexTarget(
        BattleSession session,
        List<UnitSnapshot> allies,
        List<UnitSnapshot> enemies,
        CardDefinition cardDef,
        out bool shouldPlay)
    {
        shouldPlay = false;

        if (HasAnyEffect(cardDef, "summon_unit"))
        {
            HexCoord frontHex = FindBestDeployHex(session.Battle, FrontlineColPreference)
                                ?? HexCoord.FromOffset(2, 2);
            shouldPlay = true;
            return frontHex;
        }

        // Orbital Impact: pick the hex that maximizes AoE knockback hits + collision damage!
        if (HasAnyEffect(cardDef, "knockback_adjacent_enemies"))
        {
            if (enemies.Count == 0)
            {
                return null;
            }

            EffectSpec? impactSpec = FindEffect(cardDef, "knockback_adjacent_enemies");
            int impactRadius = Math.Max(1, impactSpec?.Radius ?? 2);
            int pushDistance = Math.Max(1, impactSpec?.Range ?? 1);

            HexCoord bestImpactHex = enemies[0].Position;
            int bestScore = int.MinValue;
            foreach (HexCoord hex in session.Battle.Grid.AllHexes)
            {
                int score = 0;
                int hitCount = 0;
                for (int i = 0; i < enemies.Count; i++)
                {
                    UnitSnapshot enemy = enemies[i];
                    if (hex.DistanceTo(enemy.Position) <= impactRadius)
                    {
                        hitCount++;
                        score += 30 + EvaluateKnockbackScore(session.Battle, enemy, hex, pushDistance);
                    }
                }

                if (hitCount > 0 && score > bestScore)
                {
                    bestScore = score;
                    bestImpactHex = hex;
                }
            }

            if (bestScore <= 0)
            {
                return null;
            }

            shouldPlay = true;
            return bestImpactHex;
        }

        int radius = GetClusterRadius(cardDef);
        bool isOffensive = HasAnyEffect(cardDef, "damage_cluster_enemies", "apply_status_cluster_enemies");

        if (isOffensive)
        {
            if (enemies.Count == 0)
            {
                return null;
            }

            HexCoord bestEnemyHex = HexCoord.FromOffset(4, 2);
            int bestEnemyCount = -1;
            foreach (HexCoord hex in session.Battle.Grid.AllHexes)
            {
                int nearbyEnemies = enemies.Count(u => hex.DistanceTo(u.Position) <= radius);
                if (nearbyEnemies > bestEnemyCount)
                {
                    bestEnemyCount = nearbyEnemies;
                    bestEnemyHex = hex;
                }
            }

            if (bestEnemyCount <= 0)
            {
                return null;
            }

            shouldPlay = true;
            return bestEnemyHex;
        }

        if (allies.Count == 0)
        {
            return null;
        }

        HexCoord bestAllyHex = HexCoord.FromOffset(1, 2);
        int bestAllyCount = -1;
        foreach (HexCoord hex in session.Battle.Grid.AllHexes)
        {
            int nearbyAllies = allies.Count(u => hex.DistanceTo(u.Position) <= radius);
            if (nearbyAllies > bestAllyCount)
            {
                bestAllyCount = nearbyAllies;
                bestAllyHex = hex;
            }
        }

        if (bestAllyCount <= 0)
        {
            return null;
        }

        shouldPlay = true;
        return bestAllyHex;
    }

    private static BattlePolarity DetermineDesiredPolarity(
        BattleSnapshot snap,
        List<UnitSnapshot> allies,
        List<UnitSnapshot> enemies)
    {
        double commanderHpRatio = snap.CommanderHp / (double)Math.Max(1, snap.CommanderMaxHp);
        UnitSnapshot? commander = allies.FirstOrDefault(u => u.UnitClass == UnitClass.Commander);
        bool commanderThreatened = commander is not null &&
            enemies.Any(e => commander.Position.DistanceTo(e.Position) <= 1) &&
            commander.Shield < 18;
        int totalMissingAllyHp = allies.Sum(u => Math.Max(0, u.MaxHp - u.CurrentHp));

        bool needsShields = commanderHpRatio < 0.72 || commanderThreatened || totalMissingAllyHp >= 40;
        return needsShields ? BattlePolarity.Umbral : BattlePolarity.Solar;
    }

    private static int EvaluateKnockbackScore(
        BattleAggregate battle,
        UnitSnapshot enemy,
        HexCoord awayFromHex,
        int distance)
    {
        HexCoord pushDir = ResolvePushDirection(awayFromHex, enemy.Position, Faction.Enemy);
        HexCoord current = enemy.Position;

        for (int step = 0; step < distance; step++)
        {
            HexCoord nextHex = current.Add(pushDir);
            if (!battle.Grid.IsInBounds(nextHex))
            {
                // Board-edge collision damage!
                return 100;
            }

            UnitId? occ = battle.Grid.GetOccupant(nextHex);
            if (occ.HasValue)
            {
                var blocker = battle.GetUnit(occ.Value);
                if (blocker is not null && blocker.IsAlive)
                {
                    // Slamming into another enemy damages BOTH; avoid slamming into allies.
                    return blocker.Faction == Faction.Enemy ? 150 : -80;
                }

                return 80;
            }

            current = nextHex;
        }

        return 10;
    }

    private static int ScoreDashCandidate(
        BattleAggregate battle,
        UnitSnapshot ally,
        List<UnitSnapshot> enemies,
        int maxSteps)
    {
        UnitSnapshot nearestEnemy = enemies
            .OrderBy(e => ally.Position.DistanceTo(e.Position))
            .ThenBy(e => e.Id.Value)
            .First();

        HexCoord simulated = ally.Position;
        for (int step = 0; step < maxSteps; step++)
        {
            int curDist = simulated.DistanceTo(nearestEnemy.Position);
            if (curDist <= 1)
            {
                break;
            }

            HexCoord? bestNext = null;
            int bestDist = curDist;
            foreach (HexCoord neighbor in battle.Grid.GetValidNeighbors(simulated))
            {
                if (battle.Grid.IsOccupied(neighbor))
                {
                    continue;
                }

                int d = neighbor.DistanceTo(nearestEnemy.Position);
                if (d < bestDist)
                {
                    bestDist = d;
                    bestNext = neighbor;
                }
            }

            if (!bestNext.HasValue)
            {
                break;
            }

            simulated = bestNext.Value;
        }

        int adjacentEnemies = enemies.Count(e => simulated.DistanceTo(e.Position) <= 1);
        int frontlinerBonus = ally.MovementArchetype is MovementArchetype.Vanguard or MovementArchetype.Bulwark ? 25
            : ally.UnitClass == UnitClass.Commander ? 10
            : 0;
        int shiftedBonus = simulated != ally.Position ? 15 : 0;
        return (adjacentEnemies * 40) + frontlinerBonus + shiftedBonus;
    }

    private static HexCoord ResolvePushDirection(HexCoord awayFromHex, HexCoord targetHex, Faction targetFaction)
    {
        if (awayFromHex == targetHex)
        {
            return targetFaction == Faction.Enemy ? new HexCoord(1, 0) : new HexCoord(-1, 0);
        }

        int dq = targetHex.Q - awayFromHex.Q;
        int dr = targetHex.R - awayFromHex.R;
        int ds = targetHex.S - awayFromHex.S;

        HexCoord bestDir = HexCoord.Directions[0];
        int bestDot = int.MinValue;
        for (int i = 0; i < HexCoord.Directions.Length; i++)
        {
            HexCoord dir = HexCoord.Directions[i];
            int dot = (dq * dir.Q) + (dr * dir.R) + (ds * dir.S);
            if (dot > bestDot)
            {
                bestDot = dot;
                bestDir = dir;
            }
        }

        return bestDir;
    }

    private static HexCoord? FindBestDeployHex(BattleAggregate battle, int[] colPreference)
    {
        foreach (int col in colPreference)
        {
            foreach (int row in MiddleFirstRows)
            {
                var hex = HexCoord.FromOffset(col, row);
                if (battle.IsValidPlayerDeployHex(hex))
                {
                    return hex;
                }
            }
        }

        foreach (HexCoord hex in battle.Grid.AllHexes)
        {
            if (battle.IsValidPlayerDeployHex(hex))
            {
                return hex;
            }
        }

        return null;
    }

    private static EffectSpec? FindEffect(CardDefinition cardDef, string effectKey)
    {
        if (cardDef.OrderEffects is null)
        {
            return null;
        }

        for (int i = 0; i < cardDef.OrderEffects.Count; i++)
        {
            if (string.Equals(cardDef.OrderEffects[i].EffectKey, effectKey, StringComparison.OrdinalIgnoreCase))
            {
                return cardDef.OrderEffects[i];
            }
        }

        return null;
    }

    private static bool HasAnyEffect(CardDefinition cardDef, params string[] effectKeys)
    {
        if (cardDef.OrderEffects is null || cardDef.OrderEffects.Count == 0)
        {
            return false;
        }

        for (int i = 0; i < cardDef.OrderEffects.Count; i++)
        {
            string key = cardDef.OrderEffects[i].EffectKey;
            for (int j = 0; j < effectKeys.Length; j++)
            {
                if (string.Equals(key, effectKeys[j], StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }
        }

        return false;
    }

    private static bool ShouldPlaySelfDamageCard(
        BattleSnapshot snap,
        CardSnapshot card,
        CardDefinition cardDef,
        int selfDamage)
    {
        if (snap.CommanderHp <= 25 || selfDamage >= snap.CommanderHp)
        {
            return false;
        }

        int grantedEnergy = GetTotalEffectAmount(cardDef, "grant_energy_player");
        double energyAfterGain = snap.Energy + Math.Max(1, grantedEnergy);
        return snap.Hand.Any(other =>
            other.InstanceId != card.InstanceId &&
            (other.IsXCost || other.EffectiveCost >= 2 || CanAffordCard(other, energyAfterGain, snap.Stars)));
    }

    private static int GetTotalEffectAmount(CardDefinition cardDef, string effectKey)
    {
        if (cardDef.OrderEffects is null)
        {
            return 0;
        }

        int total = 0;
        for (int i = 0; i < cardDef.OrderEffects.Count; i++)
        {
            EffectSpec eff = cardDef.OrderEffects[i];
            if (string.Equals(eff.EffectKey, effectKey, StringComparison.OrdinalIgnoreCase) && eff.Amount > 0)
            {
                total += eff.Amount;
            }
        }

        return total;
    }

    private static int GetClusterRadius(CardDefinition cardDef)
    {
        if (cardDef.OrderEffects is null)
        {
            return 1;
        }

        for (int i = 0; i < cardDef.OrderEffects.Count; i++)
        {
            if (cardDef.OrderEffects[i].Radius > 0)
            {
                return cardDef.OrderEffects[i].Radius;
            }
        }

        return 1;
    }

    private static bool HasNegativeStatus(UnitSnapshot unit)
    {
        foreach (KeyValuePair<StatusType, int> kv in unit.Statuses)
        {
            if (kv.Value > 0)
            {
                return true;
            }
        }

        return false;
    }

    private static int GetBaseAttack(IContentCatalog catalog, UnitDefId unitDefId) =>
        catalog.Units.TryGetValue(unitDefId, out UnitDefinition? def)
            ? def.BaseStats.Attack
            : 0;

    private static int GetBaseFlux(IContentCatalog catalog, UnitDefId unitDefId) =>
        catalog.Units.TryGetValue(unitDefId, out UnitDefinition? def)
            ? def.BaseStats.Flux
            : 0;

    private static int GetBaseRange(IContentCatalog catalog, UnitDefId unitDefId) =>
        catalog.Units.TryGetValue(unitDefId, out UnitDefinition? def)
            ? def.BaseStats.Range
            : 1;

    private static int GetUnitCardEnergyCost(IContentCatalog catalog, UnitDefId unitDefId)
    {
        foreach (CardDefinition card in catalog.Cards.Values)
        {
            if (card.CardType == CardType.Unit && card.DeployUnitDefId == unitDefId)
            {
                return card.EnergyCost;
            }
        }

        return 2;
    }
}
