using Marcai.Application.Availability;
using Microsoft.AspNetCore.Mvc;

namespace Marcai.Api.Controllers;

[ApiController]
[Route("api/availability-slots")]
public sealed class AvailabilitySlotsController : ControllerBase
{
    [HttpGet]
    public IActionResult GetAll()
    {
        return StatusCode(StatusCodes.Status501NotImplemented, new
        {
            message = "Availability slot listing is scaffolded but not implemented yet."
        });
    }

    [HttpGet("{id:guid}")]
    public IActionResult GetById(Guid id)
    {
        return StatusCode(StatusCodes.Status501NotImplemented, new
        {
            message = $"Availability slot detail endpoint for '{id}' is scaffolded but not implemented yet."
        });
    }

    [HttpPost]
    public IActionResult Create([FromBody] CreateAvailabilitySlotRequest request)
    {
        return StatusCode(StatusCodes.Status501NotImplemented, new
        {
            message = "Availability slot creation is scaffolded but not implemented yet.",
            payload = request
        });
    }

    [HttpPut("{id:guid}")]
    public IActionResult Update(Guid id, [FromBody] UpdateAvailabilitySlotRequest request)
    {
        return StatusCode(StatusCodes.Status501NotImplemented, new
        {
            message = $"Availability slot update for '{id}' is scaffolded but not implemented yet.",
            payload = request
        });
    }

    [HttpDelete("{id:guid}")]
    public IActionResult Delete(Guid id)
    {
        return StatusCode(StatusCodes.Status501NotImplemented, new
        {
            message = $"Availability slot deletion for '{id}' is scaffolded but not implemented yet."
        });
    }
}
