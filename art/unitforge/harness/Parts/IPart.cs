/// <summary>
/// A reusable piece of a unit, drawn once and attached to any build: a head, a face, a helm, a weapon, a cape. Parts are
/// drawn where they belong on the standard rig and expose their seat, size, materials and options as properties, so a new
/// creature is mostly a new composition of existing parts.
/// </summary>
public interface IPart
{
    /// <summary>Adds the part's shapes and face marks to <paramref name="u"/>.</summary>
    void Attach(UnitBuild u);
}
