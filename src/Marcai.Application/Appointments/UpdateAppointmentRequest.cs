namespace Marcai.Application.Appointments;

public sealed record UpdateAppointmentRequest(
    DateTime ScheduledAt,
    string Status,
    string? Notes);
