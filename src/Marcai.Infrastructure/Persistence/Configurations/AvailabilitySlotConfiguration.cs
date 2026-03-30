using Marcai.Domain.Availability;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Marcai.Infrastructure.Persistence.Configurations;

public sealed class AvailabilitySlotConfiguration : IEntityTypeConfiguration<AvailabilitySlot>
{
    public void Configure(EntityTypeBuilder<AvailabilitySlot> builder)
    {
        builder.ToTable("AvailabilitySlots");

        builder.HasKey(availabilitySlot => availabilitySlot.Id);

        builder.Property(availabilitySlot => availabilitySlot.DayOfWeek)
            .IsRequired();

        builder.Property(availabilitySlot => availabilitySlot.StartTime)
            .HasColumnType("time")
            .IsRequired();

        builder.Property(availabilitySlot => availabilitySlot.EndTime)
            .HasColumnType("time")
            .IsRequired();

        builder.Property(availabilitySlot => availabilitySlot.IsEnabled)
            .IsRequired();

        builder.Property(availabilitySlot => availabilitySlot.CreatedAt)
            .IsRequired();
    }
}
