using Marcai.Domain.Customers;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Marcai.Infrastructure.Persistence.Configurations;

public sealed class CustomerConfiguration : IEntityTypeConfiguration<Customer>
{
    public void Configure(EntityTypeBuilder<Customer> builder)
    {
        builder.ToTable("Customers");

        builder.HasKey(customer => customer.Id);

        builder.Property(customer => customer.Name)
            .HasMaxLength(120)
            .IsRequired();

        builder.Property(customer => customer.Email)
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(customer => customer.PasswordHash)
            .HasMaxLength(255)
            .IsRequired();

        builder.Property(customer => customer.CreatedAt)
            .IsRequired();

        builder.HasIndex(customer => customer.Email)
            .IsUnique();
    }
}
