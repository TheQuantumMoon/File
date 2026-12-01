using LYL.Domain.Model;

namespace LYL.Domain.Services;

public enum RoomConfigUpdateStatus
{
    Success,
    NotFound,
    GameAlreadyStarted
}

public sealed record RoomConfigUpdateResult(
    RoomConfigUpdateStatus Status,
    RoomGameConfig? Config = null);
