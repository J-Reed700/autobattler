using AstralBreach.Application.Tests.Persistence.GeneratedSaves;

namespace AstralBreach.Application.Tests.Persistence.SaveSweep;

/// <summary>One swept run: how it starts, and how it is played.</summary>
internal sealed record SweepRun(RecordedRun Start, SweepPolicy Policy)
{
    public override string ToString() =>
        $"{Start.Commander} {Start.Mode} seed 0x{Start.Seed:X} depth {Start.BreachDepth} rotation {Start.RotationOffset}" +
        $"{(Start.SeeksApexFights ? " seeking apex fights" : "")}, played {Policy}";
}
