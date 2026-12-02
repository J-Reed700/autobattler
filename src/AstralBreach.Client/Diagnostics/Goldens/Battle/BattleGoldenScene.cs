using AstralBreach.Client.Presentation.Glossary;
using Godot;

namespace AstralBreach.Client.Diagnostics.Goldens.Battle;

/// <summary>
/// The root of a battle golden. GameApp answers the glossary requests raised beneath it by opening the glossary; here the
/// scene root answers them, and the golden records each.
/// </summary>
public abstract partial class BattleGoldenScene : Node, IGlossaryRequestHandler
{
    private Action<string>? _glossaryOpened;

    /// <summary>Takes the recorder of the glossary requests, once the stage that records them stands.</summary>
    internal void RecordGlossaryRequestsWith(Action<string> opened) => _glossaryOpened = opened;

    /// <inheritdoc />
    public void OpenGlossary(string keywordId) =>
        (_glossaryOpened ?? throw new InvalidOperationException("The battle golden has no stage yet.")).Invoke(keywordId);
}
