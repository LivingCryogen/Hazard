using HazardBackend.Storage.AzureDB.Context;
using Microsoft.EntityFrameworkCore;

namespace HazardBackend.Services.DbProjector;

internal class DbProjector(IDbContextFactory<GameStatsDbContext> dbcFactory)
{

    private readonly IDbContextFactory<GameStatsDbContext> _dbcFactory = dbcFactory;

    private static readonly BoardDef[] LeaderBoards =
        [
            new("wins",      "Wins",        r => r.GamesWon),
            new("winPct",    "Win %",       r => r.WinPct,        RequiresMinGames: true),
            new("conquests", "Conquests",   r => r.Conquests),
            ...
        ];

    internal async Task<IResult> TakeSnapshotsAsync(Guid updatedSessionID)
    {


        await using GameStatsDbContext db =
            await _dbcFactory.CreateDbContextAsync();


        // Session File Snapshot
        var gameSummary = db.GameSessions
            .AsNoTracking()
            .Where(g => g.GameId == updatedSessionID)
            .Select()




    // Create Player Lists

    // 
    var playerRows = await db.PlayerStats
            .AsNoTracking()
            .Select(p =>
            )
            .ToListAsync();


            // Install Summary Snapshot

            // Global Snapshot (leaderboards)? - maybe conditional?



            // .AsNoTracking() <-- don't forget to add to DbQuery here

            //playerNumToNameMap = sessionData.PlayerNumsAndNames.ToDictionary(
            //    p => int.Parse(p.Key),
            //    p => p.Value);

        // UPLOAD GLOBAL SNAPSHOT ONLY IF HASH OF CONTENT IS DIFFERENT (store the hash fingerprint in metadata with either az blob / cloudflare etc)
    }

    internal async Task<bool> UpdateChangedLeaderboard(GameStatsDbContext db, Guid updatedSessionID)
    {
        // Condtional code on the Global Snapshot Metadata Hash
    }
}
