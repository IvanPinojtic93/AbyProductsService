using ProductsService.Application.Common;
using ProductsService.Application.Common.CQRS;
using ProductsService.Application.Common.Interfaces;
using ProductsService.Domain.Entities;

namespace ProductsService.Application.Features.Tags.Queries.GetTag;

public record GetTagQuery(Guid Id);

public sealed class GetTagQueryHandler(ITagRepository repo)
    : IQueryHandler<GetTagQuery, Result<Tag>>
{
    public async Task<Result<Tag>> HandleAsync(
        GetTagQuery query, CancellationToken cancellationToken = default)
    {
        var tag = await repo.GetByIdAsync(query.Id, cancellationToken);
        if (tag is null)
            return Result<Tag>.Fail("Tag not found.", 404);

        return Result<Tag>.Ok(tag);
    }
}
