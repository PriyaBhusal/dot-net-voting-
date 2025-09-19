using Microsoft.EntityFrameworkCore;
using VotingSystem.Models;

namespace VotingSystem.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Admin> Admins { get; set; }
        public DbSet<Candidate> Candidates { get; set; }
        public DbSet<Voter> Voters { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Configure unique constraints
            modelBuilder.Entity<Admin>()
                .HasIndex(a => a.Username)
                .IsUnique();
                
            modelBuilder.Entity<Voter>()
                .HasIndex(v => v.Email)
                .IsUnique();
                
            modelBuilder.Entity<Candidate>()
                .HasIndex(c => c.Name)
                .IsUnique();
        }
    }
}