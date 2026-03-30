using Marcai.Application.Customers;
using Microsoft.AspNetCore.Mvc;

namespace Marcai.Api.Controllers;

[ApiController]
[Route("api/customers")]
public sealed class CustomersController : ControllerBase
{
    [HttpGet]
    public IActionResult GetAll()
    {
        return StatusCode(StatusCodes.Status501NotImplemented, new
        {
            message = "Customer listing is scaffolded but not implemented yet."
        });
    }

    [HttpGet("{id:guid}")]
    public IActionResult GetById(Guid id)
    {
        return StatusCode(StatusCodes.Status501NotImplemented, new
        {
            message = $"Customer detail endpoint for '{id}' is scaffolded but not implemented yet."
        });
    }

    [HttpPost]
    public IActionResult Create([FromBody] CreateCustomerRequest request)
    {
        return StatusCode(StatusCodes.Status501NotImplemented, new
        {
            message = "Customer creation is scaffolded but not implemented yet.",
            payload = request
        });
    }

    [HttpPut("{id:guid}")]
    public IActionResult Update(Guid id, [FromBody] UpdateCustomerRequest request)
    {
        return StatusCode(StatusCodes.Status501NotImplemented, new
        {
            message = $"Customer update for '{id}' is scaffolded but not implemented yet.",
            payload = request
        });
    }

    [HttpDelete("{id:guid}")]
    public IActionResult Delete(Guid id)
    {
        return StatusCode(StatusCodes.Status501NotImplemented, new
        {
            message = $"Customer deletion for '{id}' is scaffolded but not implemented yet."
        });
    }
}
