using System.Collections.Immutable;

namespace AstralBreach.Art.Units.Profile;

/// <summary>Reads a unit id and decides its <see cref="UnitArtProfile"/>.</summary>
public static class UnitProfileResolver
{
    private const string CommanderPrefix = "commander_";
    private const string BossPrefix = "boss_";
    private static readonly ImmutableArray<string> HeroWords = ["sovereign", "archon", "valkyrie"];
    private static readonly ImmutableArray<HeadKind> DefaultHeadPool = [HeadKind.Visor, HeadKind.Crested, HeadKind.Horned];

    public static UnitArtProfile Resolve(string unitDefId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(unitDefId);
        string id = unitDefId.Trim().ToLowerInvariant();
        uint seed = StableHash.Of(id);
        StructureKind? structure = UnitKeywords.Structures.Match(id);
        BodyPlan plan = structure.HasValue ? BodyPlan.Structure : UnitKeywords.Plans.Match(id) ?? BodyPlan.Humanoid;
        bool commander = id.StartsWith(CommanderPrefix, StringComparison.Ordinal);
        bool boss = id.StartsWith(BossPrefix, StringComparison.Ordinal);
        return new UnitArtProfile(
            Faction: UnitKeywords.Factions.Match(id) ?? UnitFaction.Neutral,
            Plan: plan,
            Loadout: ResolveLoadout(id, plan, seed),
            Structure: structure ?? StructureKind.Pylon,
            Scale: boss ? 1.25f : IsHero(id) ? 1.1f : 1f,
            Bulk: plan is BodyPlan.Heavy or BodyPlan.Armoured ? 0.75f + (StableHash.Unit(seed, 1) * 0.25f) : StableHash.Unit(seed, 1) * 0.5f,
            Seed: seed)
        {
            IsCommander = commander,
            IsBoss = boss,
            Flyer = UnitKeywords.FlyerRoles.Match(id) ?? FlyerRole.Drone,
            Insect = UnitKeywords.InsectRoles.Match(id) ?? InsectRole.Hunter,
        };
    }

    private static UnitLoadout ResolveLoadout(string id, BodyPlan plan, uint seed)
    {
        WeaponKind weapon = UnitKeywords.Weapons.Match(id) ?? DefaultWeapon(plan, seed);
        HeadKind head = UnitKeywords.Heads.Match(id) ?? DefaultHeadPool[(int)(StableHash.Of(seed, 2) % (uint)DefaultHeadPool.Length)];
        return new UnitLoadout(
            MainHand: weapon,
            OffHand: UnitKeywords.OffHands.Match(id) ?? OffHandKind.None,
            Head: head,
            Back: UnitKeywords.Backs.Match(id) ?? BackKind.None);
    }

    private static WeaponKind DefaultWeapon(BodyPlan plan, uint seed) => plan switch
    {
        BodyPlan.Beast or BodyPlan.Insectoid or BodyPlan.Serpent => WeaponKind.Claws,
        BodyPlan.Heavy => WeaponKind.Gauntlets,
        BodyPlan.Armoured => (StableHash.Of(seed, 3) % 3) switch
        {
            0 => WeaponKind.Hammer,
            1 => WeaponKind.Greatsword,
            2 => WeaponKind.Gauntlets,
            _ => throw new InvalidOperationException("Unexpected weapon modulo value."),
        },
        BodyPlan.Flyer or BodyPlan.Structure => WeaponKind.None,
        BodyPlan.Humanoid => (StableHash.Of(seed, 3) % 3) switch
        {
            0 => WeaponKind.Sword,
            1 => WeaponKind.Carbine,
            2 => WeaponKind.Lance,
            _ => throw new InvalidOperationException("Unexpected weapon modulo value."),
        },
        _ => throw new ArgumentOutOfRangeException(nameof(plan), plan, "Unsupported body plan."),
    };

    /// <summary>Named heroes ("seraphina_solar_vanguard") and apex units get a little extra presence.</summary>
    private static bool IsHero(string id) =>
        id.StartsWith(CommanderPrefix, StringComparison.Ordinal) || id.Count(c => c == '_') >= 2 && HeroWords.Any(word => IdWords.Contains(id, word));
}
