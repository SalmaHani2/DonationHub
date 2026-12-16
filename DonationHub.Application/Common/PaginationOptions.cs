namespace DonationHub.Application.Common;

public static class PaginationOptions
{
    public const int DefaultPage = 1;
    public const int DefaultPageSize = 20;
    public const int MaxPageSize = 50;

    public static int NormalizePage(int page)
    {
        return page < 1 ? DefaultPage : page;
    }

    public static int NormalizePageSize(int pageSize)
    {
        if (pageSize < 1)
            return DefaultPageSize;

        return Math.Min(pageSize, MaxPageSize);
    }
}