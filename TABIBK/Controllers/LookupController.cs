using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace TABIBK.Controllers;

/// <summary>
/// بيانات عامة للقوايم المنسدلة (المراكز والقرى) للصفحات اللي مش محتاجة تسجيل دخول
/// (الصفحة الرئيسية وصفحة البحث). نفس فكرة Doctor/Locations بس من غير token.
/// </summary>
[AllowAnonymous]
public class LookupController : Controller
{
    private readonly HttpClient _httpClient;

    public LookupController(IHttpClientFactory factory)
    {
        _httpClient = factory.CreateClient("Api");
    }

    // GET /Lookup/Locations?level=districts&parentId=5   ← مراكز المحافظة 5
    // GET /Lookup/Locations?level=villages&parentId=12   ← قرى المركز 12
    [HttpGet]
    [ResponseCache(Duration = 3600, Location = ResponseCacheLocation.Client)]
    public async Task<IActionResult> Locations(string level, int parentId)
    {
        var url = level switch
        {
            "districts" => $"api/Locations/governorates/{parentId}/districts",
            "villages"  => $"api/Locations/districts/{parentId}/villages",
            _           => null
        };
        if (url is null || parentId <= 0) return BadRequest();

        try
        {
            var response = await _httpClient.GetAsync(url);
            if (!response.IsSuccessStatusCode) return StatusCode((int)response.StatusCode);

            return Content(await response.Content.ReadAsStringAsync(), "application/json");
        }
        catch (HttpRequestException ex)
        {
            Console.WriteLine($"Lookup/Locations exception: {ex.Message}");
            return StatusCode(502);
        }
    }
}
