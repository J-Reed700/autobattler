namespace AstralBreach.Client.Scenes.Board.Overlay;

/// <summary>One layer of the tactical overlay, painted over the layers before it.</summary>
internal interface IOverlayLayer
{
    void Paint(OverlayFrame frame);
}
