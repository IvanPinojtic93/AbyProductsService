using ProductsService.Application.Common;
using ProductsService.Application.Common.CQRS;
using ProductsService.Application.Common.Interfaces;
using ProductsService.Domain.Entities;

namespace ProductsService.Application.Features.Tags.Queries.GetAllTags;

public record GetAllTagsQuery;

public sealed class GetAllTagsQueryHandler(ITagRepository repo)
    : IQueryHandler<GetAllTagsQuery, Result<IEnumerable<Tag>>>
{
    public async Task<Result<IEnumerable<Tag>>> HandleAsync(
        GetAllTagsQuery query, CancellationToken cancellationToken = default)
    {
        var tags = await repo.GetAllAsync(cancellationToken);
        return Result<IEnumerable<Tag>>.Ok(tags);
    }
}
