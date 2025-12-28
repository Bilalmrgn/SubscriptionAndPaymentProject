using izlesene.Domain.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Reflection;
using Microsoft.AspNetCore.Identity;

namespace izlesene.Infrastructure.Persistence.Context
{
    public class AppDbContext : IdentityDbContext<IdentityUser>
    {
        public AppDbContext()
        {
        }

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Plan> Plans { get; set; }
        public DbSet<Subscription> Subscriptions { get; set; }
        public DbSet<Invoice> Invoices { get; set; }
        public DbSet<Payment> Payments { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(@"Server=CANAVAR\SQLEXPRESS;Database=PaymentDB;Trusted_Connection=Yes;TrustServerCertificate=True;");
            }
       }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            builder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

            // Seed Data
            builder.Entity<Plan>().HasData(
                new Plan { Id = 1, Name = "Basic", MonthlyPrice = 100, AnnualPrice = 1000, IsActive = true },
                new Plan { Id = 2, Name = "Pro", MonthlyPrice = 200, AnnualPrice = 2000, IsActive = true },
                new Plan { Id = 3, Name = "Enterprise", MonthlyPrice = 500, AnnualPrice = 5000, IsActive = true }
            );
        }
    }
}
