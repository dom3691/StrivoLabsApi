using Microsoft.EntityFrameworkCore;
using StrivoLabsApi.Models.Entities;

namespace StrivoLabsApi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Service> Services { get; set; }
        public DbSet<Token> Tokens { get; set; }
        public DbSet<Subscriber> Subscribers { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Subscriber>()
               .Property(s => s.Status)
               .HasConversion<string>();


            modelBuilder.Entity<Service>(entity =>
            {
                entity.HasKey(e => e.ServiceId);
                entity.Property(e => e.ServiceId).HasMaxLength(50);
                entity.Property(e => e.PasswordHash).HasMaxLength(255);
                entity.Property(e => e.ServiceName).HasMaxLength(100);
            });

            modelBuilder.Entity<Token>(entity =>
            {
                entity.HasKey(e => e.TokenId);
                entity.Property(e => e.TokenId).HasMaxLength(100);
                entity.Property(e => e.ServiceId).HasMaxLength(50);
                entity.Property(e => e.TokenHash).HasMaxLength(255);

                entity.HasOne<Service>()
                    .WithMany()
                    .HasForeignKey(e => e.ServiceId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Subscriber>(entity =>
            {
                entity.HasKey(e => e.SubscriptionId);
                entity.Property(e => e.ServiceId).HasMaxLength(50);
                entity.Property(e => e.PhoneNumber).HasMaxLength(20);

                entity.HasOne<Service>()
                    .WithMany()
                    .HasForeignKey(e => e.ServiceId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasIndex(e => new { e.ServiceId, e.PhoneNumber })
                    .IsUnique();
            });

            // Seed initial service
            modelBuilder.Entity<Service>().HasData(
                new Service
                {
                    ServiceId = "strivo_main",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("default_password"),
                    ServiceName = "Strivo Main Service",
                    CreatedAt = DateTime.UtcNow
                }
            );


        }
    }
}
