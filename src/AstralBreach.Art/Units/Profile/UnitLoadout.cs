namespace AstralBreach.Art.Units.Profile;

/// <summary>What a unit carries and wears.</summary>
public sealed record UnitLoadout(WeaponKind MainHand, OffHandKind OffHand, HeadKind Head, BackKind Back);
