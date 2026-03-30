namespace Marcai.Application.Customers;

public sealed record UpdateCustomerRequest(
    string Name,
    string Email,
    string? Password);
