using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Presentation;

/// <summary>
/// Disciplined 90/8/2 Monolith Tactical visual palette ("Astral Breach").
/// 90% matte carbon/slate architecture, 8% brushed brass brand accent, 2% muted semantic signals.
/// </summary>
public static class AstralPalette
{
    // ── Architectural Surfaces (90%) ────────────────────────────────────────
    public static readonly Color VoidBg = new(0.039f, 0.045f, 0.058f, 1.0f);         // #0A0B0F
    public static readonly Color SurfaceBase = new(0.059f, 0.068f, 0.088f, 0.96f);   // #0F1116
    public static readonly Color PanelBg = new(0.082f, 0.096f, 0.125f, 0.96f);       // #151820
    public static readonly Color SurfaceElevated = new(0.098f, 0.114f, 0.148f, 0.97f); // #191D26
    public static readonly Color SurfaceInset = new(0.043f, 0.050f, 0.066f, 0.96f);  // #0B0D11
    public static readonly Color SurfaceHover = new(0.122f, 0.142f, 0.184f, 0.98f);  // #1F242F

    // ── Structural Hairlines ────────────────────────────────────────────────
    public static readonly Color Hairline = new(0.155f, 0.182f, 0.232f, 0.95f);      // #272E3B
    public static readonly Color HairlineStrong = new(0.245f, 0.288f, 0.365f, 1.0f); // #3F495D
    public static readonly Color PanelBorder = new(0.185f, 0.218f, 0.278f, 0.95f);   // #2F3847

    // ── Studio Typography Hierarchy ─────────────────────────────────────────
    public static readonly Color TextPrimary = new(0.925f, 0.937f, 0.957f, 1.0f);    // #ECEFF4
    public static readonly Color TextSecondary = new(0.620f, 0.665f, 0.735f, 1.0f);  // #9EAABB
    public static readonly Color TextMuted = new(0.545f, 0.592f, 0.668f, 1.0f);      // #8B97AA
    public static readonly Color TextDim = new(0.390f, 0.432f, 0.502f, 1.0f);        // #636E80

    // ── Signature Brand Accent (8%) — Brushed Tactical Brass ────────────────
    public static readonly Color Gold = new(0.824f, 0.651f, 0.353f, 1.0f);           // #D2A65A
    public static readonly Color AccentBrass = Gold;
    public static readonly Color AccentBrassBright = new(0.902f, 0.745f, 0.471f, 1.0f); // #E6BE78
    public static readonly Color GlossaryLink = new(0.855f, 0.753f, 0.549f, 1.0f);   // #DAC08C
    public static readonly Color TextOnBrass = new(0.055f, 0.063f, 0.078f, 1.0f);    // #0E1014

    // ── Interactive Board Highlights ────────────────────────────────────────
    public static readonly Color BreachWarning = new(0.85f, 0.44f, 0.28f, 0.76f);

    // ── Buttons, Scrollbars, Shadows & Card States ──────────────────────────
    public static readonly Color GhostButtonBg = new(0.07f, 0.085f, 0.11f, 0.45f);
    public static readonly Color GhostButtonDisabledBg = new(0.04f, 0.05f, 0.07f, 0.35f);
    public static readonly Color GhostButtonDisabledText = new(0.38f, 0.42f, 0.48f, 0.55f);
    public static readonly Color ActionDisabledBg = new(0.055f, 0.064f, 0.082f, 0.72f);
    public static readonly Color ActionDisabledBorder = new(0.14f, 0.16f, 0.20f, 0.55f);
    public static readonly Color ActionDisabledText = new(0.42f, 0.46f, 0.54f, 0.65f);
    public static readonly Color ShadowAmbient = new(0.0f, 0.0f, 0.0f, 0.56f);
    public static readonly Color ShadowStrong = new(0.0f, 0.0f, 0.0f, 0.68f);
    public static readonly Color ShadowSoft = new(0.0f, 0.0f, 0.0f, 0.45f);
    public static readonly Color ShadowHover = new(0.0f, 0.0f, 0.0f, 0.48f);
    public static readonly Color ScrollTrack = new(0.05f, 0.06f, 0.08f, 0.55f);
    public static readonly Color ScrollGrabber = new(0.24f, 0.28f, 0.36f, 0.85f);
    public static readonly Color ScrollGrabberHover = new(0.38f, 0.44f, 0.54f, 0.95f);
    public static readonly Color BackdropScrim = new(0.02f, 0.02f, 0.04f, 1.0f);
    public static readonly Color CardShellResting = new(0.068f, 0.080f, 0.104f, 0.98f);
    public static readonly Color EnergyGemShortBg = new(0.227f, 0.094f, 0.118f, 1.0f);
    public static readonly Color EnergyOrbBg = new(0.11f, 0.09f, 0.05f, 0.96f);
    public static readonly Color BreachDepthBadge = new(1.00f, 0.56f, 0.22f, 1.0f);
    public static readonly Color CosmeticLockedTint = new(0.68f, 0.70f, 0.76f, 0.72f);
    public static readonly Color CardClosedTint = new(0.68f, 0.70f, 0.75f, 0.62f);

