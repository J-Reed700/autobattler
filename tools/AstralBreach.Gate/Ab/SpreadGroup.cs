namespace AstralBreach.Gate.Ab;

/// <summary>The fights of one mode, act and tier, across every commander.</summary>
internal sealed record SpreadGroup(string Mode, string Act, string Tier)
{
    public override string ToString() => $"{Mode} / act {Act} / {Tier}";
}
