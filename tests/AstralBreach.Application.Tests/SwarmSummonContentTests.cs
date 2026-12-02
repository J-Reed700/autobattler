using AstralBreach.Application.Ports;
using AstralBreach.Application.Validation;

namespace AstralBreach.Application.Tests;

/// <summary>
/// Each side's Swarm synergy leaves its own summon where one of the side's units falls, the player's a bone drone
/// and the enemy's a mite, so the content validator reports units.json without either, naming the side.
/// </summary>
public sealed class SwarmSummonContentTests
{
    [Fact]
    public void UnitsWithoutTheEnemysMiteReportItsSwarmSummonMissing()
    {
        ContentValidationReport report = ContentEdits.ValidateEdited("units.json enemy_swarm_mite set /id \"zz_mite\"");

        Assert.Equal(
            ["MissingSwarmSummon at units.json: Units[enemy_swarm_mite]: 'Enemy'"],
            report.Problems.Select(problem => problem.ToString()));
    }

    /// <summary>Cards and triggers name the bone drone too, so each of them dangles beside the one missing summon.</summary>
    [Fact]
    public void UnitsWithoutThePlayersBoneDroneReportItsSwarmSummonMissing()
    {
        ContentValidationReport report = ContentEdits.ValidateEdited("units.json bone_drone set /id \"zz_drone\"");

        Assert.Equal(
            ["MissingSwarmSummon at units.json: Units[bone_drone]: 'Player'"],
            report.Problems.Where(problem => problem.Kind == ContentProblemKind.MissingSwarmSummon).Select(problem => problem.ToString()));
        Assert.All(
            report.Problems.Where(problem => problem.Kind != ContentProblemKind.MissingSwarmSummon),
            problem => Assert.Equal(new ContentProblem(ContentProblemKind.DanglingReference, problem.Location, "bone_drone"), problem));
    }
}
