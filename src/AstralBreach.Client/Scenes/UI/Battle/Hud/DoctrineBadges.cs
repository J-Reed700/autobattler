using AstralBreach.Application.Snapshots;

namespace AstralBreach.Client.Scenes.UI.Battle.Hud;

/// <summary>
/// The tag beside an encounter's name for the doctrine its squad fights by: the doctrine's name, and in its tooltip
/// its description, its bearer and how to break it. A broken doctrine, its bearer dead, says so.
/// </summary>
internal static class DoctrineBadges
{
    /// <summary>The doctrine's tag; null for an encounter without a doctrine.</summary>
    public static EncounterBadge? Of(BattleSnapshot battle)
    {
        if (battle.Encounter.Doctrine is not DoctrineSnapshot doctrine)
        {
            return null;
        }

        string name = doctrine.Name.ToUpperInvariant();
        return new EncounterBadge(
            doctrine.IsInForce ? $"DOCTRINE · {name}" : $"{name} · BROKEN",
            doctrine.IsInForce ? BattleTone.EnemyAccent : BattleTone.TextDim,
            FillOpacity: 0.16f,
            $"{doctrine.Name}\n{doctrine.Description}\n{BearerLine(doctrine, battle.Battlefield)}");
    }

    private static string BearerLine(DoctrineSnapshot doctrine, BattlefieldSnapshot battlefield)
    {
        if (!doctrine.IsInForce)
        {
            return doctrine.BearerUnitId is null ? "Its bearer has not arrived." : "Its bearer has fallen: the doctrine is broken.";
        }

        string bearer = battlefield.Units.First(unit => unit.Id == doctrine.BearerUnitId).Profile.Name;
        return $"Borne by {bearer}. Kill it to break the doctrine.";
    }
}
