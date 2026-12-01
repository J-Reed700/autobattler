using System.Globalization;
using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Tests.GoldenMaster;

/// <summary>How an autopiloted battle ended, in the form written to golden files.</summary>
internal sealed record BattleRecord(
    BattleOutcome Outcome,
    int FinalTick,
    int Pulses,
    int CommanderHp,
    Survivors Survivors,
    ulong FinalHash,
    ulong PulseBoundaryHash)
{
    public static BattleRecord Capture(BattleSession session, ulong pulseBoundaryHash)
    {
        ArgumentNullException.ThrowIfNull(session);
        BattleSnapshot snapshot = session.GetSnapshot();
        return new BattleRecord(
            snapshot.Flow.Outcome,
            snapshot.Flow.CurrentTick,
            snapshot.Flow.Pulse.Number,
            snapshot.Commander.CurrentHp,
            Survivors.Count(snapshot),
            session.ComputeStateHash(),
            pulseBoundaryHash);
    }

    public string Describe() => string.Create(
        CultureInfo.InvariantCulture,
        $"{Outcome} tick={FinalTick} pulses={Pulses} cmdHp={CommanderHp} alive=P{Survivors.Player}/E{Survivors.Enemy} " +
        $"hash={FinalHash:X16} pulseHashes={PulseBoundaryHash:X16}");
}
