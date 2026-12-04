using AstralBreach.Application.Ports;
using AstralBreach.Application.Validation;
using AstralBreach.Infrastructure.Catalogs;
using AstralBreach.TestSupport;

namespace AstralBreach.Application.Tests;

/// <summary>
/// A unit's cast spends its mana before the cast's effects run, so an ability that refills a whole pool recasts on the
/// next tick, without end, on the caster or between it and a copy of it in its squad. The validator reports each such
/// action; cards and orders are paid for in Energy and may fill mana.
/// </summary>
public sealed class UnitManaLoopContentTests
{
    private const string Acolyte = "units.json enemy_chrono_temporal_acolyte set /activeAbility/effects/0/actions/1 ";
    private const string AcolyteAt = "units.json: Units[enemy_chrono_temporal_acolyte].ActiveAbility.Effects[0].Actions[1]";
    private const string BesideTheCaster = "units.json enemy_chrono_temporal_acolyte set /activeAbility/effects/0/targets {\"kind\":\"adjacent\",\"side\":\"Allies\",\"center\":{\"firstOf\":[\"SourceHex\",\"TargetHex\"]}} | ";

    [Fact]
    public void TheShippedUnitsHaveNoManaLoop()
    {
        ContentValidationReport report = ContentValidator.CreateDefault().Validate(JsonContentCatalog.LoadFromDirectory(ShippedContent.DataDirectory));

        Assert.DoesNotContain(report.Problems, problem => problem.Kind == ContentProblemKind.UnitManaLoop);
    }

    [Theory]
    // fillMana in a unit's ability, on whoever it targets: the acolyte as it first shipped.
    [InlineData(Acolyte + "{\"kind\":\"fillMana\"}", "UnitManaLoop at " + AcolyteAt + ": 'fillMana'")]
    // grantMana of the unit's whole pool (85) to the most hurt ally, which can be the caster.
    [InlineData(Acolyte + "{\"kind\":\"grantMana\",\"mana\":85}", "UnitManaLoop at " + AcolyteAt + ": 'grantMana'")]
    // The whole pool to the allies beside the caster: two acolytes side by side refill each other.
    [InlineData(BesideTheCaster + Acolyte + "{\"kind\":\"grantMana\",\"mana\":85}", "UnitManaLoop at " + AcolyteAt + ": 'grantMana'")]
    // siphonMana whose guaranteed minimum equals or exceeds the caster's mana pool refills it for free too.
    [InlineData(
        Acolyte + "{\"kind\":\"siphonMana\",\"manaDrained\":85,\"minimumGrant\":85,\"recipients\":1,\"recipientsNear\":{\"firstOf\":[\"SourceHex\"]}}",
        "UnitManaLoop at " + AcolyteAt + ": 'siphonMana'")]
    public void AManaLoopIsReportedAtItsAction(string edits, string expected)
    {
        ContentValidationReport report = ContentEdits.ValidateEdited(edits);

        Assert.Equal([expected], report.Problems.Select(problem => problem.ToString()));
    }

    [Fact]
    public void LessThanTheWholePoolIsNotReported()
    {
        // The caster casts again only after it earns the rest.
        ContentValidationReport report = ContentEdits.ValidateEdited(Acolyte + "{\"kind\":\"grantMana\",\"mana\":84}");

        Assert.Empty(report.Problems);
    }

    [Fact]
    public void AZeroMaxManaPoolIsNotReportedAsALoop()
    {
        ContentValidationReport report = ContentEdits.ValidateEdited(
            "units.json enemy_chrono_temporal_acolyte set /baseStats/maxMana 0 | " + Acolyte + "{\"kind\":\"grantMana\",\"mana\":10}");

        Assert.DoesNotContain(report.Problems, problem => problem.Kind == ContentProblemKind.UnitManaLoop);
    }
}
