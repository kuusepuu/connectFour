using Microsoft.EntityFrameworkCore;
using BLL;

namespace DataAccessLayer;

public class AppDbContext : DbContext
{
    public DbSet<GameConfiguration> GameConfigurations { get; set; }
    public DbSet<GameSession> GameSessions { get; set; }
    public DbSet<InPlayConf> InPlayConfs { get; set; }
    public DbSet<ConfInSession> ConfInSession { get; set; }

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // GameSession → ConfInSession: cascade delete ConfInSession when a session is deleted
        modelBuilder.Entity<ConfInSession>()
            .HasOne(cis => cis.GameSession)
            .WithMany(gs => gs.ConfInSession)
            .HasForeignKey(cis => cis.GameSessionId)
            .OnDelete(DeleteBehavior.Cascade);

        // ConfInSession → InPlayConf: restrict delete (cannot delete in-play config if sessions use it)
        modelBuilder.Entity<ConfInSession>()
            .HasOne(cis => cis.InPlayConf)
            .WithMany() // InPlayConf does not track sessions directly
            .HasForeignKey(cis => cis.InPlayConfId)
            .OnDelete(DeleteBehavior.Restrict);

        // Optionally, ensure InPlayConf.Id is the key (already decorated with [Key])
        modelBuilder.Entity<InPlayConf>()
            .HasKey(ipc => ipc.Id);

        // Remove all default cascade deletions for safety
        foreach (var relationship in modelBuilder.Model
                     .GetEntityTypes()
                     .Where(e => !e.IsOwned())
                     .SelectMany(e => e.GetForeignKeys()))
        {
            relationship.DeleteBehavior = DeleteBehavior.Restrict;
        }
    }
}