using AstralBreach.Application.Ports;
using AstralBreach.Application.Validation;

namespace AstralBreach.Application.Tests;

/// <summary>
/// Each side's Swarm synergy leaves its own summon where one of the side's units falls: the unit units.json marks
/// <c>swarmSummonFor</c> that side. The content validator reports a side with none, or with more than one, naming it.
/// </summary>
public sealed class SwarmSummonContentTests
{
    [Fact]
    public void UnitsWithNoSummonMarkedForTheEnemyReportItMissing()
    {
        ContentValidationReport report = ContentEdits.ValidateEdited("units.json enemy_swarm_mite remove /swarmSummonFor");

        Assert.Equal(
            ["MissingSwarmSummon at units.json: Units: 'Enemy'"],
            report.Problems.Select(problem => problem.ToString()));
    }

    [Fact]
    public void UnitsWithNoSummonMarkedForThePlayerReportItMissing()
    {
        ContentValidationReport report = ContentEdits.ValidateEdited("units.json bone_drone remove /swarmSummonFor");

        Assert.Equal(
            ["MissingSwarmSummon at units.json: Units: 'Player'"],
            report.Problems.Select(problem => problem.ToString()));
    }

    [Fact]
    public void AnotherUnitMarkedForASideReportsTheSecondOneAsADuplicate()
    {
        ContentValidationReport report = ContentEdits.ValidateEdited("units.json bone_drone set /swarmSummonFor \"enemy\"");

        Assert.Equal(
            [
                "DuplicateSwarmSummon at units.json: Units[enemy_swarm_mite]: 'Enemy'",
                "MissingSwarmSummon at units.json: Units: 'Player'",
            ],
            report.Problems.Select(problem => problem.ToString()).Order(StringComparer.Ordinal));
    }

    [Fact]
    public void TheRealContentMarksExactlyOneSummonForEachSide()
    {
        ContentValidationReport report = ContentEdits.ValidateEdited("units.json bone_drone set /swarmSummonFor \"player\"");

        Assert.DoesNotContain(report.Problems, problem => problem.Kind is ContentProblemKind.MissingSwarmSummon or ContentProblemKind.DuplicateSwarmSummon);
    }
}
