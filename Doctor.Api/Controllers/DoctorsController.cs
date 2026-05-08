using Doctors.Api.Data;
using Microsoft.AspNetCore.Mvc;

namespace Doctors.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DoctorsController : ControllerBase
{
    [HttpGet("{id:guid}")]
    public IActionResult GetDoctor(Guid id)
    {
        var doctor = DoctorRepository.GetDoctor(id);

        if (doctor is null)
            return NotFound();

        return Ok(doctor);
    }
}