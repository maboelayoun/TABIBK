using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Reflection;
using System.Text.Json;
using System.Xml.Linq;
using TABIBK.Extensions;
using TABIBK.Models.Admin;
using TABIBK.Models.Common;
using TABIBK.Models.DoctorRequests;

namespace TABIBK.Controllers;

[Authorize]   // لاحقاً: [Authorize(Roles = "Admin")]
public class AdminController : Controller
{
    private readonly IWebHostEnvironment _environment;
    private readonly HttpClient _httpClient;
    public AdminController(
    IWebHostEnvironment environment,
    IHttpClientFactory httpClientFactory
    )
    {
        _environment = environment;
        _httpClient = httpClientFactory.CreateClient("Api");
    }
    // ===== لوحة التحكم =====
    public async Task< IActionResult> Index()
    {
        var doctors = await GetDoctors();
        var patients = await GetPatients();
        var activeDoctors = doctors.Count(x => x.IsActive);
        var activePatients = patients.Count(x => x.IsActive);
        var model = new AdminDashboardViewModel
        {
            AdminName = User.Identity?.Name ?? "المدير",
            PendingDoctorRequests = 12,
            ActiveDoctors = activeDoctors,
            //ActiveDoctors = Convert.ToInt32 (TempData["ActiveDoctors"]),
            RegisteredPatients = activePatients,
            TotalBookings = 1380,
            DoctorRequests = await GetRequests(),
            LatestBookings = GetBookings().Take(3).ToList()
        };
        return View(model);
    }

    // ===== طلبات الأطباء =====
    //public async Task<IActionResult> DoctorRequests(int ? id)
    //{
    //    ViewBag.SelectedId = id;
    //    return View(await GetRequests());
    //}

