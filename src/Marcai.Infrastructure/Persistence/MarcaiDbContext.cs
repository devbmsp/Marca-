using Marcai.Domain.Appointments;
using Marcai.Domain.Availability;
using Marcai.Domain.Customers;
using Marcai.Domain.Services;
using Microsoft.EntityFrameworkCore;

namespace Marcai.Infrastructure.Persistence;

public sealed class MarcaiDbContext : DbContext
{
    public MarcaiDbContext(DbContextOptions<MarcaiDbContext> options) : base(options)
    {
    }

    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<ServiceOffering> ServiceOfferings => Set<ServiceOffering>();
    public DbSet<AvailabilitySlot> AvailabilitySlots => Set<AvailabilitySlot>();
    public DbSet<Appointment> Appointments => Set<Appointment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(MarcaiDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}
