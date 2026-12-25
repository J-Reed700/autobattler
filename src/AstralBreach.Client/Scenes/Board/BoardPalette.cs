using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.Board;

/// <summary>
/// The colors only the battle board uses: its scene, act themes, effects and overlay. Colors the rest of the client
/// shares come from <see cref="AstralPalette"/>.
/// </summary>
internal static class BoardPalette
{
    // Scene
    public static readonly Color VoidBackground = new(0x06 / 255.0f, 0x08 / 255.0f, 0x12 / 255.0f, 1.0f);
    public static readonly Color AmbientLight = new(0.15f, 0.18f, 0.30f, 1.0f);
    public static readonly Color Fog = new(0x0C / 255.0f, 0x10 / 255.0f, 0x24 / 255.0f, 1.0f);
    public static readonly Color StarlightKey = new(0.84f, 0.90f, 1.0f, 1.0f);
    public static readonly Color EnemyCrimsonRim = new(0.94f, 0.26f, 0.58f, 1.0f);
    public static readonly Color EmberGlow = new(0.48f, 0.86f, 1.0f, 0.72f);
    public static readonly Color EmberSprite = new(0.58f, 0.90f, 1.0f, 0.55f);
    public static readonly Color MonolithBody = new(0.045f, 0.055f, 0.095f, 1.0f);
    public static readonly Color PedestalObsidian = new(0.055f, 0.065f, 0.105f, 1.0f);
    public static readonly Color CriticalFlash = new(1.0f, 0.88f, 0.35f, 1.0f);
    public static readonly Color TransparentWhite = new(1.0f, 1.0f, 1.0f, 0.0f);
    public static readonly Color EmberGlowShoulder = new(1.0f, 1.0f, 1.0f, 0.35f);
    public static readonly Color AuraGlowShoulder = new(1.0f, 1.0f, 1.0f, 0.42f);
    public static readonly Color StandeeContactShadow = new(0.01f, 0.01f, 0.02f, 0.62f);

    // Hex slabs by starting zone: the slab's face, then its glowing edge
    public static readonly Color PlayerZoneBase = new(0.06f, 0.11f, 0.20f, 1.0f);
    public static readonly Color PlayerZoneEdge = new(0.18f, 0.56f, 0.82f, 1.0f);
    public static readonly Color EnemyZoneBase = new(0.16f, 0.06f, 0.11f, 1.0f);
    public static readonly Color EnemyZoneEdge = new(0.68f, 0.22f, 0.36f, 1.0f);
    public static readonly Color NeutralZoneBase = new(0.08f, 0.08f, 0.14f, 1.0f);
    public static readonly Color NeutralZoneEdge = new(0.36f, 0.30f, 0.56f, 1.0f);
    public static readonly Color ColossalFootprintBase = new(0.24f, 0.06f, 0.09f, 1.0f);
    public static readonly Color ColossalFootprintEdge = new(0.96f, 0.52f, 0.18f, 1.0f);

    // The key light each battle polarity warms or cools the act's key light toward
    public static readonly Color SolarKeyTint = new(1.0f, 0.84f, 0.54f, 1.0f);
    public static readonly Color UmbralKeyTint = new(0.68f, 0.72f, 1.0f, 1.0f);

    // Act 1: Astral Perimeter (sky shader palettes are RGB vectors)
    public static readonly Vector3 PerimeterSkyIndigo = new(0.055f, 0.075f, 0.195f);
    public static readonly Vector3 PerimeterSkyViolet = new(0.240f, 0.105f, 0.420f);
    public static readonly Vector3 PerimeterSkyCyan = new(0.095f, 0.440f, 0.660f);

    // Act 2: Sunken Forge-Spire
    public static readonly Vector3 ForgeSpireSkyIndigo = new(0.14f, 0.06f, 0.03f);
    public static readonly Vector3 ForgeSpireSkyViolet = new(0.48f, 0.14f, 0.05f);
    public static readonly Vector3 ForgeSpireSkyCyan = new(0.95f, 0.56f, 0.14f);
    public static readonly Color ForgeSpireKey = new(1.0f, 0.86f, 0.72f, 1.0f);
    public static readonly Color ForgeSpirePlayerRim = new(1.0f, 0.62f, 0.20f, 1.0f);
    public static readonly Color ForgeSpireEnemyRim = new(0.96f, 0.30f, 0.12f, 1.0f);
    public static readonly Color ForgeSpireLeftRunes = new(1.0f, 0.50f, 0.14f, 1.0f);
    public static readonly Color ForgeSpireRightRunes = new(0.95f, 0.34f, 0.08f, 1.0f);

    // Act 3: Singularity Sanctum
    public static readonly Vector3 SanctumSkyIndigo = new(0.07f, 0.02f, 0.14f);
    public static readonly Vector3 SanctumSkyViolet = new(0.42f, 0.08f, 0.55f);
    public static readonly Vector3 SanctumSkyCyan = new(0.95f, 0.72f, 0.24f);
    public static readonly Color SanctumKey = new(0.92f, 0.84f, 1.0f, 1.0f);
    public static readonly Color SanctumPlayerRim = new(0.76f, 0.36f, 1.0f, 1.0f);
    public static readonly Color SanctumEnemyRim = new(0.98f, 0.76f, 0.28f, 1.0f);
    public static readonly Color SanctumLeftRunes = new(0.98f, 0.76f, 0.26f, 1.0f);
    public static readonly Color SanctumRightRunes = new(0.76f, 0.36f, 1.0f, 1.0f);

