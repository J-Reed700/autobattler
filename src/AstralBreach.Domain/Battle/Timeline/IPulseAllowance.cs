namespace AstralBreach.Domain.Battle.Timeline;

/// <summary>Something the battle allows only so often in one pulse, and allows afresh when the next pulse starts.</summary>
internal interface IPulseAllowance
{
    void BeginPulse();
}
