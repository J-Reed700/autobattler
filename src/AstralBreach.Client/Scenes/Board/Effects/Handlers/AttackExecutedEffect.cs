using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.Board.Effects.Cues;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;
using Godot;
using static AstralBreach.Client.Scenes.Board.Geometry.BoardGeometry;

namespace AstralBreach.Client.Scenes.Board.Effects.Handlers;

/// <summary>
/// An attack: a slash beside an adjacent target, or a shot across the board as a beam or a bolt, colored by the
/// attacker's weapon, the player commander's equipped cosmetics, or gold on a critical hit.
/// </summary>
internal sealed class AttackExecutedEffect : BoardEventEffect<AttackExecutedEvent>
{
    public override void Show(AttackExecutedEvent ev, EffectBatch batch, ICollection<IBoardCue> cues)
    {
        if (!batch.Units.TryGetStandee(ev.AttackerId, out BoardUnit attacker) ||
            !batch.Units.TryLocate(ev.TargetId, out UnitLocation target))
        {
            return;
        }

        WeaponVfxProfile profile = WeaponVfxProfiles.For(attacker.Snapshot);
        CommanderVfxAccent? accent = batch.CommanderAccentFor(ev.AttackerId);
        Color attackColor = ev.IsCritical ? AstralPalette.Gold : (accent?.Primary ?? profile.PrimaryColor);
        Color burstColor = accent?.Secondary ?? profile.PrimaryColor;

        HexCoord fromHex = attacker.Snapshot.Position;
        if (fromHex.DistanceTo(target.Hex) <= 1)
        {
            cues.Add(new MeleeAttackCue(ev.AttackerId, target.Position, ev.IsCritical));
            cues.Add(new SlashArcCue(attacker.Position, target.Position, attackColor, ev.IsCritical));
            return;
        }

        cues.Add(new RangedRecoilCue(ev.AttackerId, target.Position));
        ShowShot(
            Above(attacker.Position, 0.78f),
            Above(target.Position, 0.75f),
            profile.UsesDirectionalBolt,
            new CommanderVfxAccent(attackColor, burstColor),
            ev.IsCritical,
            cues);
    }

    private static void ShowShot(
        Vector3 from,
        Vector3 to,
        bool usesDirectionalBolt,
        CommanderVfxAccent colors,
        bool isCritical,
        ICollection<IBoardCue> cues)
    {
        Vector3 delta = to - from;
        Vector3 dir = delta.LengthSquared() > 1e-5f ? delta.Normalized() : Vector3.Right;
        cues.Add(new ImpactBurstCue(from + (dir * 0.35f), colors.Secondary, ImpactBurstStyle.Starburst, 0.72f, 0.13f));

        if (usesDirectionalBolt)
        {
            cues.Add(new BoltCue(from, to, colors.Primary, 0.12f, BoltCue.DefaultLength, BoltCue.DefaultWidth));
        }
        else
        {
            cues.Add(new BeamCue(from, to, colors.Primary, isCritical ? 0.44f : 0.28f, isCritical ? 0.22f : 0.16f));
        }
    }
}
