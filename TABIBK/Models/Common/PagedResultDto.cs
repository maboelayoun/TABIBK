namespace TABIBK.Models.Common;

public class PagedResultDto<T>
{
    public List<T> Items { get; set; } = new();

    public int Page { get; set; } = 1;

    public int PageSize { get; set; } = 10;

    public int TotalCount { get; set; }

    public int TotalPages { get; set; }

    public bool HasPreviousPage => Page > 1;

    public bool HasNextPage => Page < TotalPages;
}