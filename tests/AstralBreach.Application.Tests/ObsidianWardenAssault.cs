using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Tests;

/// <summary>
/// A scripted player that fights the Obsidian Warden: Bulwarks guard Vaelis, a support unit stands beside him, and
/// every Command phase ends by firing every affordable Orbital Lance at the boss (or Stasis Bolt when no Lance can
/// be played). It asserts only that the script can be followed (each clash pulse it starts does start, every tick
/// it advances succeeds, the player has exactly one commander); the test judges the outcome. Cards that cannot be
/// afforded or have no open hex are skipped, as a hurried player would.
/// </summary>
internal sealed class ObsidianWardenAssault
{
    private const int CommanderWoundedBelowHp = 65;

    private readonly BattleDriver _battle;
    private readonly UnitDefId _bulwarkDefId = new("aegis_bulwark");
    private readonly UnitDefId _pylonDefId = new("hardlight_pylon");
    private readonly UnitDefId _batteryDefId = new("flux_battery");
    private readonly CardDefId _siphonDefId = new("card_siphon_surge");
    private readonly CardDefId _domeDefId = new("card_aegis_dome");
    private readonly CardDefId _lanceDefId = new("card_orbital_lance");
    private readonly CardDefId _stasisDefId = new("card_stasis_bolt");

    public ObsidianWardenAssault(BattleDriver battle)
    {
        _battle = battle;
    }

    public UnitDefId BossDefId { get; } = new("obsidian_warden");

    /// <summary>Plays up to <paramref name="maxPulses"/> pulses, or until the battle is decided.</summary>
    public void Fight(int maxPulses)
    {
        for (int pulse = 0; pulse < maxPulses; pulse++)
        {
            if (IsDecided())
            {
                return;
            }

            if (_battle.Snapshot().Flow.Phase == BattlePhase.Command)
            {
                PlayCommandPhase();
                if (IsDecided())
                {
                    return;
                }

                _battle.StartClashPulse();
            }

            AdvanceThroughClashPulse();
        }
    }

    private bool IsDecided() => _battle.Snapshot().Flow.Outcome != BattleOutcome.InProgress;

    private void AdvanceThroughClashPulse()
    {
        _battle.AdvanceTicksUntil(
            BattleAggregate.DefaultPulseDurationTicks,
            () => _battle.Snapshot().Flow.Outcome != BattleOutcome.InProgress);
    }

    private void PlayCommandPhase()
    {
        DeployOrPromoteBulwark();
        DeploySupportBesideCommander();
        ShieldCommanderWithDomeWhenHurt();
        SiphonBossMana();
        FireAtBoss();
    }

    /// <summary>Deploys or promotes a Bulwark so one guards Vaelis against Void Assassin and the frontline holds.</summary>
    private void DeployOrPromoteBulwark()
    {
        BattleSnapshot snapshot = _battle.Snapshot();
        CardSnapshot? card = AffordableCard(snapshot, c => c.Payload.DeployUnitDefId == _bulwarkDefId);
        if (card is null)
        {
            return;
        }

        List<UnitSnapshot> bulwarks = snapshot.Battlefield.Units
            .Where(u => u.Faction == Faction.Player && u.Profile.DefId == _bulwarkDefId)
            .ToList();

        HexCoord target = bulwarks.Count switch
        {
            0 => HexCoord.FromOffset(1, 2),
            1 => OpenHexBesideCommander(snapshot) ?? bulwarks[0].Position,
            _ => bulwarks[0].Position
        };
        _battle.Play(card, target);
    }

    private void DeploySupportBesideCommander()
    {
        BattleSnapshot snapshot = _battle.Snapshot();
        CardSnapshot? card = AffordableCard(
            snapshot,
            c => c.Payload.DeployUnitDefId == _pylonDefId || c.Payload.DeployUnitDefId == _batteryDefId);
        if (card is null)
        {
            return;
        }

        HexCoord? openHex = OpenHexBesideCommander(snapshot);
        if (openHex.HasValue)
        {
            _battle.Play(card, openHex.Value);
        }
    }

    private void ShieldCommanderWithDomeWhenHurt()
    {
        BattleSnapshot snapshot = _battle.Snapshot();
        UnitSnapshot commander = BattleSnapshotLookup.PlayerCommander(snapshot);
        if (commander.Condition.CurrentHp >= CommanderWoundedBelowHp)
        {
            return;
        }

        CardSnapshot? dome = AffordableCard(snapshot, c => c.DefId == _domeDefId);
        if (dome is not null)
        {
            _battle.Play(dome, commander.Position);
        }
    }

    private void SiphonBossMana()
    {
        BattleSnapshot snapshot = _battle.Snapshot();
        UnitSnapshot? boss = Boss(snapshot);
        CardSnapshot? siphon = AffordableCard(snapshot, c => c.DefId == _siphonDefId);
        if (boss is not null && siphon is not null)
        {
            _battle.Play(siphon, boss.Position);
        }
    }

    /// <summary>Fires every affordable Orbital Lance at the boss, or Stasis Bolt when no Lance can be played.</summary>
    private void FireAtBoss()
    {
        bool firedLance = false;
        while (!IsDecided())
        {
            BattleSnapshot snapshot = _battle.Snapshot();
            UnitSnapshot? boss = Boss(snapshot);
            CardSnapshot? lance = boss is not null ? AffordableCard(snapshot, c => c.DefId == _lanceDefId) : null;
            if (boss is null || lance is null)
            {
                break;
            }

            _battle.Play(lance, boss.Position);
            firedLance = true;
        }

        if (firedLance || IsDecided())
        {
            return;
        }

        BattleSnapshot fallbackSnapshot = _battle.Snapshot();
        UnitSnapshot? targetBoss = Boss(fallbackSnapshot);
        CardSnapshot? stasis = targetBoss is not null ? AffordableCard(fallbackSnapshot, c => c.DefId == _stasisDefId) : null;
        if (targetBoss is not null && stasis is not null)
        {
            _battle.Play(stasis, targetBoss.Position);
        }
    }

    private UnitSnapshot? Boss(BattleSnapshot snapshot) =>
        snapshot.Battlefield.Units.FirstOrDefault(u => u.Profile.DefId == BossDefId);

    /// <summary>The first card in hand matching <paramref name="matches"/>, or null when there is none or it costs more Energy than is left.</summary>
    private static CardSnapshot? AffordableCard(BattleSnapshot snapshot, Func<CardSnapshot, bool> matches)
    {
        CardSnapshot? card = snapshot.Deck.Hand.FirstOrDefault(matches);
        return card is not null && card.Cost.HasEnoughEnergy ? card : null;
    }

    private HexCoord? OpenHexBesideCommander(BattleSnapshot snapshot) =>
        BattleSnapshotLookup.PlayerCommander(snapshot).Position.GetNeighbors()
            .Where(_battle.Session.IsValidPlayerDeployHex)
            .Select(hex => (HexCoord?)hex)
            .FirstOrDefault();
}