    // ── Surgical Semantic Signals (2%) — Desaturated & Harmonized ──────────
    public static readonly Color PlayerAccent = new(0.435f, 0.675f, 0.812f, 1.0f);   // Steel Ice #6FACCF
    public static readonly Color EnemyAccent = new(0.785f, 0.325f, 0.375f, 1.0f);    // Tactical Crimson #C85360
    public static readonly Color BossAccent = new(0.675f, 0.375f, 0.505f, 1.0f);     // Oxblood Plum #AC6081
    public static readonly Color HpGreen = new(0.355f, 0.685f, 0.525f, 1.0f);        // Tactical Sage #5BAF86
    public static readonly Color HpRed = new(0.765f, 0.310f, 0.355f, 1.0f);          // Alert Crimson #C34F5B
    public static readonly Color ShieldCyan = new(0.485f, 0.710f, 0.820f, 1.0f);     // Frosted Steel #7CB5D1
    public static readonly Color ManaBlue = new(0.455f, 0.575f, 0.765f, 1.0f);       // Slate Cobalt #7493C3
    public static readonly Color FluxViolet = new(0.585f, 0.495f, 0.735f, 1.0f);     // Muted Amethyst #957EBB

    // ── Restrained Faction Signature Hairlines ──────────────────────────────
    public static readonly Color ReefOrchid = new(0.665f, 0.455f, 0.560f, 1.0f);       // Muted Coral-Mauve #AA748F
    public static readonly Color ChronoEmerald = new(0.385f, 0.650f, 0.585f, 1.0f);    // Muted Verdigris #62A695
    public static readonly Color ForgeMoltenGold = new(0.95f, 0.72f, 0.22f, 1.0f);     // Starforged Molten Gold
    public static readonly Color EclipseViolet = new(0.76f, 0.48f, 0.98f, 1.0f);       // Twin Eclipse Violet-Amber
    public static readonly Color KineticCrimson = new(0.96f, 0.38f, 0.24f, 1.0f);      // Kinetic Vector Crimson-Orange

    // ── Polarity, Ascension & Armament Accents ──────────────────────────────
    public static readonly Color SolarAmber = new(0.95f, 0.72f, 0.25f, 1.0f);          // Solar Polarity Amber-Gold
    public static readonly Color UmbralViolet = new(0.68f, 0.46f, 0.96f, 1.0f);        // Umbral Polarity Twilight-Violet
    public static readonly Color TierApexGold = new(1.00f, 0.84f, 0.34f, 1.0f);        // Radiant Tier 3 Apex Gold
    public static readonly Color ArmamentWeapon = new(0.94f, 0.46f, 0.32f, 1.0f);      // Armament: Weapon
    public static readonly Color ArmamentArmor = new(0.42f, 0.74f, 0.86f, 1.0f);       // Armament: Armor
    public static readonly Color ArmamentAura = new(0.74f, 0.52f, 0.96f, 1.0f);        // Armament: Aura

    /// <summary>The void behind the wardrobe's turntable.</summary>
    public static readonly Color WardrobeStageBackdrop = new(0.040f, 0.046f, 0.064f, 1.0f);

    /// <summary>The cool ambient light on the wardrobe's turntable.</summary>
    public static readonly Color WardrobeStageAmbient = new(0.58f, 0.65f, 0.80f, 1.0f);

    /// <summary>The metal plinth the wardrobe's commander stands on.</summary>
    public static readonly Color WardrobeStagePlinth = new(0.08f, 0.09f, 0.13f, 1.0f);

    /// <summary>The red chevron that marks the commander's place on the star chart.</summary>
    public static readonly Color StarChartPinMarker = new(0.66f, 0.14f, 0.12f, 1.0f);

    /// <summary>The parchment glow around the star chart's commander marker, which keeps it legible over the chart's inks.</summary>
    public static readonly Color StarChartPinHalo = new(0.95f, 0.89f, 0.74f, 0.90f);

    /// <summary>The scrim every modal lays over the screen behind it.</summary>
    public static readonly Color ModalScrim = new(0.015f, 0.018f, 0.028f, 0.82f);

