namespace AstralBreach.Application.Tests.EffectCharacterization;

/// <summary>
/// What a play reports that the battle's events and state do not show, such as why a card play was refused.
/// A play writes its notes here; the recorder reads them into the trace.
/// </summary>
internal sealed class PlayNotes
{
    private readonly List<string> _notes = [];

    public IReadOnlyList<string> All => _notes;

    public void Add(string note) => _notes.Add(note);
}
