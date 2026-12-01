namespace AstralBreach.Client.Scenes.UI.Battle.Targeting;

/// <summary>What a click on a hand card does.</summary>
internal enum CardClickKind
{
    /// <summary>The card can't be played now, and the toast says why.</summary>
    Refused,

    /// <summary>The selected card needs no target and was clicked again, so it is cast at once.</summary>
    Cast,

    /// <summary>The card is selected, and the toast says how to aim it.</summary>
    Selected,

    /// <summary>The selected card is put back down.</summary>
    Deselected
}
