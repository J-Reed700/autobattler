using System.Diagnostics.CodeAnalysis;
using AstralBreach.Application.Ports;
using AstralBreach.Infrastructure.Catalogs.Effects;

namespace AstralBreach.Infrastructure.Catalogs;

/// <summary>
/// The fields of one content object, an entry or one it holds, as the serializer read them. Each getter takes a
/// field the object must state, or a reference it makes, and reports a field left out, blank or naming nothing as a
/// content problem at the field's location, e.g. <c>commanders.json: Commanders[vaelis].StartingRelicId</c>,
/// returning a stand-in or leaving the reference out instead of throwing. The object's unknown keys are reported as
/// its fields are made.
/// </summary>
/// <remarks>
/// The getters both return a value and record a problem, as <see cref="JsonFields"/>' do and for the same reason:
/// one pass over the content finds every problem in it. A stand-in loads into a catalog that the problem holds
/// back, so nothing runs on it. A field is named as its key is, in PascalCase, so a problem lies where the
/// validator's check of the same field would.
/// </remarks>
internal sealed class EntryFields
{
    /// <summary>
    /// The stand-in for a text or ID that was left out, blank or could not be read, in an entry or in an effect
    /// step, so the load can go on to find every other problem. A problem is reported for it, and that problem keeps
    /// what holds it from running: a step holding it is left out, and an entry holding it holds the catalog back.
    /// </summary>
    public const string UnloadedName = "unloaded";

    private readonly List<ContentProblem> _problems;

    private EntryFields(string location, List<ContentProblem> problems)
    {
        Location = location;
        _problems = problems;
    }

    /// <summary>The location of the object, e.g. <c>cards.json: Cards[card_x]</c>.</summary>
    public string Location { get; }

    /// <summary>
    /// The fields of <paramref name="read"/> at <paramref name="location"/>, having reported each key it does not
    /// have, in the order the file gives them.
    /// </summary>
    public static EntryFields Of(string location, KeyCheckedObject read, List<ContentProblem> problems)
    {
        ReportUnknownKeys(location, read, problems);
        return new EntryFields(location, problems);
    }

    /// <summary>The location of the object's <paramref name="field"/>, e.g. <c>cards.json: Cards[card_x].OrderEffects</c>.</summary>
    public string At(string field) => $"{Location}.{field}";

    /// <summary>The fields of <paramref name="read"/>, the object at <paramref name="field"/>, such as a relic's modifiers.</summary>
    public EntryFields Child(string field, KeyCheckedObject read) => Of(At(field), read, _problems);

    /// <summary>Reports a problem with the object as a whole, at its own location.</summary>
    public void Report(ContentProblemKind kind, string value) => _problems.Add(new ContentProblem(kind, Location, value));

    /// <summary>Reports a problem with the object's <paramref name="field"/>, at the field's location.</summary>
    public void ReportAt(string field, ContentProblemKind kind, string value) => _problems.Add(new ContentProblem(kind, At(field), value));

    /// <summary>A value the object must state, such as a card's cost; one left out or null is missing and reads as the type's default.</summary>
    public T Stated<T>(string field, T? value)
        where T : struct
    {
        TryStated(field, value, out T stated);
        return stated;
    }

    /// <summary>
    /// As <see cref="Stated{T}"/>, for a caller that cannot go on without the value: whether <paramref name="field"/>
    /// is stated, with <paramref name="stated"/> its value, or the type's default after a missing field is reported.
    /// </summary>
    public bool TryStated<T>(string field, T? value, out T stated)
        where T : struct
    {
        if (value is null)
        {
            Missing(ContentProblemKind.MissingField, At(field));
        }

        stated = value.GetValueOrDefault();
        return value is not null;
    }

    /// <summary>
    /// A value the object must state, though it may state null for none, such as a unit's ability: whether the file
    /// states <paramref name="field"/> at all is <paramref name="stated"/>. One left out is missing and reads as none.
    /// </summary>
    public T? StatedOrNull<T>(string field, bool stated, T? value)
        where T : class
    {
        if (!stated)
        {
            Missing(ContentProblemKind.MissingField, At(field));
        }

        return value;
    }

    /// <summary>
    /// The object the object must state at <paramref name="field"/>, such as a unit's base stats, mapped with its own
    /// fields; one left out or null is missing and reads as <paramref name="unloaded"/>.
    /// </summary>
    public TResult StatedObject<TRead, TResult>(string field, TRead? read, Func<TRead, EntryFields, TResult> map, TResult unloaded)
        where TRead : KeyCheckedObject
    {
        if (read is null)
        {
            Missing(ContentProblemKind.MissingField, At(field));
            return unloaded;
        }

        return map(read, Child(field, read));
    }

    /// <summary>
    /// The object the object may state at <paramref name="field"/>, such as a relic's modifiers, each field of which
    /// may be left out: <paramref name="absent"/> when the field is left out or null. The keys it does not have are reported under it.
    /// </summary>
    public TResult OptionalObject<TRead, TResult>(string field, TRead? read, Func<TRead, TResult> map, TResult absent)
        where TRead : KeyCheckedObject
    {
        if (read is null)
        {
            return absent;
        }

        ReportUnknownKeys(At(field), read, _problems);
        return map(read);
    }

    /// <summary>
    /// The objects of a list the object must state, such as an encounter's spawns, each mapped with its own fields at
    /// its index, as <see cref="StatedObject{TRead, TResult}"/>: a null one is missing and reads as
    /// <paramref name="unloaded"/>, so the ones after it keep their indexes.
    /// </summary>
    public IReadOnlyList<TResult> StatedObjects<TRead, TResult>(string field, IReadOnlyList<TRead?>? list, Func<TRead, EntryFields, TResult> map, TResult unloaded)
        where TRead : KeyCheckedObject =>
        StatedList(field, list).Select((read, i) => StatedObject($"{field}[{i}]", read, map, unloaded)).ToList();

