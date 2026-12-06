using AeroPlan.Core.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace AeroPlan.Infrastructure.Configurations
{
    public class FlightPlanConfiguration : IEntityTypeConfiguration<FlightPlan>
    {
        public void Configure(EntityTypeBuilder<FlightPlan> builder)
        {
            builder.ToTable("FlightPlans", table =>
            {
                table.HasCheckConstraint("CK_FlightPlans_Status", "[Status] IN (0, 1, 2)");
                table.HasCheckConstraint("CK_FlightPlans_Revision", "[Revision] >= 1");
            });
            builder.HasKey(fp => fp.FlightPlanId);
            builder.Property(fp => fp.FlightPlanId).UseIdentityColumn();
            builder.HasOne(fp => fp.Aircraft)
                .WithMany()
                .HasForeignKey(fp => fp.AircraftId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);
            builder.HasIndex(fp => fp.AircraftId);
            builder.Property(fp => fp.Name).IsRequired().HasMaxLength(150).IsUnicode(true);
            builder.Property(fp => fp.Status).IsRequired().HasConversion<int>();
            builder.Property(fp => fp.Revision).IsRequired().HasDefaultValue(1);
            builder.Property(fp => fp.CreatedAt).IsRequired().HasColumnType("datetime2");
            builder.Property(fp => fp.UpdatedAt).IsRequired().HasColumnType("datetime2");
        }
    }
}