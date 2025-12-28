using izlesene.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace izlesene.Infrastructure.Persistence.Configurations
{

    //temel amacý: plan tablosunun veritabaný kurallarýný tanýmlamak yani plan tablosu bu þekilde olsun diyorum
    public class PlanConfiguration : IEntityTypeConfiguration<Plan>
    {
        public void Configure(EntityTypeBuilder<Plan> builder)
        {
            builder.Property(p => p.Name).IsRequired().HasMaxLength(50);
            builder.Property(p => p.MonthlyPrice).IsRequired().HasColumnType("decimal(18,2)");
            builder.Property(p => p.AnnualPrice).IsRequired().HasColumnType("decimal(18,2)");
        }
    }
}
