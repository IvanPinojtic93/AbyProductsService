using ProductsService.Application.Common;
using ProductsService.Application.Common.CQRS;
using ProductsService.Application.Common.Interfaces;

namespace ProductsService.Application.Features.Products.Queries.GetTags;

public sealed class CachedGetTagsQueryHandler(
    ITagRepository tagRepo,
    ITagCacheService cache)
    : IQueryHandler<GetTagsQuery, Result<string[]>>
{
    public async Task<Result<string[]>> HandleAsync(
        GetTagsQuery query, CancellationToken cancellationToken = default)
    {
        var map = await cache.GetTagMapAsync(cancellationToken);
        if (map is not null)
            return Result<string[]>.Ok([.. map.Values.Order()]);

        var tags = await tagRepo.GetAllAsync(cancellationToken);
        var tagMap = tags.ToDictionary(t => t.Id, t => t.Name);
        await cache.SetTagMapAsync(tagMap, cancellationToken);
        return Result<string[]>.Ok([.. tagMap.Values.Order()]);
    }
}
