namespace Marcai.Application.Availability;

public sealed record UpdateAvailabilitySlotRequest(
    DayOfWeek DayOfWeek,
    TimeSpan StartTime,
    TimeSpan EndTime,
    bool IsEnabled);
