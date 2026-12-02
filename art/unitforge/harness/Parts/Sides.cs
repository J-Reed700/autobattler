/// <summary>Which of a pair of limbs a limb part is drawn on: a single heavy gauntlet, or both greaves.</summary>
[Flags]
public enum Sides
{
    /// <summary>Neither limb.</summary>
    None = 0,

    /// <summary>The unit's left limb, drawn as authored on the <c>.L</c> bone.</summary>
    Left = 1,

    /// <summary>The unit's right limb, the left drawing mirrored onto the <c>.R</c> bone.</summary>
    Right = 2,

    Both = Left | Right,
}
