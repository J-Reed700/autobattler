using AstralBreach.Application.Services;

namespace AstralBreach.Client.Diagnostics.Goldens.Rooms;

/// <summary>Fails the golden run loudly on any run operation the run refuses.</summary>
internal static class RoomRequire
{
    /// <exception cref="InvalidOperationException">The run refused the operation.</exception>
    public static void Succeeded(RunOperationResult result, string operation)
    {
        if (!result.Succeeded)
        {
            throw new InvalidOperationException($"The golden run refused {operation}: {result.Error}.");
        }
    }
}
