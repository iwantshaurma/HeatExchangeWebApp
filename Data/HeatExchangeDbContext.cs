
using HeatExchangeWebApp.Models;
using Microsoft.EntityFrameworkCore;

namespace HeatExchangeWebApp.Data
{
    public class HeatExchangeDbContext : DbContext
    {
        public HeatExchangeDbContext(
            DbContextOptions<HeatExchangeDbContext> options)
            : base(options)
        {
        }

        public DbSet<CalculationScenario> Scenarios =>
            Set<CalculationScenario>();

        protected override void OnModelCreating(
            ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<CalculationScenario>()
                .Property(x => x.Name)
                .HasMaxLength(100)
                .IsRequired();

            modelBuilder.Entity<CalculationScenario>()
                .Property(x => x.InputJson)
                .IsRequired();

            modelBuilder.Entity<CalculationScenario>()
                .Property(x => x.ResultJson)
                .IsRequired();
        }
    }
}
