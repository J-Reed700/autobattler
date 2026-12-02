namespace AstralBreach.Audio.Dsp;

/// <summary>Half-cosine ramps between 0 and 1 for x in [0, 1]: flat at both ends, so a fade never clicks.</summary>
public static class RaisedCosine
{
    public static double Rise(double x) => 0.5 - (0.5 * Math.Cos(Math.PI * x));

    public static double Fall(double x) => 0.5 + (0.5 * Math.Cos(Math.PI * x));
}
