using Microsoft.AspNetCore.Mvc;

namespace TABIBK.Controllers;

public class AccountController : Controller
{
    [HttpGet("account/login")]
    public IActionResult Login() => View();

    [HttpGet("account/register")]
    public IActionResult Register() => View();

    [HttpGet("account/verify-email")]
    public IActionResult VerifyEmail() => View();
}