    public async Task<IActionResult> DoctorRequests(int page = 1, int pageSize = 10)
    {
        var all = await GetRequests();   // List<DoctorRequestItem>

        // الأحدث أولاً
        all = all.OrderByDescending(r => r.CreatedAt).ToList();

        return View(PagedResult<DoctorRequestItem>.Create(all, page, pageSize));
    }
    public async Task<IActionResult> DoctorRequestDetails(int id)
    {
        ViewBag.SelectedId = id;
        return View(await GetRequestByDoctorId(id));
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ApproveRequest(int id)
    {
        // TODO: نادِ الـ API لقبول الطلب
        var response = await _httpClient.PostAsync($"api/doctor-requests/{id}/approve",null);

        if (!response.IsSuccessStatusCode)
        {
            this.ToastError("تعذر تحميل بيانات طلب الطبيب"); 

            return RedirectToAction(nameof(DoctorRequests));
        }

        var doctorRequest = await response.Content.ReadFromJsonAsync<DoctorRequestItem>();

        if (doctorRequest == null)
        {
            this.ToastError("تعذر تحميل بيانات طلب الطبيب");

            return RedirectToAction(nameof(DoctorRequests));
        }
        else
        {
            this.ToastSuccess("تم قبول طلب الانضمام");
            return RedirectToAction(nameof(DoctorRequests));
        }
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task< IActionResult> RejectRequest(int id)
    {

        // TODO: نادِ الـ API لرفض الطلب

        //var response = await _httpClient.PostAsync($"api/doctor-requests/{id}/reject", null);

        var request = new
        {
            DoctorRequestId = id
        };

        var response = await _httpClient.PostAsJsonAsync(
            $"api/doctor-requests/{id}/reject", request);



        if (!response.IsSuccessStatusCode)
        {
            this.ToastError("تعذر رفض  طلب الطبيب");

            return RedirectToAction(nameof(DoctorRequests));
        }
        else {



                this.ToastDeleted("تم رفض طلب الانضمام");
                return RedirectToAction(nameof(DoctorRequests));
        

            }
        }



    // ===== الأطباء / المرضى / الحجوزات =====
 
    //public IActionResult Patients() => View(GetPatients());
    public IActionResult Bookings() => View(GetBookings());

    // ===== التخصصات =====
    //public async Task<IActionResult> Specialties() => View( await GetSpecialties());
    public async Task<IActionResult> Specialties(int page = 1, int pageSize = 5)
    {
        // استخدم نفس السطر اللي بتجيب بيه القائمة من الـ API حالياً، المهم تطلع List<SpecializationViewModel>
        var all = await _httpClient.GetFromJsonAsync<List<SpecializationViewModel>>("api/Specializations")
                  ?? new List<SpecializationViewModel>();

        // التقسيم هنا في الـ MVC (Skip/Take) من غير ما تغيّر في الـ API
        var model = PagedResult<SpecializationViewModel>.Create(all, page, pageSize);

        return View(model);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> AddSpecialty(CreateSpecializationViewModel model)
    {
        //if (model.IconUrl == null || model.IconUrl.Length == 0)
        //{
        //    TempData["Error"] = "من فضلك اختر صورة";
        //    return RedirectToAction("Specializations");
        //}
        if (model.IconUrl != null)
        {
            // Allowed extensions
            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".webp" };
            var extension = Path.GetExtension(model.IconUrl.FileName).ToLower();
            if (!allowedExtensions.Contains(extension))
            {
                TempData["Error"] = "نوع الصورة غير مسموح";
                return RedirectToAction("Specializations");
            }
        }
        using var content = new MultipartFormDataContent();

        content.Add(
            new StringContent(model.NameAr),
            "NameAr");

        content.Add(
            new StringContent(model.NameEn),
            "NameEn");

        if (model.IconUrl != null)
        {
            var imageContent = new StreamContent(
                model.IconUrl.OpenReadStream());

            imageContent.Headers.ContentType =
                new System.Net.Http.Headers.MediaTypeHeaderValue(
                    model.IconUrl.ContentType);

            content.Add(imageContent, "IconUrl",
                model.IconUrl.FileName);
        }

        var response =await  _httpClient.PostAsync("api/Specializations", content);

        if (response.IsSuccessStatusCode)
            this.ToastAdded($"تمت إضافة التخصص: {model.NameAr}");
        else
            TempData["Error"] = "حدث خطأ أثناء إضافة التخصص";

        return RedirectToAction(nameof(Specialties));
    }

    // ===== 2) الـ Actions: ضعها في AdminController =====
    // يحتاج: using System.Net.Http.Headers;  using TABIBK.Extensions;  using TABIBK.Models.Admin;

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> EditSpecialty(EditSpecializationViewModel model, int page = 1)
    {
        if (!ModelState.IsValid)
        {
            this.ToastError("تأكد من إدخال الاسم بالعربية والإنجليزية");
            return RedirectToAction(nameof(Specialties), new { page });
        }

        using var content = new MultipartFormDataContent();

        // ⚠️ ناقص في النسخة السابقة: الـ API بيقارن id الـ URL مع command.Id، فلازم نبعته
        content.Add(new StringContent(model.Id.ToString()), "Id");
        content.Add(new StringContent(model.NameAr), "NameAr");
        content.Add(new StringContent(model.NameEn), "NameEn");

        if (model.Icon is { Length: > 0 })
        {
            var file = new StreamContent(model.Icon.OpenReadStream());
            file.Headers.ContentType = new MediaTypeHeaderValue(model.Icon.ContentType);
            content.Add(file, "IconUrl", model.Icon.FileName);   // نفس اسم الـ property في UpdateSpecializationCommand
        }

        using var request = new HttpRequestMessage(HttpMethod.Put, $"api/Specializations/{model.Id}")
        {
            Content = content
        };

        // لو الـ API عليه [Authorize] لازم نبعت الـ token (اتخزّن في الـ cookie وقت تسجيل الدخول)
        var token = await HttpContext.GetTokenAsync("access_token");
        if (!string.IsNullOrEmpty(token))
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

        HttpResponseMessage response;
        try
        {
            response = await _httpClient.SendAsync(request);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"EditSpecialty exception: {ex.Message}");
            this.ToastError("تعذر الاتصال بالسيرفر");
            return RedirectToAction(nameof(Specialties), new { page });
        }

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            Console.WriteLine($"EditSpecialty failed: {(int)response.StatusCode} {error}");
            this.ToastError($"تعذر تعديل التخصص ({(int)response.StatusCode})");
            return RedirectToAction(nameof(Specialties), new { page });
        }

        this.ToastUpdated("تم تعديل التخصص بنجاح");
        return RedirectToAction(nameof(Specialties), new { page });
    }

