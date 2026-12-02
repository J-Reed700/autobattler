namespace AstralBreach.Client.Tests.Scenes.UI.Barks;

/// <summary>A random source that fails any draw that asks it for a pick, for the draws that must never need one.</summary>
internal sealed class UnusedRandom : Random
{
    public override int Next(int maxValue) => throw new InvalidOperationException("This draw should not have asked for a random pick.");
}