    // Act 4: Mythic Breach
    public static readonly Vector3 MythicSkyIndigo = new(0.11f, 0.02f, 0.05f);
    public static readonly Vector3 MythicSkyViolet = new(0.56f, 0.08f, 0.16f);
    public static readonly Vector3 MythicSkyCyan = new(1.00f, 0.64f, 0.18f);
    public static readonly Color MythicKey = new(1.0f, 0.88f, 0.82f, 1.0f);
    public static readonly Color MythicPlayerRim = new(0.98f, 0.74f, 0.26f, 1.0f);
    public static readonly Color MythicEnemyRim = new(1.0f, 0.20f, 0.28f, 1.0f);
    public static readonly Color MythicLeftRunes = new(1.0f, 0.70f, 0.22f, 1.0f);
    public static readonly Color MythicRightRunes = new(1.0f, 0.22f, 0.26f, 1.0f);

    // Act 5: The Void Dimension
    public static readonly Vector3 VoidSkyIndigo = new(0.03f, 0.01f, 0.09f);
    public static readonly Vector3 VoidSkyViolet = new(0.36f, 0.04f, 0.58f);
    public static readonly Vector3 VoidSkyMagenta = new(0.88f, 0.16f, 0.78f);
    public static readonly Color VoidKey = new(0.86f, 0.78f, 1.0f, 1.0f);
    public static readonly Color VoidPlayerRim = new(0.24f, 0.88f, 1.0f, 1.0f);
    public static readonly Color VoidEnemyRim = new(0.94f, 0.22f, 0.82f, 1.0f);
    public static readonly Color VoidLeftRunes = new(0.32f, 0.90f, 1.0f, 1.0f);
    public static readonly Color VoidRightRunes = new(0.92f, 0.20f, 0.84f, 1.0f);

    // Effects
    public static readonly Color BioLime = new(0.55f, 1.0f, 0.35f, 1.0f);
    public static readonly Color PlasmaBurnBurst = new(1.0f, 0.45f, 0.12f, 1.0f);
    public static readonly Color BlightBurst = new(0.24f, 0.94f, 0.36f, 1.0f);
    public static readonly Color OverloadBurst = new(0.76f, 0.36f, 1.0f, 1.0f);
    public static readonly Color RiftBleedBurst = new(0.95f, 0.14f, 0.28f, 1.0f);
    public static readonly Color StasisBurst = new(0.35f, 0.88f, 1.0f, 1.0f);

    // Overlay
    public static readonly Color BreachBadgeFill = new(0.18f, 0.06f, 0.04f, 0.86f);
    public static readonly Color IntentAbilityArc = new(1.0f, 0.55f, 0.18f, 0.90f);
    public static readonly Color IntentAttackArc = new(0.96f, 0.28f, 0.36f, 0.82f);
    public static readonly Color IntentGuardArc = new(0.24f, 0.86f, 0.98f, 0.88f);
    public static readonly Color IntentHuntArc = new(1.0f, 0.18f, 0.42f, 0.94f);
    public static readonly Color IntentThreatArc = new(1.0f, 0.68f, 0.20f, 0.90f);
    public static readonly Color IntentBadgeFill = new(0.10f, 0.04f, 0.06f, 0.90f);
    public static readonly Color TierStarsFill = new(0.06f, 0.05f, 0.03f, 0.90f);
    public static readonly Color TelemetryPlate = new(0.03f, 0.04f, 0.08f, 0.84f);
    public static readonly Color TelemetryPlateBorder = new(0.10f, 0.14f, 0.22f, 0.85f);
    public static readonly Color TelemetryTrack = new(0.08f, 0.09f, 0.14f, 0.95f);
    public static readonly Color SegmentTickMinor = new(0.02f, 0.03f, 0.06f, 0.62f);
    public static readonly Color SegmentTickMajor = new(0.01f, 0.02f, 0.04f, 0.88f);
    public static readonly Color IncomingDamageFill = new(1.0f, 0.22f, 0.26f, 1.0f);
    public static readonly Color IncomingDamageCap = new(1.0f, 0.72f, 0.35f, 0.92f);
    public static readonly Color LethalBadgeFill = new(0.24f, 0.04f, 0.06f, 0.94f);
    public static readonly Color LethalBadgeBorder = new(1.0f, 0.32f, 0.36f, 0.95f);
    public static readonly Color LethalBadgeText = new(1.0f, 0.78f, 0.78f, 1.0f);

    /// <summary>The spark color of a status landing on a unit.</summary>
    public static Color ForStatusBurst(StatusType status) => status switch
    {
        StatusType.PlasmaBurn => PlasmaBurnBurst,
        StatusType.Blight => BlightBurst,
        StatusType.Overload => OverloadBurst,
        StatusType.RiftBleed => RiftBleedBurst,
        StatusType.Stasis => StasisBurst,
        _ => throw new ArgumentOutOfRangeException(nameof(status), status, "The status has no burst color.")
    };
}
