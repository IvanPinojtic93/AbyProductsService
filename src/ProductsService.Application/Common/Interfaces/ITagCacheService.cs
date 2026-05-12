namespace ProductsService.Application.Common.Interfaces;

public interface ITagCacheService
{
    // Full tag map (id → name, for building product DTOs and the /tags list endpoint)
    Task<Dictionary<Guid, string>?> GetTagMapAsync(CancellationToken ct = default);
    Task SetTagMapAsync(Dictionary<Guid, string> map, CancellationToken ct = default);

    Task InvalidateTagsAsync(CancellationToken ct = default);
}
