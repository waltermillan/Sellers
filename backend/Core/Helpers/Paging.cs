using Core.Exceptions;

namespace Core.Helpers;

// Shared rules for paged lists: page numbers start at 1 and a page holds at most MaxPageSize records
public static class Paging
{
    public const int DefaultPageSize = 20;
    public const int MaxPageSize = 100;

    public static void Validate(int page, int pageSize)
    {
        if (page < 1 || pageSize < 1 || pageSize > MaxPageSize)
            throw new BusinessRuleException($"page must be 1 or greater and pageSize between 1 and {MaxPageSize}.");
    }
}
