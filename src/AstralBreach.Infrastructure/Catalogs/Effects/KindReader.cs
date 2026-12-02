using System.Collections.Frozen;

namespace AstralBreach.Infrastructure.Catalogs.Effects;

/// <summary>
/// Reads one category of effect part (steps, selectors, actions, amounts or riders) by the object's "kind"
/// field. A part that cannot be read comes back as the category's unread stand-in, which is no real kind, and its
/// fields report Failed, so the list holding it loads no steps and never runs. An object whose kind is missing, not
/// text, blank or unknown is marked so, since then none of its fields is known to be wrong.
/// </summary>
internal sealed class KindReader<TPart>
    where TPart : class
{
    private const string KindField = "kind";

    private readonly TPart _unread;
    private readonly FrozenDictionary<string, Func<JsonFields, TPart>> _kinds;

    public KindReader(TPart unread, IEnumerable<KeyValuePair<string, Func<JsonFields, TPart>>> kinds)
    {
        _unread = unread;
        _kinds = kinds.ToFrozenDictionary(StringComparer.Ordinal);
    }

    public TPart Read(JsonFields? fields)
    {
        if (fields is null)
        {
            return _unread;
        }

        string kind = fields.Text(KindField);
        if (_kinds.TryGetValue(kind, out Func<JsonFields, TPart>? read))
        {
            return read(fields);
        }

        // Text has already reported a kind that is missing, not text or blank; only a named kind is unknown.
        if (!string.IsNullOrWhiteSpace(kind))
        {
            fields.ReportUnknownKind(KindField, kind);
        }

        fields.MarkKindUnknown();
        return _unread;
    }
}
