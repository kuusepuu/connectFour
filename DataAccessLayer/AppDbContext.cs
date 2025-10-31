using Microsoft.EntityFrameworkCore;
using BLL;

namespace DataAccessLayer;

public class AppDbContext : DbContext
{
    public DbSet<GameConfiguration> GameConfigurations { get; set; }
    public DbSet<GameSession> GameSessions { get; set; }
    public DbSet<InPlayConf> InPlayConfs { get; set; }

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        //seems logical but not sure if neccessaty, ill leave it for now
        modelBuilder.Entity<GameSession>()
            //Each GameSession “has one” related InPlayConf
            .HasOne(gs => gs.InPlayConf)
            //Each InPlayConf “has many” related GameSessions.
            .WithMany(ipc => ipc.GameSessions)
            //Tells EF which column in the GameSession table stores the foreign key to the related InPlayConf.
            .HasForeignKey(gs => gs.InPlayConfId)
            .OnDelete(DeleteBehavior.Restrict);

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