    /// <summary>A list the object must state, empty when it has nothing to list; one left out or null is missing and reads as empty.</summary>
    public IReadOnlyList<T> StatedList<T>(string field, IReadOnlyList<T>? list)
    {
        if (list is null)
        {
            Missing(ContentProblemKind.MissingField, At(field));
            return [];
        }

        return list;
    }

    /// <summary>A text the object must state, though it may be empty; one left out or null is missing.</summary>
    public string StatedText(string field, string? text)
    {
        if (text is null)
        {
            Missing(ContentProblemKind.MissingField, At(field));
            return UnloadedName;
        }

        return text;
    }

    /// <summary>
    /// A text the object must state that names or shows something, such as its faction tag, so it may not be blank
    /// either; one left out, null or blank is missing.
    /// </summary>
    public string NonBlankText(string field, string? text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            Missing(ContentProblemKind.MissingField, At(field));
            return UnloadedName;
        }

        return text;
    }

    /// <summary>
    /// A text the object may state, such as a unit's tier-2 bonus summary: none when the field is left out or null.
    /// One stated blank shows nothing, so it is missing, as <see cref="NonBlankText"/> reports it, and reads as none.
    /// </summary>
    public string? OptionalText(string field, string? text)
    {
        if (text is not null && string.IsNullOrWhiteSpace(text))
        {
            Missing(ContentProblemKind.MissingField, At(field));
            return null;
        }

        return text;
    }

    /// <summary>The ID of a definition the object must name; one left out, null or blank names nothing and is missing.</summary>
    public TId Id<TId>(string field, string? id, Func<string, TId> idOf) => IdAt(At(field), id, idOf);

    /// <summary>The IDs in a list the object must state, each of which must name a definition, as <see cref="Id{TId}"/>.</summary>
    public IReadOnlyList<TId> Ids<TId>(string field, IReadOnlyList<string>? ids, Func<string, TId> idOf) =>
        StatedList(field, ids).Select((id, i) => IdAt(At($"{field}[{i}]"), id, idOf)).ToList();

    /// <summary>
    /// The ID of a definition the object may name: none when the field is left out or null. A blank one names
    /// nothing, so it is missing, and reads as none.
    /// </summary>
    public TId? OptionalId<TId>(string field, string? id, Func<string, TId> idOf)
        where TId : struct => id is null ? null : OptionalIdAt(At(field), id, idOf);

    /// <summary>
    /// The definition the object may name in <paramref name="field"/>, from <paramref name="table"/>, for a
    /// definition that holds the named definition itself rather than its ID: none when the field is left out or
    /// null. One that is blank or names no definition in the table is reported and left out.
    /// </summary>
    public TDefinition? Resolve<TId, TDefinition>(string field, string? id, Func<string, TId> idOf, IReadOnlyDictionary<TId, TDefinition> table)
        where TId : struct
        where TDefinition : class => id is null ? null : ResolveAt(At(field), id, idOf, table);

    /// <summary>
    /// The definitions named in a list the object must state, from <paramref name="table"/>, as
    /// <see cref="Resolve{TId, TDefinition}"/>: each one that is blank or names nothing is reported and left out.
    /// </summary>
    public IReadOnlyList<TDefinition> ResolveAll<TId, TDefinition>(string field, IReadOnlyList<string>? ids, Func<string, TId> idOf, IReadOnlyDictionary<TId, TDefinition> table)
        where TId : struct
        where TDefinition : class =>
        StatedList(field, ids).Select((id, i) => ResolveAt(At($"{field}[{i}]"), id, idOf, table)).OfType<TDefinition>().ToList();

    private static void ReportUnknownKeys(string location, KeyCheckedObject read, List<ContentProblem> problems)
    {
        // The serializer leaves the collection null when the object has no unknown key.
        if (read.UnknownKeys is null)
        {
            return;
        }

        foreach (string key in read.UnknownKeys.Keys)
        {
            problems.Add(new ContentProblem(ContentProblemKind.UnknownField, JsonFields.PathOf(location, key), key));
        }
    }

    private TId IdAt<TId>(string location, string? id, Func<string, TId> idOf) =>
        ReportedBlank(location, id) ? idOf(UnloadedName) : idOf(id);

    private TId? OptionalIdAt<TId>(string location, string? id, Func<string, TId> idOf)
        where TId : struct => ReportedBlank(location, id) ? null : idOf(id);

    private TDefinition? ResolveAt<TId, TDefinition>(string location, string? id, Func<string, TId> idOf, IReadOnlyDictionary<TId, TDefinition> table)
        where TId : struct
        where TDefinition : class
    {
        if (ReportedBlank(location, id))
        {
            return null;
        }

        if (!table.TryGetValue(idOf(id), out TDefinition? definition))
        {
            _problems.Add(new ContentProblem(ContentProblemKind.DanglingReference, location, id));
        }

        return definition;
    }

    // A blank reference names nothing, so it is missing. The ID types refuse it too, but only here is its file known.
    private bool ReportedBlank(string location, [NotNullWhen(false)] string? id)
    {
        if (!string.IsNullOrWhiteSpace(id))
        {
            return false;
        }

        Missing(ContentProblemKind.MissingReference, location);
        return true;
    }

    private void Missing(ContentProblemKind kind, string location) => _problems.Add(new ContentProblem(kind, location, string.Empty));
}
