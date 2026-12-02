using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using TABIBK.Models;

namespace TABIBK.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index(string? specialty, string? governorate, string? city, bool search = false)
        {
            return search
                ? RedirectToAction("Index", "Search", new { specialty, governorate, city })
                : View(new HomePageViewModel());
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
