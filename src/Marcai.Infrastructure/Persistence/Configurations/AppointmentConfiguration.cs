using Marcai.Domain.Appointments;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Marcai.Infrastructure.Persistence.Configurations;

public sealed class AppointmentConfiguration : IEntityTypeConfiguration<Appointment>
{
    public void Configure(EntityTypeBuilder<Appointment> builder)
    {
        builder.ToTable("Appointments");

        builder.HasKey(appointment => appointment.Id);

        builder.Property(appointment => appointment.ScheduledAt)
            .IsRequired();

        builder.Property(appointment => appointment.Status)
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(appointment => appointment.Notes)
            .HasMaxLength(500);

        builder.Property(appointment => appointment.CreatedAt)
            .IsRequired();

        builder.HasOne(appointment => appointment.Customer)
            .WithMany(customer => customer.Appointments)
            .HasForeignKey(appointment => appointment.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(appointment => appointment.ServiceOffering)
            .WithMany(serviceOffering => serviceOffering.Appointments)
            .HasForeignKey(appointment => appointment.ServiceOfferingId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(appointment => appointment.CustomerId);
        builder.HasIndex(appointment => appointment.ServiceOfferingId);
    }
}
