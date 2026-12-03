namespace HazardBackend.Storage.AzureDB.Entities;

public class PlayerIdentityEntity
{
    // Composite Key
    public Guid InstallId { get; set; }
    public string Name { get; set; } = string.Empty;

    // Public Id
    public Guid PlayerId { get; set; } = Guid.NewGuid();

    // Navigation property for EF
    public PlayerStatsEntity? PlayerStats { get; set; }
}
