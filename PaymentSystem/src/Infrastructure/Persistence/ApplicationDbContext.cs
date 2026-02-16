using Domain.PaymentService.Aggregates;
using Domain.PaymentService.ValueObjects;
using Domain.TransPostService.Entities;
using Infrastructure.Persistence.Converters;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace Infrastructure.Persistence
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Transaction> Transactions { get; set; }
        public DbSet<Payment> Payments => Set<Payment>();

        protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
        {
            configurationBuilder
                .Properties<PaymentId>()
                .HaveConversion<PaymentIdConverter>();
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Payment>(entity =>
            {
                entity.HasKey(e => e.Id);

                // Configure PaymentId
                //entity.Property(e => e.Id)
                //    .HasConversion(new PaymentIdConverter());
                entity.Property(e => e.Id).HasConversion(
                id => id.Value,
                value => new PaymentId(value));
            
                // Configure Money as an owned entity
                entity.OwnsOne(e => e.Amount, amount =>
                {
                    amount.Property(a => a.Amount).HasColumnName("Amount");
                    amount.Property(a => a.Currency).HasColumnName("Currency").HasMaxLength(3);
                });

                // Configure enums
                entity.Property(e => e.Status)
                    .HasConversion<string>();  // Store as string in database

                //// Configure Metadata as JSON
                //entity.Property(e => e.Metadata)
                //    .HasConversion(new DictionaryJsonConverter())
                //    .HasColumnType("nvarchar(max)");
                // Configure metadata as JSON
                entity.Property(e => e.Metadata)
                    .HasConversion(
                        v => JsonSerializer.Serialize(v, new JsonSerializerOptions()),
                        v => JsonSerializer.Deserialize<Dictionary<string, string>>(v, new JsonSerializerOptions()) ?? new Dictionary<string, string>())
                    .HasColumnType("nvarchar(max)");
            });

            modelBuilder.Entity<Transaction>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.AccountNumber).IsRequired().HasMaxLength(50);
                entity.Property(e => e.Amount).HasColumnType("decimal(18,2)");
                entity.Property(e => e.Currency).IsRequired().HasMaxLength(3);
                entity.Property(e => e.Reference).HasMaxLength(100);
                entity.Property(e => e.Description).HasMaxLength(500);
                entity.Property(e => e.IdempotencyKey).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Timestamp).IsRequired();
                entity.Property(e => e.Status).IsRequired();
                entity.Property(e => e.Type).IsRequired();
                entity.Property(e => e.StatusMessage).HasMaxLength(1000);

                // Indexes for better query performance
                entity.HasIndex(e => e.AccountNumber);
                entity.HasIndex(e => e.Timestamp);
                entity.HasIndex(e => e.IdempotencyKey).IsUnique();
            });
        }

    }
}
