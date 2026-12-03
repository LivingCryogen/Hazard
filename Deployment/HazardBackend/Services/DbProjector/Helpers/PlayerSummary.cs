namespace HazardBackend.Services.DbProjector.Helpers;

public sealed record PlayerSummary(
    Guid PlayerId,
    string Name,
    string? Tag, // for Name collisions
    int GamesCompleted,
    int GamesWon,
    double WinPct,
    int Conquests,
    int ForcedRetreats
);