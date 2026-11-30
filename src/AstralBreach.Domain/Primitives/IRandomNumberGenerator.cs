namespace AstralBreach.Domain.Primitives;

public interface IRandomNumberGenerator
{
    ulong State { get; }
    int NextInt(int maxExclusive);
    int NextInt(int minInclusive, int maxExclusive);
    double NextDouble();
    void Shuffle<T>(IList<T> items);
}
