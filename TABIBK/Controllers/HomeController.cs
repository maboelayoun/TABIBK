using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net.Http;
using TABIBK.Domain.Entities;
using TABIBK.Models;
using TABIBK.Models.Common;
using TABIBK.Models.Doctors;

namespace TABIBK.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly HttpClient _httpClient;


        public HomeController(ILogger<HomeController> logger, IHttpClientFactory httpClientFactory)
        {
            _logger = logger;
            _httpClient = httpClientFactory.CreateClient("Api");
        }


        [HttpGet]
        public async Task<IActionResult> Index(
            string? doctorName,
            int? specialtyId,
            int? governorateId,
            int? districtId,
            int? villageId,
            bool search = false,
            int page = 1,
            int pageSize = 6)
        {
            page = Math.Max(1, page);
            pageSize = Math.Clamp(pageSize, 5, 100);

            //List<SpecializationDto> specializations = new();

            PagedResultDto<DoctorSearchResultDto> doctors = new();

            // 1. Load Specializations
            List<SpecializationDto> specializations = new();

            try
            {
                using var response = await _httpClient.GetAsync(
                    "api/Specializations");

                response.EnsureSuccessStatusCode();

                var result = await response.Content
                    .ReadFromJsonAsync<List<SpecializationDto>>();

                specializations = result?
                    .Where(x => x.IsActive)
                    .OrderBy(x => x.NameAr)
                    .ToList()
                    ?? new List<SpecializationDto>();
            }
            catch (Exception ex) when (
                ex is HttpRequestException ||
                ex is TaskCanceledException ||
                ex is System.Text.Json.JsonException)
            {
                _logger.LogError(
                    ex,
                    "Failed to load specializations on Home Page");

                ModelState.AddModelError(
                    string.Empty,
                    "تعذر تحميل التخصصات حاليًا.");
            }

            // 2. Determine search mode
            bool isSearching =
                search ||
                !string.IsNullOrWhiteSpace(doctorName) ||
                specialtyId.HasValue ||
                governorateId.HasValue ||
                districtId.HasValue ||
                villageId.HasValue;

            // 3. Build API query parameters
            var parameters = new Dictionary<string, string?>
            {
                ["distinctDoctors"] = (!isSearching).ToString().ToLowerInvariant(),
                ["doctorName"] = doctorName,
                ["specialtyId"] = specialtyId?.ToString(),
                ["governorateId"] = governorateId?.ToString(),
                ["districtId"] = districtId?.ToString(),
                ["villageId"] = villageId?.ToString(),
                ["page"] = page.ToString(),
                ["pageSize"] = pageSize.ToString()
            };

            var queryString = string.Join("&",
                parameters
                    .Where(x => !string.IsNullOrWhiteSpace(x.Value))
                    .Select(x =>
                        $"{Uri.EscapeDataString(x.Key)}={Uri.EscapeDataString(x.Value!)}"));

            // 4. Load Doctors / Matching Clinics
            try
            {
                doctors = await _httpClient
                    .GetFromJsonAsync<PagedResultDto<DoctorSearchResultDto>>(
                        $"api/Doctors/search?{queryString}")
                    ?? new();
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(
                    ex,
                    "Failed to load doctors from TABIBK API");
            }
            catch (System.Text.Json.JsonException ex)
            {
                _logger.LogError(
                    ex,
                    "Invalid doctors response from TABIBK API");
            }

            // 5. Build Home Page ViewModel
            var model = new HomePageViewModel
            {
                Specializations = specializations,

                Doctors = doctors.Items,

                Governorates = await GetGovernoratesAsync(),

                IsSearching = isSearching,

                CurrentPage = doctors.Page,

                PageSize = doctors.PageSize,

                TotalCount = doctors.TotalCount,

                TotalPages = doctors.TotalPages
            };

            return View(model);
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

        private async Task<List<LocationOption>> GetGovernoratesAsync()
        {
            try
            {

                var result = await _httpClient.GetFromJsonAsync<List<LocationOption>>("api/Locations/governorates") ?? new();
                // الـ endpoint عام (AllowAnonymous) فمش محتاج token
                return await _httpClient.GetFromJsonAsync<List<LocationOption>>("api/Locations/governorates") ?? new();
            }
            catch (HttpRequestException ex)
            {
                Console.WriteLine($"GET governorates exception: {ex.Message}");
                return new List<LocationOption>();
            }
        }
    }
}
