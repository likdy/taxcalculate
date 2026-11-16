using Microsoft.EntityFrameworkCore;
using TaxCalculate.Models;

namespace TaxCalculate.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<CalculationHistory> CalculationHistories => Set<CalculationHistory>();
        public DbSet<TaxBracketConfig> TaxBracketConfigs => Set<TaxBracketConfig>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<TaxBracketConfig>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.MinSalary).HasPrecision(18, 2);
                entity.Property(e => e.MaxSalary).HasPrecision(18, 2);
                entity.Property(e => e.RatePercent).HasPrecision(5, 2);
            });

            modelBuilder.Entity<CalculationHistory>(entity =>
            {
                entity.HasIndex(e => e.ReferenceNumber).IsUnique();
                entity.HasIndex(e => e.CalculationDate);
                entity.HasIndex(e => e.EmployeeName);
            });

            // Seed default 5 brackets according to Cambodian Law
            modelBuilder.Entity<TaxBracketConfig>().HasData(
                new TaxBracketConfig
                {
                    Id = 1,
                    TierNumber = 1,
                    MinSalary = 0m,
                    MaxSalary = 1500000m,
                    RatePercent = 0m,
                    RangeKhmer = "0 – 1,500,000",
                    RangeEnglish = "0 – 1,500,000"
                },
                new TaxBracketConfig
                {
                    Id = 2,
                    TierNumber = 2,
                    MinSalary = 1500000m,
                    MaxSalary = 2000000m,
                    RatePercent = 5m,
                    RangeKhmer = "1,500,001 – 2,000,000",
                    RangeEnglish = "1,500,001 – 2,000,000"
                },
                new TaxBracketConfig
                {
                    Id = 3,
                    TierNumber = 3,
                    MinSalary = 2000000m,
                    MaxSalary = 8500000m,
                    RatePercent = 10m,
                    RangeKhmer = "2,000,001 – 8,500,000",
                    RangeEnglish = "2,000,001 – 8,500,000"
                },
                new TaxBracketConfig
                {
                    Id = 4,
                    TierNumber = 4,
                    MinSalary = 8500000m,
                    MaxSalary = 12500000m,
                    RatePercent = 15m,
                    RangeKhmer = "8,500,001 – 12,500,000",
                    RangeEnglish = "8,500,001 – 12,500,000"
                },
                new TaxBracketConfig
                {
                    Id = 5,
                    TierNumber = 5,
                    MinSalary = 12500000m,
                    MaxSalary = null,
                    RatePercent = 20m,
                    RangeKhmer = "លើសពី 12,500,000",
                    RangeEnglish = "Above 12,500,000"
                }
            );
        }
    }
}
