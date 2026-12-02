namespace AstralBreach.Client.Scenes.Board;

/// <summary>How long the board has been shown, which its idle motion, pulses and dashes animate by.</summary>
internal sealed class BoardClock
{
    public float Elapsed { get; private set; }

    public void Advance(float dt) => Elapsed += dt;
}
