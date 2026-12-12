namespace AstralBreach.Gate.Ab;

/// <summary>A row of a report table, named by its table and the values of its key columns.</summary>
internal sealed record RowKey(string Table, string Key);
