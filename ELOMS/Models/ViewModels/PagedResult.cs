using Microsoft.EntityFrameworkCore;

namespace ELOMS.Models.ViewModels;

/// <summary>One page of a list plus the numbers the pager needs.</summary>
public class PagedResult<T>
{
    public List<T> Items { get; init; } = new();
    public int Page { get; init; }
    public int PageSize { get; init; }
    public int TotalCount { get; init; }
    public int TotalPages => Math.Max(1, (int)Math.Ceiling(TotalCount / (double)PageSize));
    public bool HasPrevious => Page > 1;
    public bool HasNext => Page < TotalPages;

    public static async Task<PagedResult<T>> CreateAsync(IQueryable<T> query, int page, int pageSize = 10)
    {
        page = Math.Max(1, page);
        var total = await query.CountAsync();
        var items = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
        return new PagedResult<T> { Items = items, Page = page, PageSize = pageSize, TotalCount = total };
    }

    /// <summary>For lists already in memory (e.g. leave + overtime + undertime combined).</summary>
    public static PagedResult<T> Create(IEnumerable<T> source, int page, int pageSize = 10)
    {
        page = Math.Max(1, page);
        var list = source.ToList();
        return new PagedResult<T>
        {
            Items = list.Skip((page - 1) * pageSize).Take(pageSize).ToList(),
            Page = page,
            PageSize = pageSize,
            TotalCount = list.Count
        };
    }
}
