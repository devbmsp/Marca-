namespace Marcai.Application.Services;

public sealed record UpdateServiceOfferingRequest(
    string Name,
    string? Description,
    decimal Price,
    int DurationInMinutes,
    bool IsActive);
