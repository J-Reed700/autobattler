namespace AstralBreach.Client.Scenes.UI.Battle.Targeting;

/// <summary>What a click on a board hex does.</summary>
internal enum HexClickKind
{
    /// <summary>Nothing: the battle is over, or the hex holds nothing the player can act on.</summary>
    Ignored,

    /// <summary>The picked-up unit is dropped where it stood, or it is gone, so the aim is cleared.</summary>
    PutBack,

    /// <summary>The picked-up unit is moved to the hex, or swapped with the unit there.</summary>
    Reposition,

    /// <summary>The commander steps to the hex.</summary>
    StepCommander,

    /// <summary>The selected card is played on the hex.</summary>
    PlayCard,

    /// <summary>The unit on the hex is picked up to move.</summary>
    PickUp,

    /// <summary>The commander was clicked while it can step, which starts aiming the step.</summary>
    ToggleStep
}
