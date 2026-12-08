using AstralBreach.Application.Snapshots;
using AstralBreach.Application.Tests.GoldenMaster;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Tests.RunCharacterization;

/// <summary>Opens a treasure vault: visits rotate between its item, its relic and its salvage cache.</summary>
internal sealed class VaultVisit(ExplorationContext context)
{
    private const int Options = 3;
    private int _visits = context.Run.RotationOffset;

    public void Play(RunSnapshot snapshot)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        VaultCacheSnapshot vault = RunPhaseState.Require(snapshot.PhaseState.Stops.ActiveVault, snapshot.Phase);
        RunRecorder recorder = context.Recorder;
        if (!vault.OfferedItemId.HasValue)
        {
            recorder.Refused($"vault item (none)", RunOperationError.VaultItemUnavailable, s => s.ClaimVaultItem());
        }

        if (!vault.OfferedRelicId.HasValue)
        {
            recorder.Refused($"vault relic (none)", RunOperationError.VaultRelicUnavailable, s => s.ClaimVaultRelic());
        }

        int option = _visits++ % Options;
        if (option == 0 && vault.OfferedItemId.HasValue)
        {
            recorder.Do($"vault item {vault.OfferedItemId}", s => s.ClaimVaultItem());
        }
        else if (option == 1 && vault.OfferedRelicId.HasValue)
        {
            recorder.Do($"vault relic {vault.OfferedRelicId}", s => s.ClaimVaultRelic());
        }
        else
        {
            recorder.Do($"vault salvage {vault.SalvageOffer}", s => s.ClaimVaultSalvageCache());
        }
    }
}
