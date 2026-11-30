namespace AstralBreach.Client.Scenes.Board.Vfx;

/// <summary>A visual effect on the board that plays out over its own lifetime and then is gone.</summary>
internal interface IBoardVfx
{
    bool IsFinished { get; }

    /// <summary>Ages the effect by <paramref name="dt"/> seconds and shows it at its new age, unless that ends it.</summary>
    void Advance(float dt);

    /// <summary>Takes the effect off the board.</summary>
    void Free();
}
