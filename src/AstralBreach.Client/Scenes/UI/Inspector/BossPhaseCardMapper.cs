using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Content;

namespace AstralBreach.Client.Scenes.UI.Inspector;

/// <summary>Maps a boss unit's defined phases into dossier sub-cards highlighting which phase is already active.</summary>
internal static class BossPhaseCardMapper
{
    public static IReadOnlyList<DossierSubCardModel> Map(UnitSnapshot unit, UnitDefinition definition)
    {
        IReadOnlyList<BossPhaseDefinition> phases = definition.Kit.Phases;
        if (phases.Count == 0)
        {
            return [];
        }

        BossPhaseSnapshot current = unit.Condition.BossPhase
            ?? throw new InvalidOperationException($"Boss unit '{definition.Id.Value}' defines phases but its snapshot carries no BossPhase.");
        int currentPhaseNumber = current.PhaseNumber;
        var cards = new List<DossierSubCardModel>(phases.Count);
        for (int i = 0; i < phases.Count; i++)
        {
            int phaseNumber = i + 2;
            bool isActive = currentPhaseNumber >= phaseNumber;
            BossPhaseDefinition phase = phases[i];
            cards.Add(DossierSubCardModel.Titled(
                BossPhaseText.CardTitle(phaseNumber, phase, isActive),
                BossPhaseText.CardBody(phase),
                isActive ? AstralPalette.EnemyAccent : AstralPalette.BossAccent));
        }

        return cards;
    }
}
