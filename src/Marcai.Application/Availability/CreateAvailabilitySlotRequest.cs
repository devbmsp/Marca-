namespace Marcai.Application.Availability;

public sealed record CreateAvailabilitySlotRequest(
    DayOfWeek DayOfWeek,
    TimeSpan StartTime,
    TimeSpan EndTime);
