using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.Battle.Hud;

/// <summary>
/// The conditional tactical resource pills: Ember for Forge, Polarity and Conduit for Eclipse. Each is null while the
/// battle gives it nothing to show.
/// </summary>
internal sealed record ResourceReadings(PillReading? Embers, PillReading? Polarity)
{
    public bool AnyShown => Embers is not null || Polarity is not null;

    public static ResourceReadings For(BattleSnapshot battle) => new(EmbersOf(battle), PolarityOf(battle));

    /// <summary>The Ember pill, shown once the player has Ember, a hand card spends or grants it, or a Forge unit fields.</summary>
    private static PillReading? EmbersOf(BattleSnapshot battle)
    {
        int embers = battle.Resources.Embers;
        bool handUsesEmber = battle.Deck.Hand.Any(card => card.Cost.EmberCost > 0 || card.Payload.EmbersGranted > 0);
        if (embers <= 0 && !handUsesEmber && !HasPlayerTrait(battle, UnitTrait.Forge))
        {
            return null;
        }

        return new PillReading(
            EmberText.Pill(embers),
            BattleTone.ForgeMoltenGold,
            CodexHint.AfterReading($"Persistent {EmberText.Unit(embers)}: {embers}\nCarries across Clash Pulses without decaying to pay Ember ({EmberText.Glyph}) costs on Forge cards."));
    }

    /// <summary>The Polarity pill, shown whenever polarity is active in the battle.</summary>
    private static PillReading? PolarityOf(BattleSnapshot battle)
    {
        if (!battle.Flow.IsPolarityActive)
        {
            return null;
        }

        int conduit = battle.Resources.Conduit;
        return battle.Flow.Polarity == BattlePolarity.Solar
            ? new PillReading(
                $"☀ SOLAR · CONDUIT +{conduit}",
                BattleTone.SolarAmber,
                CodexHint.AfterReading($"Polarity: SOLAR · Conduit +{conduit}\nRadiant offensive alignment empowering Plasma Burn and Solar abilities."))
            : new PillReading(
                $"☾ UMBRAL · CONDUIT +{conduit}",
                BattleTone.UmbralViolet,
                CodexHint.AfterReading($"Polarity: UMBRAL · Conduit +{conduit}\nTwilight defensive alignment empowering Shields and Umbral abilities."));
    }

    // A trait the player's side has active, or that one of its units on the board carries.
    private static bool HasPlayerTrait(BattleSnapshot battle, UnitTrait trait) =>
        battle.Battlefield.ActiveTraits.Any(active => active.Trait == trait && active.UniqueUnitCount > 0)
        || battle.Battlefield.Units.Any(unit => unit.Faction == Faction.Player && unit.Profile.Traits.Contains(trait));
}
