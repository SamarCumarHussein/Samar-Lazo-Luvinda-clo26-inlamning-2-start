using Microsoft.EntityFrameworkCore;
using Sportstatistik.Models;

namespace Sportstatistik.Data;

public class SportstatistikContext : DbContext
{
    public DbSet<Team> Teams { get; set; }
    public DbSet<Player> Players { get; set; }
    public DbSet<Match> Matches { get; set; }
    public DbSet<Position> Positions { get; set; }
    public DbSet<SquadLimit> SquadLimits { get; set; }
    public SportstatistikContext(DbContextOptions<SportstatistikContext> options)
           : base(options)
    {
    }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Kopplar matchen till hemmalaget
        modelBuilder.Entity<Match>()
            .HasOne(m => m.HomeTeam)
            .WithMany()
            .HasForeignKey(m => m.HomeTeamId)
            .OnDelete(DeleteBehavior.NoAction);

        // Kopplar matchen till bortalaget
        modelBuilder.Entity<Match>()
            .HasOne(m => m.AwayTeam)
            .WithMany()
            .HasForeignKey(m => m.AwayTeamId)
          .OnDelete(DeleteBehavior.NoAction);

        // Ett lag kan ha en truppgräns per säsong
        modelBuilder.Entity<SquadLimit>()
            .HasKey(s => new { s.TeamId, s.Season });
    }
}


 