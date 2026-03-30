using Marcai.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace Marcai.Api.Controllers;

[ApiController]
[Route("api/services")]
public sealed class ServicesController : ControllerBase
{
    [HttpGet]
    public IActionResult GetAll()
    {
        return StatusCode(StatusCodes.Status501NotImplemented, new
        {
            message = "Service listing is scaffolded but not implemented yet."
        });
    }

    [HttpGet("{id:guid}")]
    public IActionResult GetById(Guid id)
    {
        return StatusCode(StatusCodes.Status501NotImplemented, new
        {
            message = $"Service detail endpoint for '{id}' is scaffolded but not implemented yet."
        });
    }

    [HttpPost]
    public IActionResult Create([FromBody] CreateServiceOfferingRequest request)
    {
        return StatusCode(StatusCodes.Status501NotImplemented, new
        {
            message = "Service creation is scaffolded but not implemented yet.",
            payload = request
        });
    }

    [HttpPut("{id:guid}")]
    public IActionResult Update(Guid id, [FromBody] UpdateServiceOfferingRequest request)
    {
        return StatusCode(StatusCodes.Status501NotImplemented, new
        {
            message = $"Service update for '{id}' is scaffolded but not implemented yet.",
            payload = request
        });
    }

    [HttpDelete("{id:guid}")]
    public IActionResult Delete(Guid id)
    {
        return StatusCode(StatusCodes.Status501NotImplemented, new
        {
            message = $"Service deletion for '{id}' is scaffolded but not implemented yet."
        });
    }
}
