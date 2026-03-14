using Microsoft.EntityFrameworkCore;
using WebApplication2.Models;

namespace WebApplication2.Data;

public class BowlingLeagueContext : DbContext
{
    public BowlingLeagueContext(DbContextOptions<BowlingLeagueContext> options)
        : base(options) { }

    public DbSet<Bowler> Bowlers { get; set; }
    public DbSet<Team> Teams { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Bowler>(e =>
        {
            e.ToTable("Bowlers");
            e.HasKey(b => b.BowlerID);
            e.Property(b => b.BowlerLastName).HasColumnName("BowlerLastName");
            e.Property(b => b.BowlerFirstName).HasColumnName("BowlerFirstName");
            e.Property(b => b.BowlerMiddleInit).HasColumnName("BowlerMiddleInit");
            e.Property(b => b.BowlerAddress).HasColumnName("BowlerAddress");
            e.Property(b => b.BowlerCity).HasColumnName("BowlerCity");
            e.Property(b => b.BowlerState).HasColumnName("BowlerState");
            e.Property(b => b.BowlerZip).HasColumnName("BowlerZip");
            e.Property(b => b.BowlerPhoneNumber).HasColumnName("BowlerPhoneNumber");
            e.HasOne(b => b.Team)
                .WithMany()
                .HasForeignKey(b => b.TeamID);
        });

        modelBuilder.Entity<Team>(e =>
        {
            e.ToTable("Teams");
            e.HasKey(t => t.TeamID);
            e.Property(t => t.TeamName).HasColumnName("TeamName");
        });
    }
}
