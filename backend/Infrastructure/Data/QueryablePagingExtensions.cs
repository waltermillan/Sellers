using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data;

public static class QueryablePagingExtensions
{
    // Runs a COUNT and a page query (OFFSET/FETCH). The query must already be ordered.
    public static async Task<(IEnumerable<T> Items, int TotalCount)> ToPageAsync<T>(this IQueryable<T> query, int page, int pageSize)
    {
        var totalCount = await query.CountAsync();
        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (items, totalCount);
    }
}
