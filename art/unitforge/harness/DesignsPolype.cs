using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// Luminescent Polype: an Ossuary floater like a deep-sea lantern jelly, hovering well clear of the ground. A tall dark
/// bell flares wide at its rim and draws in to a sharp dark spire, with three straight panes glowing green side by side
/// on its front where the light inside shows through, parted by two upright mauve ribs that frame the taller middle pane
/// as a lancet; the rest of the bell is one plain dark tone. Four pointed mauve arms hang from inside its mouth in
/// mirrored pairs, so none crosses the window, each tip curled outward, the inner pair a gap apart and the outer pair
/// leaning well out, so they fan like a squid's. It has no thread tentacles: thin threads break into specks at board
/// size, and the arms already fill the space below. It hangs square to the viewer, every pair mirrored across the
/// screen, and leans its top toward the viewer as if drifting in. Everything is drawn in two flat tones but the light,
/// so nothing thin breaks into highlight specks. Elite armours the bell above the panes with one pale shell cap flaring
/// a little at its foot, and broadens the arms; champion sets a small lantern bud on the spire's tip, lit by one short
/// slit of dimmer green, so the window stays the one focal point.
/// </summary>
public static partial class Designs
{
    private static UnitBuild LuminescentPolype(Tier tier)
    {
        bool elite = tier >= Tier.Elite;
        const float hover = 1f;
        float height = elite ? 0.78f : 0.7f, radius = elite ? 0.25f : 0.22f, apex = hover + height;
        var u = new UnitBuild(new FloatRig(hover, apex, apex + 0.4f), UnitFaction.Ossuary)
            .Style(MaterialSlot.Energy, Ember("#82d83a"))
            .Style(MaterialSlot.Crystal, Ember("#53972b"))
            .Style(MaterialSlot.Hide, TwoTone.Of("#5d4e5a", 0.06f, 0.03f))
            .Style(MaterialSlot.Trim, TwoTone.Of("#9b6b8e", 0.08f, 0.01f))
            .Style(MaterialSlot.Armor, TwoTone.Of("#8b7f7a", 0.04f, 0.02f))
            .Scaled(tier.Size())
            .Tilt("body", Faceted.TowardViewer(15f));
        var bell = new LanternBell { Base = hover, Height = height, Radius = radius, Plates = elite ? MaterialSlot.Armor : null };
        u.With(bell, new OralArms { Seat = new Seat("body", Rot(0f, 90f - Faceted.Viewer)), Mouth = new Vector3(0, hover + (height * 0.06f), 0), Reach = 0.56f, Width = elite ? 0.065f : 0.055f });
        if (tier == Tier.Champion) PolypeCrown(u, bell, hover + height);
        return u;
    }

    /// <summary>
    /// Champion: a small lantern bud on the spire's tip, where the spire has narrowed to a pixel, so the bud stands as a bulb
    /// of its own on a pinched neck, lit by one short slit on the front in a dimmer green than the window, so it crowns the
    /// unit without competing with it: one spire, where a second bud beside it read as a pair of ears, and a bud seated
    /// lower runs on from the spire as one taller cone at board size.
    /// </summary>
    private static void PolypeCrown(UnitBuild u, LanternBell bell, float collar)
    {
        var bud = bell with { Seat = new Seat("crown", At(0, collar, 0)), Base = 0f, Height = 0.3f, Radius = 0.065f };
        u.With(bud with { Panes = V(0.25f, 0.6f), PaneWidth = 1f, Lit = 0f, Plates = null, Glow = MaterialSlot.Crystal });
    }
}
