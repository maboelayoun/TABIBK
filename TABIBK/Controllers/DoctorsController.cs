using Microsoft.AspNetCore.Mvc;
using TABIBK.Models;

namespace TABIBK.Controllers;

public class DoctorsController : Controller
{
    [HttpGet("doctors/{slug}")]
    public IActionResult Details(string slug, string? clinic)
    {
        var profile = DoctorDirectory.Find(slug);
        if (profile is null)
        {
            return NotFound();
        }

        var specialty = DoctorSearchOptions.Specialties.First(option => option.Id == profile.Doctor.SpecialtyId);
        var selectedClinic = profile.Clinics.FirstOrDefault(option => option.Id == clinic) ?? profile.Clinics[0];
        return View(new DoctorProfileViewModel(profile, specialty, selectedClinic));
    }
}
