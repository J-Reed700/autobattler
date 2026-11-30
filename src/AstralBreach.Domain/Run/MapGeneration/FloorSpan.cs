namespace AstralBreach.Domain.Run.MapGeneration;

/// <summary>The floors from <see cref="First"/> to <see cref="Last"/>, both included.</summary>
internal readonly record struct FloorSpan(int First, int Last)
{
    public IEnumerable<int> Floors() => Enumerable.Range(First, Last - First + 1);
}
