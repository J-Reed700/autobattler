using AstralBreach.Application.Services;

namespace AstralBreach.Client.Diagnostics.Goldens.Rooms;

/// <summary>A golden's way into the room its screen shows: each entry gives the run as it stands on arriving there.</summary>
internal interface IRoomEntrance
{
    /// <summary>A session holding the run as it stands on arriving in the room.</summary>
    RunSession Enter();
}
