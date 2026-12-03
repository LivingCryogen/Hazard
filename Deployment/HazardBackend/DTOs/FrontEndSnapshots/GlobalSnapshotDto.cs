using HazardBackend.Services.DbProjector.Helpers;

namespace HazardBackend.DTOs.FrontEndSnapshots;

public sealed record GlobalSummarySnapshot(
    int SchemaVersion,
    DateTime GeneratedAt,
    int CompletedGames,
    int UnfinishedGames,
    int TotalPlayers,
    int LeadersMinGames, // for Rate Stats like Win%
    IReadOnlyList<PlayerSummary> Leaders,
    IReadOnlyDictionary<string, int[]> Leaderboards);   // string is the stat name ("wins"