    // ===== 3) الإضافة والحذف: استخدم نفس الـ Toast =====
    // بعد نجاح الإضافة:  this.ToastAdded("تمت إضافة التخصص بنجاح");
    // بعد نجاح الحذف:    this.ToastDeleted("تم حذف التخصص بنجاح");
    // عند فشل الـ API:   this.ToastError("تعذر إتمام العملية");




    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteSpecialty(int id, int page = 1)
    {
        using var request = new HttpRequestMessage(HttpMethod.Delete, $"api/Specializations/{id}");

        // لو الـ API عليه [Authorize] نبعت الـ token المخزّن في الـ cookie
        var token = await HttpContext.GetTokenAsync("access_token");
        if (!string.IsNullOrEmpty(token))
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

        HttpResponseMessage response;
        try
        {
            response = await _httpClient.SendAsync(request);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"DeleteSpecialty exception: {ex.Message}");
            this.ToastError("تعذر الاتصال بالسيرفر");
            return RedirectToAction(nameof(Specialties), new { page });
        }

        if (response.IsSuccessStatusCode)
        {
            this.ToastDeleted("تم حذف التخصص بنجاح");
        }
        else if (response.StatusCode == HttpStatusCode.NotFound)
        {
            this.ToastWarning("التخصص غير موجود، ربما تم حذفه من قبل");
        }
        else
        {
            var error = await response.Content.ReadAsStringAsync();
            Console.WriteLine($"DeleteSpecialty failed: {(int)response.StatusCode} {error}");

            // 400/409 غالباً معناها إن التخصص مرتبط بأطباء ومينفعش يتحذف
            this.ToastError(response.StatusCode is HttpStatusCode.BadRequest or HttpStatusCode.Conflict
                ? "لا يمكن حذف التخصص لأنه مرتبط ببيانات أخرى"
                : $"تعذر حذف التخصص ({(int)response.StatusCode})");
        }

