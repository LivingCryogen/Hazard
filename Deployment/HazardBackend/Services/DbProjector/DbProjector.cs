using HazardBackend.Storage.AzureDB.Context;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace HazardBackend.Services.DbProjector;

internal class DbProjector(IDbContextFactory<GameStatsDbContext> dbcFactory) : BackgroundService
{

    private readonly IDbContextFactory<GameStatsDbContext> _dbcFactory = dbcFactory;

    private static readonly BoardDef[] LeaderBoards =
        [
            new("wins",      "Wins",        r => r.GamesWon),
            new("winPct",    "Win %",       r => r.WinPct,        RequiresMinGames: true),
            new("conquests", "Conquests",   r => r.Conquests),
            ...
        ];


    protected override Task ExecuteAsync(CancellationToken stoppingToken)
    {
        
    }

    internal async Task<> TakeSnapshotsAsync(Guid updatedSessionID)
    {
        var sessionResult = TakeSessionSnapshot(updatedSessionID);
        var playersResult = TakePlayerStatsSnapshots(updatedSessionID);
        var globalResult = TakeGlobalSnapshot(updatedSessionID);

        await Task.WhenAll(sessionResult, playersResult, globalResult);

        return

    }

    private async Task<IResult> TrySessionSnapshotAndUpload(Guid updatedSessionID)
    {

    }

    private async Task<IResult> TryPlayerStatsSnapshotsAndUploads(Guid updatedSessionID)
    {

    }

    private async Task<IResult> TryGlobalSnapshotAndUpload(Guid updatedSessionID)
    {

    }

    private async Task<byte[]> TakeSessionSnapshot(Guid updatedSessionID)
    {
        await using GameStatsDbContext db = await _dbcFactory.CreateDbContextAsync();

        // Session File Snapshot
        var session = db.GameSessions
            .AsNoTracking()
            .Where(s => s.GameId == updatedSessionID);
    }

    private async Task<byte[]> TakePlayerStatsSnapshots(Guid updatedSessionID)
    {
        await using GameStatsDbContext db = await _dbcFactory.CreateDbContextAsync();

    }

    private async Task<byte[]> TakeGlobalSnapshot(Guid updatedSessionID)
    {
        await using GameStatsDbContext db = await _dbcFactory.CreateDbContextAsync();

    }


    //// Create Player Lists

    //// 
    //var playerRows = await db.PlayerStats
    //        .AsNoTracking()
    //        .Select(p =>
    //        )
    //        .ToListAsync();


    //        // Install Summary Snapshot

    //        // Global Snapshot (leaderboards)? - maybe conditional?



    //        // .AsNoTracking() <-- don't forget to add to DbQuery here

    //        //playerNumToNameMap = sessionData.PlayerNumsAndNames.ToDictionary(
    //        //    p => int.Parse(p.Key),
    //        //    p => p.Value);

    //    // UPLOAD GLOBAL SNAPSHOT ONLY IF HASH OF CONTENT IS DIFFERENT (store the hash fingerprint in metadata with either az blob / cloudflare etc)
    internal async Task<bool> UpdateChangedLeaderboard(GameStatsDbContext db, Guid updatedSessionID)
    {
        // Condtional code on the Global Snapshot Metadata Hash
    }
}
