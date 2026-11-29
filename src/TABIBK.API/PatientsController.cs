using Microsoft.AspNetCore.Mvc;

namespace TABIBK.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PatientsController : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        return Ok("Patients endpoint working");
    }
}