        return RedirectToAction(nameof(Specialties), new { page });
    }


    // ===== الإعدادات =====
    [HttpGet]
    public IActionResult Settings() => View(new SettingsViewModel
    {
        PlatformName = "طبيبك",
        SupportPhone = "0000000000",
        SupportEmail = "support@tabibk.com"
    });

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Settings(SettingsViewModel model)
    {
        if (!ModelState.IsValid) return View(model);
        // TODO: احفظ الإعدادات عبر الـ API
        this.ToastUpdated("تم حفظ الإعدادات بنجاح");
        return RedirectToAction(nameof(Settings));
    }

    // ===== بيانات تجريبية (استبدلها بنداءات الـ API) =====
    private async Task<List<DoctorRequestItem>> GetRequests()
    {
        try
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, "api/doctor-requests");

            var token = await HttpContext.GetTokenAsync("access_token");
            if (!string.IsNullOrEmpty(token))
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var response = await _httpClient.SendAsync(request);

            if (!response.IsSuccessStatusCode)
            {
                this.ToastError($"يوجد خطأ في عرض الطلبات ({(int)response.StatusCode})");
                return new List<DoctorRequestItem>();
            }

            //return await response.Content.ReadFromJsonAsync<List<DoctorRequestItem>>()
            //       ?? new List<DoctorRequestItem>();
                        var requests = await response.Content
                        .ReadFromJsonAsync<List<DoctorRequestItem>>()
                        ?? new List<DoctorRequestItem>();

            ViewBag.DoctorRequestsCount = requests.Count;

            return requests;
        }
        catch (HttpRequestException)
        {
            this.ToastError("تعذر الاتصال بالسيرفر");
            return new List<DoctorRequestItem>();
        }
    }

    private async Task<DoctorRequestItem> GetRequestByDoctorId(int id)
    {
        try
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, $"api/doctor-requests/{id}");

            var token = await HttpContext.GetTokenAsync("access_token");
            if (!string.IsNullOrEmpty(token))
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var response = await _httpClient.SendAsync(request);

            if (!response.IsSuccessStatusCode)
            {
                this.ToastError($"يوجد خطأ في عرض الطلبات ({(int)response.StatusCode})");
                return new DoctorRequestItem();
            }

            return await response.Content.ReadFromJsonAsync<DoctorRequestItem>()
                   ?? new DoctorRequestItem();
        }
        catch (HttpRequestException)
        {
            this.ToastError("تعذر الاتصال بالسيرفر");
            return new DoctorRequestItem();
        }
    }

    private static List<BookingRow> GetBookings() => new()
    {
        new() { PatientName = "محمد إبراهيم", DoctorName = "د. خالد منصور", Date = "10 ديسمبر 2026 - 10:00 ص", Status = "Confirmed" },
        new() { PatientName = "هبة أحمد",     DoctorName = "د. سارة محمد",  Date = "10 ديسمبر 2026 - 02:30 م", Status = "Pending" },
        new() { PatientName = "علي محمود",    DoctorName = "د. عمر حسن",    Date = "09 ديسمبر 2026 - 06:00 م", Status = "Completed" },
        new() { PatientName = "نورا سمير",    DoctorName = "د. منى عادل",   Date = "08 ديسمبر 2026 - 12:00 م", Status = "Completed" },
    };
    public async Task<IActionResult> Doctors(int page = 1, int pageSize = 10)
    {
        var all = await GetDoctors();   // List<DoctorListItem>
        all = all.OrderBy(d => d.FullName).ToList();

        return View(PagedResult<DoctorListItem>.Create(all, page, pageSize));
    }

    private async Task<List<DoctorListItem>> GetDoctors()
    {



        List<DoctorListItem> doctors = new List<DoctorListItem>();

        try
        {
            // الـ _httpClient عنده BaseAddress = https://localhost:52118/
            // فالمسار النسبي "api/Doctors" = https://localhost:52118/api/Doctors
            using var request = new HttpRequestMessage(HttpMethod.Get, "api/Doctors");

            // الـ endpoint للأدمن فقط ([Authorize(Roles = "Admin")]) فلازم نبعت الـ token
            var token = await HttpContext.GetTokenAsync("access_token");
            if (!string.IsNullOrEmpty(token))
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var response = await _httpClient.SendAsync(request);

            if (response.IsSuccessStatusCode)
            {
                doctors = await response.Content.ReadFromJsonAsync<List<DoctorListItem>>() ?? new();
                TempData["ActiveDoctors"] = doctors.Count(d => d.IsActive);
             
            }
            else
            {
                var error = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"GET api/Doctors failed: {(int)response.StatusCode} {error}");
                this.ToastError($"تعذر تحميل الأطباء ({(int)response.StatusCode})");
            }
        }
        catch (HttpRequestException ex)
        {
            Console.WriteLine($"GET api/Doctors exception: {ex.Message}");
            this.ToastError("تعذر الاتصال بالسيرفر");
        }

       return doctors;
    }
 

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> SetDoctorStatus(int id, bool isActive, int page = 1)
    {
        try
        {
            using var request = new HttpRequestMessage(HttpMethod.Put, $"api/Doctors/{id}/status")
            {
                Content = JsonContent.Create(new { isActive })      // { "isActive": true/false }
            };

            var token = await HttpContext.GetTokenAsync("access_token");
            if (!string.IsNullOrEmpty(token))
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var response = await _httpClient.SendAsync(request);

            if (response.IsSuccessStatusCode)
            {
                if (isActive) this.ToastSuccess("تم تفعيل الطبيب");
                else this.ToastWarning("تم إيقاف الطبيب، ولن يتمكن من تسجيل الدخول");
            }
            else
            {
                var error = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"SetDoctorStatus failed: {(int)response.StatusCode} {error}");
                this.ToastError($"تعذر تغيير الحالة ({(int)response.StatusCode})");
            }
        }
        catch (HttpRequestException ex)
        {
            Console.WriteLine($"SetDoctorStatus exception: {ex.Message}");
            this.ToastError("تعذر الاتصال بالسيرفر");
        }

        return RedirectToAction(nameof(Doctors), new { page });
    }



    private  async Task< List<SpecializationViewModel>> GetSpecialties() 
    {
    
        
        var response = await _httpClient.GetAsync("api/Specializations");

        if (!response.IsSuccessStatusCode)
        {
            TempData["Error"] = "يوجد خطا ف عرض التخصصات";
        }

        var json = await response.Content.ReadAsStringAsync();

        var specialties = JsonSerializer.Deserialize<List<SpecializationViewModel>>(
            json,
            new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });
        if(specialties is null)
        {
            TempData["Error"] = "لا توجد تخصصات للعرض";
        }
        return specialties ?? new List<SpecializationViewModel>();
    
  
    }
    // ======================================================================
    //  ضعه في AdminController (واستبدل action الـ Patients القديمة اللي بتستخدم بيانات تجريبية)
    //  يحتاج:  using System.Net.Http.Headers;
    //          using Microsoft.AspNetCore.Authentication;
    //          using TABIBK.Extensions;
    //          using TABIBK.Models.Admin;
    //          using TABIBK.Models.Common;
    // ======================================================================

    // ===== صفحة المرضى =====

    public async Task<IActionResult> Patients(int page = 1, int pageSize = 10)
    {
        var all = await GetPatients();
        all = all.OrderBy(p => p.FullName).ToList();

        return View(PagedResult<PatientListItem>.Create(all, page, pageSize));
    }

    // private علشان ما تتحسبش action
    private async Task<List<PatientListItem>> GetPatients()
    {
        var patients = new List<PatientListItem>();

        try
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, "api/Patients");

            var token = await HttpContext.GetTokenAsync("access_token");
            if (!string.IsNullOrEmpty(token))
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var response = await _httpClient.SendAsync(request);

            if (response.IsSuccessStatusCode)
            {
                patients = await response.Content.ReadFromJsonAsync<List<PatientListItem>>() ?? new();
            }
            else
            {
                var error = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"GET api/Patients failed: {(int)response.StatusCode} {error}");
                this.ToastError($"تعذر تحميل المرضى ({(int)response.StatusCode})");
            }
        }
        catch (HttpRequestException ex)
        {
            Console.WriteLine($"GET api/Patients exception: {ex.Message}");
            this.ToastError("تعذر الاتصال بالسيرفر");
        }

        return patients;
    }

    // ===== تفعيل / إيقاف المريض =====
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> SetPatientStatus(int id, bool isActive, int page = 1)
    {
        try
        {
            using var request = new HttpRequestMessage(HttpMethod.Put, $"api/Patients/{id}/status")
            {
                Content = JsonContent.Create(new { id, isActive })     // { "id": 5, "isActive": true/false }
            };

            var token = await HttpContext.GetTokenAsync("access_token");
            if (!string.IsNullOrEmpty(token))
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var response = await _httpClient.SendAsync(request);

            if (response.IsSuccessStatusCode)
            {
                if (isActive) this.ToastSuccess("تم تفعيل المريض");
                else this.ToastWarning("تم إيقاف المريض، ولن يتمكن من تسجيل الدخول");
            }
            else
            {
                var error = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"SetPatientStatus failed: {(int)response.StatusCode} {error}");
                this.ToastError($"تعذر تغيير الحالة ({(int)response.StatusCode})");
            }
        }
        catch (HttpRequestException ex)
        {
            Console.WriteLine($"SetPatientStatus exception: {ex.Message}");
            this.ToastError("تعذر الاتصال بالسيرفر");
        }

        return RedirectToAction(nameof(Patients), new { page });
    }
}
