namespace Marcai.Application.Customers;

public sealed record CreateCustomerRequest(
    string Name,
    string Email,
    string Password);
