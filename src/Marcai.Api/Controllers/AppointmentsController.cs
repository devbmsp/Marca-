using Marcai.Application.Appointments;
using Microsoft.AspNetCore.Mvc;

namespace Marcai.Api.Controllers;

[ApiController]
[Route("api/appointments")]
public sealed class AppointmentsController : ControllerBase
{
    [HttpGet]
    public IActionResult GetAll()
    {
        return StatusCode(StatusCodes.Status501NotImplemented, new
        {
            message = "Appointment listing is scaffolded but not implemented yet."
        });
    }

    [HttpGet("{id:guid}")]
    public IActionResult GetById(Guid id)
    {
        return StatusCode(StatusCodes.Status501NotImplemented, new
        {
            message = $"Appointment detail endpoint for '{id}' is scaffolded but not implemented yet."
        });
    }

    [HttpPost]
    public IActionResult Create([FromBody] CreateAppointmentRequest request)
    {
        return StatusCode(StatusCodes.Status501NotImplemented, new
        {
            message = "Appointment creation is scaffolded but not implemented yet.",
            payload = request
        });
    }

    [HttpPut("{id:guid}")]
    public IActionResult Update(Guid id, [FromBody] UpdateAppointmentRequest request)
    {
        return StatusCode(StatusCodes.Status501NotImplemented, new
        {
            message = $"Appointment update for '{id}' is scaffolded but not implemented yet.",
            payload = request
        });
    }

    [HttpDelete("{id:guid}")]
    public IActionResult Delete(Guid id)
    {
        return StatusCode(StatusCodes.Status501NotImplemented, new
        {
            message = $"Appointment deletion for '{id}' is scaffolded but not implemented yet."
        });
    }
}
