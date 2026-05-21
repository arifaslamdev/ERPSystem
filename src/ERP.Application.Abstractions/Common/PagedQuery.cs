namespace ERP.Application.Common;
public abstract class PagedQuery
{
public int PageNumber { get; set; } = 1;
public int PageSize { get; set; } = 10;
public string? SearchTerm { get; set; }
public int EffectivePageNumber => Math.Max(PageNumber, 1);
public int EffectivePageSize => Math.Clamp(PageSize, 1, 100);
public int Skip => (EffectivePageNumber - 1) * EffectivePageSize;
public int Take => EffectivePageSize;
}
