using Appointments.App.Commands;
using Appointments.App.Dtos;
using Appointments.App.Queries;
using Appointments.Domain;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Appointments.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AppointmentsController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Appointment>>> GetAppointments()
    {
        var result = await mediator.Send(new GetAllAppointmentsQuery());
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<AppointmentDetailsDto>> GetAppointment(Guid id)
    {
        var result = await mediator.Send(new GetAppointmentByIdQuery(id));

        if (result is null)
            return NotFound();

        return Ok(result);
    }

    [HttpGet("GetAppointmentsByPatientId/{patientId:guid}")]
    public async Task<ActionResult<IEnumerable<AppointmentByPatientIdDto>>> GetAppointmentsByPatientId(
        Guid patientId)
    {
        var result = await mediator.Send(new GetAppointmentsByPatientQuery(patientId));
        return Ok(result);
    }

    [HttpPost]
    public async Task<ActionResult<Appointment>> PostAppointment(
        CreateAppointmentCommand command)
    {
        var appointment = await mediator.Send(command);
        return CreatedAtAction(
            nameof(GetAppointment),
            new { id = appointment.AppointmentId },
            appointment);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> PutAppointment(
        Guid id,
        UpdateAppointmentCommand command)
    {
        if (id != command.AppointmentId)
            return BadRequest("ID in URL does not match ID in request body.");

        var updated = await mediator.Send(command);

        if (!updated)
            return NotFound();

        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteAppointment(Guid id)
    {
        var deleted = await mediator.Send(new DeleteAppointmentCommand(id));

        if (!deleted)
            return NotFound();

        return NoContent();
    }
}
