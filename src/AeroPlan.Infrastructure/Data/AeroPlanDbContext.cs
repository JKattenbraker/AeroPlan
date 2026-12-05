using Microsoft.EntityFrameworkCore;
using AeroPlan.Core.Models;

namespace AeroPlan.Infrastructure.Data  
{
    public class AeroPlanDbContext : DbContext
    {
        public AeroPlanDbContext(DbContextOptions<AeroPlanDbContext> options) : base(options)
        {
         
        }
        public DbSet<Aircraft> Aircraft { get; set; } = null!;

        public DbSet<FlightPlan> FlightPlans { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AeroPlanDbContext).Assembly);
        }
    }
}