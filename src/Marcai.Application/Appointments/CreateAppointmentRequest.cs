namespace Marcai.Application.Appointments;

public sealed record CreateAppointmentRequest(
    Guid CustomerId,
    Guid ServiceOfferingId,
    DateTime ScheduledAt,
    string? Notes);