    /// <summary>The signature color of the faction tagged <paramref name="factionTag"/>; neutral cards take gold.</summary>
    /// <exception cref="ArgumentOutOfRangeException">The tag names no faction.</exception>
    public static Color ForFaction(FactionTag factionTag) => factionTag switch
    {
        FactionTag.Neutral => Gold,
        FactionTag.Aegis => PlayerAccent,
        FactionTag.Ossuary => ReefOrchid,
        FactionTag.Chrono => ChronoEmerald,
        FactionTag.Forge => ForgeMoltenGold,
        FactionTag.Eclipse => EclipseViolet,
        FactionTag.Kinetic => KineticCrimson,
        _ => throw new ArgumentOutOfRangeException(nameof(factionTag), factionTag, "Not a faction tag.")
    };

    /// <summary>The one color <paramref name="trait"/> takes on every screen: its glossary badge, its synergy row, its standee's rim.</summary>
    /// <exception cref="ArgumentOutOfRangeException">The trait is not a unit trait.</exception>
    public static Color ForTrait(UnitTrait trait) => trait switch
    {
        UnitTrait.Aegis => PlayerAccent,
        UnitTrait.Flux => FluxViolet,
        UnitTrait.Swarm => ReefOrchid,
        UnitTrait.Blight => ForStatus(StatusType.Blight),
        UnitTrait.Chrono => ChronoEmerald,
        UnitTrait.Reaper => EnemyAccent,
        UnitTrait.Forge => ForgeMoltenGold,
        UnitTrait.Eclipse => EclipseViolet,
        UnitTrait.Kinetic => KineticCrimson,
        _ => throw new ArgumentOutOfRangeException(nameof(trait), trait, "Not a unit trait.")
    };

    public static Color ForArmamentSlot(ArmamentSlot slot) => slot switch
    {
        ArmamentSlot.Augment => ForCardType(CardType.Augment),
        ArmamentSlot.Weapon => ArmamentWeapon,
        ArmamentSlot.Plating => ArmamentArmor,
        ArmamentSlot.Module => ArmamentAura,
        _ => throw new ArgumentOutOfRangeException(nameof(slot), slot, "The slot has no color.")
    };

    public static Color ForCardType(CardType type) => type switch
    {
        CardType.Unit => new Color(0.435f, 0.645f, 0.775f, 1.0f),    // Steel Ice
        CardType.Order => new Color(0.595f, 0.505f, 0.725f, 1.0f),   // Muted Amethyst
        CardType.Augment => new Color(0.805f, 0.640f, 0.365f, 1.0f), // Brushed Brass
        CardType.Banner => new Color(0.395f, 0.655f, 0.545f, 1.0f),  // Tactical Sage
        _ => throw new ArgumentOutOfRangeException(nameof(type), type, "Not a card type.")
    };

    public static Color ForCardType(CardType type, ArmamentSlot? augmentSlot) =>
        augmentSlot is { } slot ? ForArmamentSlot(slot) : ForCardType(type);

    public static Color ForStatus(StatusType status) => status switch
    {
        StatusType.PlasmaBurn => new Color(0.845f, 0.505f, 0.305f, 1.0f),
        StatusType.RiftBleed => new Color(0.785f, 0.325f, 0.385f, 1.0f),
        StatusType.Stasis => new Color(0.495f, 0.715f, 0.825f, 1.0f),
        StatusType.Overload => new Color(0.835f, 0.715f, 0.365f, 1.0f),
        StatusType.Blight => new Color(0.515f, 0.705f, 0.415f, 1.0f),
        _ => throw new ArgumentOutOfRangeException(nameof(status), status, "Not a status.")
    };

    /// <summary>Returns <paramref name="color"/> with its alpha replaced by <paramref name="alpha"/>.</summary>
    public static Color WithAlpha(Color color, float alpha) => new(color.R, color.G, color.B, alpha);

    /// <summary>Returns <paramref name="color"/> with RGB channels multiplied by <paramref name="scale"/> and alpha set to <paramref name="alpha"/>.</summary>
    public static Color ScaleRgb(Color color, float scale, float alpha) =>
        new(color.R * scale, color.G * scale, color.B * scale, alpha);

    /// <summary>Linearly blends RGB channels from <paramref name="from"/> toward <paramref name="to"/> with explicit <paramref name="alpha"/>.</summary>
    public static Color Blend(Color from, Color to, float weight, float alpha) => new(
        Mathf.Lerp(from.R, to.R, weight),
        Mathf.Lerp(from.G, to.G, weight),
        Mathf.Lerp(from.B, to.B, weight),
        alpha);
}
