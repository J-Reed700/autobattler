using System.Text.Json;
using AstralBreach.Application.Ports;
using AstralBreach.Domain.Content.Effects;

namespace AstralBreach.Infrastructure.Catalogs.Effects;

/// <summary>
/// Maps the effect lists in the content files to typed effect steps, strictly: each unknown kind or field,
/// missing field, value of the wrong type or value out of range is collected in Problems rather than thrown, and
/// the list it sits in loads no steps. The format is described in docs/CONTENT-EFFECTS.md.
/// </summary>
internal sealed class EffectJsonReader
{
    private readonly List<ContentProblem> _problems = [];
    private readonly StepJson _steps = new();

    /// <summary>Every problem found by the reads so far, in the order they were found.</summary>
    public IReadOnlyList<ContentProblem> Problems => _problems;

    /// <summary>
    /// Reads an effect list its owner must have, with at least <paramref name="minCount"/> steps, adding its
    /// problems to Problems. <paramref name="list"/> is undefined when the owner left the key out. Location names
    /// the list, e.g. <c>cards.json: Cards[card_x].OrderEffects</c>, and prefixes each problem's location.
    /// </summary>
    /// <remarks>
    /// A list with a problem in any step loads no steps at all. Its owner then never runs a part of its effect, and
    /// the validator, which sees only loaded steps, reports nothing more about its steps: a later step is never
    /// checked, or numbered, as if the broken one were not there.
    /// </remarks>
    public IReadOnlyList<EffectStep> ReadSteps(JsonElement list, string location, int minCount)
    {
        if (list.ValueKind != JsonValueKind.Array)
        {
            ReportNotAList(list, location);
            return [];
        }

        int count = list.GetArrayLength();
        if (count < minCount)
        {
            _problems.Add(ContentProblem.TooFewEntries(location, count, minCount));
        }

        var steps = new List<EffectStep>(count);
        bool failed = false;
        for (int i = 0; i < count; i++)
        {
            var fields = new JsonFields(list[i], $"{location}[{i}]", _problems);
            steps.Add(_steps.Read(fields));
            fields.ReportUnreadFields();
            failed |= fields.Failed;
        }

        return failed ? [] : steps;
    }

    /// <summary>
    /// Reads an effect list its owner must state but may set to null, meaning it has none; as
    /// <see cref="ReadSteps"/> otherwise. The key is required so that a misspelled key is not read as no effects.
    /// </summary>
    public IReadOnlyList<EffectStep>? ReadOptionalSteps(JsonElement list, string location, int minCount)
    {
        if (list.ValueKind == JsonValueKind.Array)
        {
            return ReadSteps(list, location, minCount);
        }

        if (list.ValueKind != JsonValueKind.Null)
        {
            ReportNotAList(list, location);
        }

        return null;
    }

    /// <summary>
    /// Reports each key a checked entry, such as a unit, a card or an ability, holds that it does not have, under
    /// the entry's <paramref name="location"/>; a misspelled key would otherwise load as if left out.
    /// </summary>
    public void ReportUnknownKeys(string location, IReadOnlyDictionary<string, JsonElement>? unknownKeys)
    {
        foreach (string key in unknownKeys?.Keys ?? Enumerable.Empty<string>())
        {
            _problems.Add(new ContentProblem(ContentProblemKind.UnknownField, JsonFields.PathOf(location, key), key));
        }
    }

    // An undefined list is a key the owner left out; anything else that is not a list has the wrong type.
    private void ReportNotAList(JsonElement list, string location) =>
        _problems.Add(list.ValueKind == JsonValueKind.Undefined
            ? new ContentProblem(ContentProblemKind.MissingEffectField, location, string.Empty)
            : new ContentProblem(ContentProblemKind.WrongEffectFieldType, location, list.GetRawText()));
}
