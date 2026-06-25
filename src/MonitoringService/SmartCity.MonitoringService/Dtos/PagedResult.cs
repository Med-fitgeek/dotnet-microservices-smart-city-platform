namespace SmartCity.MonitoringService.Dtos;

/// <summary>Équivalent léger de Spring's Page&lt;T&gt;, sans dépendance externe.</summary>
public sealed record PagedResult<T>(IReadOnlyList<T> Items, int Page, int PageSize, long TotalCount)
{
    public int TotalPages => PageSize == 0 ? 0 : (int)Math.Ceiling(TotalCount / (double)PageSize);
}
