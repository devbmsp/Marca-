using Marcai.Domain.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Marcai.Infrastructure.Persistence.Configurations;

public sealed class ServiceOfferingConfiguration : IEntityTypeConfiguration<ServiceOffering>
{
    public void Configure(EntityTypeBuilder<ServiceOffering> builder)
    {
        builder.ToTable("ServiceOfferings");

        builder.HasKey(serviceOffering => serviceOffering.Id);

        builder.Property(serviceOffering => serviceOffering.Name)
            .HasMaxLength(120)
            .IsRequired();

        builder.Property(serviceOffering => serviceOffering.Description)
            .HasMaxLength(500);

        builder.Property(serviceOffering => serviceOffering.Price)
            .HasColumnType("decimal(10,2)")
            .IsRequired();

        builder.Property(serviceOffering => serviceOffering.DurationInMinutes)
            .IsRequired();

        builder.Property(serviceOffering => serviceOffering.IsActive)
            .IsRequired();

        builder.Property(serviceOffering => serviceOffering.CreatedAt)
            .IsRequired();

        builder.HasIndex(serviceOffering => serviceOffering.Name)
            .IsUnique();
    }
}
