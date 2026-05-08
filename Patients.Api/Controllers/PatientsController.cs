using Microsoft.AspNetCore.Mvc;
using PatientsApi.Data;

namespace PatientsApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PatientsController : ControllerBase
{
    [HttpGet("{id:guid}")]
    public IActionResult GetPatient(Guid id)
    {
        var patient = PatientRepository.GetPatient(id);

        if (patient is null)
            return NotFound();

        return Ok(patient);
    }
}