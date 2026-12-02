using Microsoft.AspNetCore.Mvc;
using TABIBK.Models;

namespace TABIBK.Controllers;

public class SearchController : Controller
{
    [HttpGet("search")]
    public IActionResult Index([FromQuery] DoctorSearchQuery query) => View(new DoctorSearchViewModel(query));
}
