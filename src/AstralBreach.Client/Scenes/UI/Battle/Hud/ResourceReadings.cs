using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.Battle.Hud;

/// <summary>
/// The conditional tactical resource pills: Ember for Forge, Polarity and Conduit for Eclipse. Each is null while the
/// battle gives it nothing to show.
/// </summary>
internal sealed record ResourceReadings(PillReading? Stars, PillReading? Polarity)
{
    public bool AnyShown => Stars is not null || Polarity is not null;

    public static ResourceReadings For(BattleSnapshot battle) => new(StarsOf(battle), PolarityOf(battle));

    /// <summary>The Ember pill, shown once the player has Ember, a hand card spends or grants it, or a Forge unit fields.</summary>
    private static PillReading? StarsOf(BattleSnapshot battle)
    {
        int embers = battle.Resources.Stars;
        bool handUsesEmber = battle.Deck.Hand.Any(card => card.Cost.StarCost > 0 || card.Payload.StarsGranted > 0);
        if (embers <= 0 && !handUsesEmber && !HasPlayerTrait(battle, UnitTrait.Forge))
        {
            return null;
        }

        return new PillReading(
            EmberText.Pill(embers),
            BattleTone.ForgeMoltenGold,
            CodexHint.AfterReading($"Persistent {EmberText.Unit(embers)}: {embers}\nCarries across Clash Pulses without decaying to pay Ember ({EmberText.Glyph}) costs on Forge cards."));
    }

    /// <summary>The Polarity pill, shown once the player has conduit or an Eclipse unit fields.</summary>
    private static PillReading? PolarityOf(BattleSnapshot battle)
    {
        int conduit = battle.Resources.Conduit;
        if (conduit <= 0 && !HasPlayerTrait(battle, UnitTrait.Eclipse))
        {
            return null;
        }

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
        || battle.Battlefield.Units.Any(unit => unit.Faction == Faction.Player && unit.Profile.Traits is not null && unit.Profile.Traits.Contains(trait));
}
