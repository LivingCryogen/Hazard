namespace HazardBackend.DTOs.FrontEndSnapshots;


public sealed record SessionSnapshotDto(
    int SchemaVersion,
    DateTime GeneratedAt,
    Guid GameId,
    DateTime StartTime,
    DateTime? EndTime,
    string? WinnerName,
    int TotalPlayers,
    int TotalActions
    
);

