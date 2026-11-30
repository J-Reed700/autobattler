using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content.Effects.Amounts;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Combat.Abilities.Execution.Amounts;

/// <summary>
/// The base amount plus a bonus for each forge the source's living allies hold. Allies that hold none but include
/// a Forge unit count as one forge.
/// </summary>
internal sealed class PlusPerForgeAmountRule : AmountRule<PlusPerForgeAmount>
{
    protected override int Evaluate(PlusPerForgeAmount amount, StepRun run, Unit target) =>
        run.Evaluate(amount.Base, target) + (Forges(run) * amount.BonusPerForge);

    private static int Forges(StepRun run)
    {
        IReadOnlyList<Unit> allies = run.Battle.GetAliveUnits(run.Context.SourceFaction);
        int forges = allies.Sum(ally => ally.ForgeCount);
        bool hasForgeUnit = allies.Any(ally => ally.Definition.Traits?.Contains(UnitTrait.Forge) == true);
        return forges == 0 && hasForgeUnit ? 1 : forges;
    }
}
