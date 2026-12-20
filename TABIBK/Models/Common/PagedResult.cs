namespace TABIBK.Models.Common;

/// <summary>معلومات الصفحة اللي بيحتاجها الـ partial (مش مرتبط بنوع العناصر)</summary>
public interface IPagedInfo
{
    int Page { get; }
    int PageSize { get; }
    int TotalCount { get; }
    int TotalPages { get; }
    int FromItem { get; }
    int ToItem { get; }
}

public class PagedResult<T> : IPagedInfo
{
    public List<T> Items { get; init; } = new();
    public int Page { get; init; } = 1;
    public int PageSize { get; init; } = 10;
    public int TotalCount { get; init; }

    public int TotalPages => Math.Max(1, (int)Math.Ceiling(TotalCount / (double)PageSize));
    public int FromItem => TotalCount == 0 ? 0 : (Page - 1) * PageSize + 1;
    public int ToItem => Math.Min(Page * PageSize, TotalCount);

    /// <summary>تقسيم قائمة موجودة في الذاكرة (Skip/Take) مع تصحيح رقم الصفحة تلقائياً</summary>
    public static PagedResult<T> Create(IEnumerable<T> source, int page, int pageSize)
    {
        var list = source as IList<T> ?? source.ToList();

        pageSize = Math.Clamp(pageSize, 5, 100);
        var totalPages = Math.Max(1, (int)Math.Ceiling(list.Count / (double)pageSize));
        page = Math.Clamp(page, 1, totalPages);      // لو الصفحة بقت أكبر من العدد بعد حذف، نرجع لآخر صفحة

        return new PagedResult<T>
        {
            Items = list.Skip((page - 1) * pageSize).Take(pageSize).ToList(),
            Page = page,
            PageSize = pageSize,
            TotalCount = list.Count
        };
    }
}
