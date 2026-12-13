using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.Board.Effects.Cues;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;
using Godot;
using static AstralBreach.Client.Scenes.Board.Geometry.BoardGeometry;

namespace AstralBreach.Client.Scenes.Board.Effects.Handlers;

/// <summary>
/// An ability cast: the caster turns to its target and rises in a mana ring and flash, then cleaves an adjacent target
/// or fires at a distant one. Bosses cast in their own color and shake the camera; an equipped player commander casts
/// in its cosmetic colors.
/// </summary>
internal sealed class AbilityCastEffect : BoardEventEffect<AbilityCastEvent>
{
    public override void Show(AbilityCastEvent ev, EffectBatch batch, ICollection<IBoardCue> cues)
    {
        if (!batch.Units.TryGetStandee(ev.CasterId, out BoardUnit caster))
        {
            return;
        }

        UnitLocation? target = TargetOf(ev, batch);
        cues.Add(new AbilityCastCue(ev.CasterId, target?.Position));
        WeaponVfxProfile profile = WeaponVfxProfiles.For(caster.Snapshot);
        CommanderVfxAccent? accent = batch.CommanderAccentFor(ev.CasterId);
        Color primary = caster.IsBoss
            ? AstralPalette.BossAccent
            : (accent?.Primary ?? (profile.IsBio ? profile.PrimaryColor : AstralPalette.FluxViolet));
        Color ringColor = accent?.Secondary ?? AstralPalette.ManaBlue;
        ShowWindUp(caster, profile, primary, ringColor, cues);

        if (target is { } aim)
        {
            ShowRelease(caster, aim, profile, new CommanderVfxAccent(primary, accent?.Secondary ?? primary), accent.HasValue, cues);
        }
    }

    // Where the unit the cast is aimed at stands, or fell; none when the cast is aimed at no unit the board has shown.
    private static UnitLocation? TargetOf(AbilityCastEvent ev, EffectBatch batch) =>
        ev.PrimaryTargetId is { } id && batch.Units.TryLocate(id, out UnitLocation target) ? target : null;

    private static void ShowWindUp(
        BoardUnit caster,
        WeaponVfxProfile profile,
        Color color,
        Color ringColor,
        ICollection<IBoardCue> cues)
    {
        cues.Add(new RingCue(Above(caster.Position, 0.10f), ringColor, 0.50f, 1.55f, 0.42f));
        cues.Add(new FlashCue(Above(caster.Position, 0.85f), color, 3.6f, 0.28f));
        cues.Add(new ImpactBurstCue(Above(caster.Position, 0.88f), color, profile.ImpactBurstStyle, caster.IsBoss ? 1.85f : 1.45f, 0.28f));

        if (caster.IsBoss)
        {
            cues.Add(new CameraShakeCue(0.65f));
            cues.Add(new HitstopCue(0.065f));
        }
    }

    private static void ShowRelease(
        BoardUnit caster,
        UnitLocation target,
        WeaponVfxProfile profile,
        CommanderVfxAccent colors,
        bool hasCommanderAccent,
        ICollection<IBoardCue> cues)
    {
        HexCoord fromHex = caster.Snapshot.Position;
        if (fromHex.DistanceTo(target.Hex) <= 1)
        {
            Color cleave = caster.IsBoss
                ? AstralPalette.BossAccent
                : (hasCommanderAccent ? colors.Primary.Lerp(colors.Secondary, 0.35f) : AstralPalette.Gold.Lerp(AstralPalette.FluxViolet, 0.45f));
            cues.Add(new SlashArcCue(caster.Position, target.Position, cleave, IsCritical: true));
            return;
        }

        Vector3 from = Above(caster.Position, 0.85f);
        Vector3 to = Above(target.Position, 0.78f);
        if (profile.UsesDirectionalBolt)
        {
            cues.Add(new BoltCue(from, to, colors.Primary, 0.14f, 1.65f, 0.56f));
        }
        else
        {
            cues.Add(new BeamCue(from, to, colors.Primary, caster.IsBoss ? 0.62f : 0.48f, 0.24f));
        }

        cues.Add(new ImpactBurstCue(to, colors.Secondary, profile.ImpactBurstStyle, caster.IsBoss ? 1.75f : 1.45f, 0.26f));
    }
}
