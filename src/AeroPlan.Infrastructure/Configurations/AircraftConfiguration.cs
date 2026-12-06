using AeroPlan.Core.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AeroPlan.Infrastructure.Configurations
{
    public class AircraftConfiguration : IEntityTypeConfiguration<Aircraft>
    {
        public void Configure(EntityTypeBuilder<Aircraft> builder)
        {
            builder.ToTable("Aircraft", table =>
            {
                table.HasCheckConstraint("CK_Aircraft_Status", "[Status] IN (0, 1)");
            });
            builder.HasKey(aircraft => aircraft.AircraftId);
            builder.Property(aircraft => aircraft.AircraftId).UseIdentityColumn();
            builder.Property(aircraft => aircraft.Name).IsRequired().HasMaxLength(100).IsUnicode(true);
            builder.Property(aircraft => aircraft.Model).IsRequired().HasMaxLength(100).IsUnicode(true);
            builder.Property(aircraft => aircraft.Status).IsRequired().HasConversion<int>();
            builder.Property(aircraft => aircraft.CreatedAt).IsRequired().HasColumnType("datetime2");
            builder.Property(aircraft => aircraft.UpdatedAt).IsRequired().HasColumnType("datetime2");
        }
    }
}

