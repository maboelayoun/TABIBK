using Microsoft.AspNetCore.Mvc;

namespace TABIBK.Extensions;

/// <summary>
/// تخزّن رسالة الـ Toast في TempData، فتظهر في الصفحة التالية (بعد RedirectToAction)
/// أو في نفس الصفحة (لو رجّعت View).
/// </summary>
public static class ControllerToastExtensions
{
    private static void Set(Controller c, string type, string message)
    {
        c.TempData["toast.type"] = type;
        c.TempData["toast.message"] = message;
    }

    public static void ToastAdded(this Controller c, string message = "تمت الإضافة بنجاح")     => Set(c, "added", message);
    public static void ToastUpdated(this Controller c, string message = "تم التعديل بنجاح")    => Set(c, "updated", message);
    public static void ToastDeleted(this Controller c, string message = "تم الحذف بنجاح")      => Set(c, "deleted", message);
    public static void ToastSuccess(this Controller c, string message = "تمت العملية بنجاح")   => Set(c, "success", message);
    public static void ToastWarning(this Controller c, string message)                          => Set(c, "warning", message);
    public static void ToastError(this Controller c, string message = "حدث خطأ، حاول مرة أخرى") => Set(c, "error", message);
}
