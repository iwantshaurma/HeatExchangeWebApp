
using HeatExchangeWebApp.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace HeatExchangeWebApp.Data
{
    public class HeatExchangeDbContext
        : IdentityDbContext<IdentityUser>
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

            modelBuilder.Entity<CalculationScenario>()
                .HasOne<IdentityUser>()
                .WithMany()
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
