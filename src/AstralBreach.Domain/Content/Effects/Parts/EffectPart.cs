namespace AstralBreach.Domain.Content.Effects.Parts;

/// <summary>
/// Any piece of an effect: a step, target selector, action, amount or rider. Each kind is its own record
/// holding exactly the values it uses. A piece built from other pieces lists them in Parts, each named by its
/// field, so a check can visit every piece of an effect, and say where it sits, without knowing each kind.
/// </summary>
public abstract record EffectPart
{
    public virtual IEnumerable<NamedPart> Parts => [];

    /// <summary>The unit definitions this part names, each with its field, so a check can confirm each exists.</summary>
    public virtual IEnumerable<NamedUnit> UnitsNamed => [];

    /// <summary>This part, then every part inside it, depth first.</summary>
    public IEnumerable<EffectPart> Flatten() => Parts.SelectMany(child => child.Part.Flatten()).Prepend(this);

    /// <summary>
    /// This part named <paramref name="path"/>, then every part inside it named by its path from there, such as
    /// <c>path.Actions[1].Amount</c>, depth first.
    /// </summary>
    public IEnumerable<NamedPart> FlattenAt(string path) =>
        Parts.SelectMany(child => child.Part.FlattenAt($"{path}.{child.Name}")).Prepend(new NamedPart(path, this));
}
