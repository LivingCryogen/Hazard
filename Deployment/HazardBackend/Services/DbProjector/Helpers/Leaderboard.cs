namespace HazardBackend.Services.DbProjector.Helpers;

internal enum BoardFormat { Count, Percent, Duration }

internal sealed record Leaderboard(
    string Key,                         
    string Title,                       
    BoardFormat Format,
    Func<PlayerRow, double> Selector,   // which value to rank by
    bool RequiresMinGames = false);     // rate stats only count players with enough games