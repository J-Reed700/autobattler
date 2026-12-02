using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Diagnostics.Goldens.Board;

/// <summary>
/// A selected card of every type and target rule, with the pointer over a hex it can and can't target: the
/// highlights, the action cue and the targeting arc each draws. The hand holds only some kinds, so the rest are a hand
/// card aimed as another kind: its type, target rule and augment changed, which the battle judges its targets by.
/// </summary>
internal sealed class BoardTargeting
{
    private readonly BoardStage _stage;

    public BoardTargeting(BoardStage stage)
    {
        _stage = stage;
    }

    public IEnumerable<GoldenCue> Play()
    {
        foreach ((string label, CardSnapshot card, HexCoord hex) in Cases())
        {
            _stage.Select(card);
            _stage.Pointer.Hover(hex);
            yield return GoldenCue.Checkpoint(label);
        }

        _stage.Select(null);
        yield return GoldenCue.Checkpoint("card deselected");
    }

    private IEnumerable<(string Label, CardSnapshot Card, HexCoord Hex)> Cases()
    {
        BattleSnapshot snapshot = _stage.Snapshot;
        CardSnapshot unit = BoardHexes.Card(snapshot, "card_aegis_bulwark");
        CardSnapshot banner = BoardHexes.Card(snapshot, "card_hardlight_pylon");
        HexCoord deployHex = BoardHexes.First("valid deploy hex", _stage.Session.IsValidPlayerDeployHex);
        HexCoord enemyZoneHex = BoardHexes.EmptyIn(snapshot, Faction.Enemy);
        HexCoord commander = BoardHexes.Unit(snapshot, "commander", u => u.Profile.UnitClass == UnitClass.Commander).Position;
        HexCoord boss = BoardHexes.Unit(snapshot, "boss", u => u.Profile.UnitClass == UnitClass.Boss).Position;
        HexCoord trooper = BoardHexes.Unit(snapshot, "breach trooper", u => u.Profile.DefId.Value == "breach_trooper").Position;

        yield return ("unit card over a deploy hex", unit, deployHex);
        yield return ("unit card over an enemy hex it can't deploy to", unit, enemyZoneHex);
        yield return ("banner card over a deploy hex", banner, deployHex);
        yield return ("augment with a slot over an ally", As(unit, CardType.Augment, CardTargetRule.AnyAlly, " weapon "), commander);
        yield return ("augment with no slot over an ally", As(unit, CardType.Augment, CardTargetRule.AnyAlly, "  "), commander);
        yield return ("augment with a slot over an enemy it can't target", As(unit, CardType.Augment, CardTargetRule.AnyAlly, "core"), boss);
        yield return ("order for an enemy over the boss", As(unit, CardType.Order, CardTargetRule.AnyEnemy, null), boss);
        yield return ("order for any unit over a trooper", As(unit, CardType.Order, CardTargetRule.AnyUnit, null), trooper);
        yield return ("order for any hex over an enemy hex", As(unit, CardType.Order, CardTargetRule.AnyHex, null), enemyZoneHex);
        yield return ("order with no target over the commander", As(unit, CardType.Order, CardTargetRule.None, null), commander);
        yield return ("commander order over an open hex", As(unit, CardType.Order, CardTargetRule.OpenHexForCommander, null), deployHex);
        yield return ("commander order over an occupied hex", As(unit, CardType.Order, CardTargetRule.OpenHexForCommander, null), trooper);
        yield return ("banner for an empty hex over the commander", As(banner, CardType.Banner, CardTargetRule.EmptyDeployHex, null), commander);
    }

    private static CardSnapshot As(CardSnapshot card, CardType type, CardTargetRule rule, string? augmentSlot) =>
        card with
        {
            Profile = card.Profile with
            {
                Targeting = card.Profile.Targeting with { CardType = type, TargetRule = rule, CarriesAugment = augmentSlot is not null },
            },
            Payload = card.Payload with { AugmentSlotCategory = augmentSlot },
        };
}
