using InspectionLog.Models;
using Microsoft.EntityFrameworkCore;

namespace InspectionLog.Data;

public class AppDbContext (DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Asset> Assets => Set<Asset>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Asset>().HasData(
            new Asset
            {
                Id = 1,
                Name = "Clear Creek Bridge",
                Type = "Bridge",
                Location = "Golden, CO",
                LastInspected = new DateTime(2026, 10, 14),
                Notes = "Minor spalling on the north abutment. Expansion joint debris cleared."
            },
            new Asset
            {
                Id = 2,
                Name = "Pump Station 4",
                Type = "Pump",
                Location = "Aurora, CO",
                LastInspected = new DateTime(2026, 11, 2),
                Notes = "Pump B vibration up 40% since last visit. Seal is weeping. Pump A normal."
            },
            new Asset
            {
                Id = 3,
                Name = "Lakewood Substation",
                Type = "Substation",
                Location = "Lakewood, CO",
                LastInspected = new DateTime(2026, 9, 21),
                Notes = "Transformer oil temperature normal. Fence intact. No issues found."
            });
    }
    
}