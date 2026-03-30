using Marcai.Domain.Customers;
using Marcai.Domain.Services;
using Marcai.Domain.Shared;

namespace Marcai.Domain.Appointments;

public sealed class Appointment : Entity
{
    public Guid CustomerId { get; set; }
    public Customer? Customer { get; set; }
    public Guid ServiceOfferingId { get; set; }
    public ServiceOffering? ServiceOffering { get; set; }
    public DateTime ScheduledAt { get; set; }
    public string Status { get; set; } = "Pending";
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
