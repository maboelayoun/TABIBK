namespace TABIBK.Helpers;

public static class ApiFiles
{
    /// <summary>
    /// بيحوّل المسار المخزّن في الـ database (مثل /uploads/doctors/a.jpg) لرابط كامل على الـ API.
    /// لو المسار رابط كامل (http/https) بيرجّعه زي ما هو.
    /// </summary>
    public static string? Url(string? apiBaseUrl, string? path)
    {
        if (string.IsNullOrWhiteSpace(path)) return null;

        if (Uri.TryCreate(path, UriKind.Absolute, out var absolute) &&
            (absolute.Scheme == Uri.UriSchemeHttp || absolute.Scheme == Uri.UriSchemeHttps))
            return path;

        var baseUrl = (apiBaseUrl ?? string.Empty).TrimEnd('/');
        var relative = path.Replace('\\', '/').TrimStart('/');
        return $"{baseUrl}/{relative}";
    }
}