namespace Marcai.Application.Services;

public sealed record CreateServiceOfferingRequest(
    string Name,
    string? Description,
    decimal Price,
    int DurationInMinutes);
