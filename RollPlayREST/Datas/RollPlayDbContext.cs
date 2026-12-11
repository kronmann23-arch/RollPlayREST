using Microsoft.EntityFrameworkCore;
using RollPlayREST.Models;

namespace RollPlayREST.Datas
{
    public class RollPlayDbContext : DbContext
    {
        public DbSet<DiceGame> DiceGame { get; set; } = default!;
        public RollPlayDbContext(DbContextOptions<RollPlayDbContext> options) : base(options)
        {

        }

        public DbSet<Dice> Dices { get; set; } = null!;
        public DbSet<User> Users { get; set; } = null!;
        public DbSet<DiceGame> DiceGames { get; set; } = null!;
        public DbSet<DiceRoll> DiceRolls { get; set; } = null!;
        public DbSet<CompletedGame> CompletedGames { get; set; } = null!;
        public DbSet<GameParticipantResult> GameParticipantResults { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // A user can play in many games and a game has many players, so EF Core
            // stores the link in a join table instead of a DiceGameId column on Users
            modelBuilder.Entity<DiceGame>()
                .HasMany(g => g.Players)
                .WithMany()
                .UsingEntity<GamePlayer>(
                    r => r.HasOne<User>().WithMany().HasForeignKey(gp => gp.UserId),
                    l => l.HasOne<DiceGame>().WithMany(g => g.GamePlayers).HasForeignKey(gp => gp.DiceGameId),
                    j =>
                    {
                        j.ToTable("GamePlayers");
                        j.HasKey(gp => new { gp.DiceGameId, gp.UserId });
                        j.HasIndex(gp => new { gp.DiceGameId, gp.PlayerNumber }).IsUnique();
                    });

            modelBuilder.Entity<DiceGame>()
                .Property(g => g.StoppedAt)
                .HasConversion(v => v, v => v.HasValue ? DateTime.SpecifyKind(v.Value, DateTimeKind.Utc) : v);

            modelBuilder.Entity<CompletedGame>(c =>
            {
                c.HasIndex(g => g.DiceGameId).IsUnique();
                c.HasOne<DiceGame>().WithMany().HasForeignKey(g => g.DiceGameId);
                c.HasOne(g => g.Winner).WithMany().HasForeignKey(g => g.WinnerUserId).OnDelete(DeleteBehavior.Restrict);
                c.HasMany(g => g.Results).WithOne().HasForeignKey(r => r.CompletedGameId);
            });

            modelBuilder.Entity<GameParticipantResult>()
                .HasOne(r => r.User).WithMany().HasForeignKey(r => r.UserId).OnDelete(DeleteBehavior.Restrict);
        }

    }
}