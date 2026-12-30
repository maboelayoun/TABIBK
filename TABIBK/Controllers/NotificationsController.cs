using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using TABIBK.Models.Notifications;

namespace TABIBK.Controllers;

[Authorize]
[Route("Notifications")]
public class NotificationsController : Controller
{
    private readonly HttpClient _httpClient;

    public NotificationsController(
        IHttpClientFactory httpClientFactory)
    {
        _httpClient = httpClientFactory.CreateClient("Api");
    }

    private async Task<string?> GetAccessTokenAsync()
    {
        return await HttpContext.GetTokenAsync("access_token");
    }

    [HttpGet("latest")]
    public async Task<IActionResult> Latest(
        CancellationToken cancellationToken)
    {
        var token = await GetAccessTokenAsync();

        if (string.IsNullOrWhiteSpace(token))
            return Unauthorized();

        using var request = new HttpRequestMessage(
            HttpMethod.Get,
            "api/Notifications/my");

        request.Headers.Authorization =
            new AuthenticationHeaderValue("Bearer", token);

        using var response = await _httpClient.SendAsync(
            request,
            cancellationToken);

        if (response.StatusCode == HttpStatusCode.Unauthorized)
            return Unauthorized();

        if (!response.IsSuccessStatusCode)
            return StatusCode(502, new
            {
                message = "تعذر تحميل الإشعارات."
            });

        var notifications = await response.Content
            .ReadFromJsonAsync<List<NotificationViewModel>>(
                cancellationToken: cancellationToken);

        return Json(
            (notifications ?? new List<NotificationViewModel>())
            .OrderByDescending(n => n.Id)
            .Take(5)
            .ToList());
    }

    [HttpGet("unread-count")]
    public async Task<IActionResult> UnreadCount(
        CancellationToken cancellationToken)
    {
        var token = await GetAccessTokenAsync();

        if (string.IsNullOrWhiteSpace(token))
            return Unauthorized();

        using var request = new HttpRequestMessage(
            HttpMethod.Get,
            "api/Notifications/unread-count");

        request.Headers.Authorization =
            new AuthenticationHeaderValue("Bearer", token);

        using var response = await _httpClient.SendAsync(
            request,
            cancellationToken);

        if (response.StatusCode == HttpStatusCode.Unauthorized)
            return Unauthorized();

        if (!response.IsSuccessStatusCode)
            return StatusCode(502, new
            {
                message = "تعذر تحميل عدد الإشعارات."
            });

        var result = await response.Content
            .ReadFromJsonAsync<UnreadCountResponse>(
                cancellationToken: cancellationToken);

        return Json(new { count = result?.Count ?? 0 });
    }

    [HttpPost("{id:int}/read")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MarkAsRead(
        int id,
        CancellationToken cancellationToken)
    {
        var token = await GetAccessTokenAsync();

        if (string.IsNullOrWhiteSpace(token))
            return Unauthorized();

        using var request = new HttpRequestMessage(
            HttpMethod.Put,
            $"api/Notifications/{id}/read");

        request.Headers.Authorization =
            new AuthenticationHeaderValue("Bearer", token);

        using var response = await _httpClient.SendAsync(
            request,
            cancellationToken);

        if (response.StatusCode == HttpStatusCode.NotFound)
            return NotFound(new
            {
                message = "الإشعار غير موجود."
            });

        if (!response.IsSuccessStatusCode)
            return StatusCode(502, new
            {
                message = "تعذر تحديث حالة الإشعار."
            });

        return Ok(new
        {
            message = "تم تحديد الإشعار كمقروء."
        });
    }

    private sealed class UnreadCountResponse
    {
        public int Count { get; set; }
    }
}