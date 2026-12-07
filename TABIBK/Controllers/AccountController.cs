using Microsoft.AspNetCore.Mvc;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using TABIBK.Models;

public class AccountController : Controller
{
    private readonly HttpClient _httpClient;

    public AccountController(IHttpClientFactory httpClientFactory)
    {
        _httpClient = httpClientFactory.CreateClient();
    }

    [HttpGet]
    public IActionResult Login()
    {
        return View();
    }

    
    [HttpPost]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        //var client = _httpClient.CreateClient();

        var request = new
        {
            PhoneNumber = model.PhoneNumber,
            password = model.Password
        };

        var content = new StringContent(
            JsonSerializer.Serialize(request),
            Encoding.UTF8,
            "application/json");

            var response = await _httpClient.PostAsync(
            "https://localhost:52118/api/Auth/login",
            content);   
        if (!response.IsSuccessStatusCode)
        {
            return BadRequest("Login Failed");
        }

        var result = await response.Content.ReadAsStringAsync();


        return Ok(result);
    }
}