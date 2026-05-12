using ProductsService.Application.Common;
using ProductsService.Application.Common.CQRS;
using ProductsService.Application.Common.Interfaces;
using ProductsService.Domain.Entities;
using ProductsService.Domain.Events;

namespace ProductsService.Application.Features.Tags.Commands.UpdateTag;

public record UpdateTagCommand(Guid Id, string Name);

public sealed class UpdateTagCommandHandler(ITagRepository repo, IDomainEventPublisher eventPublisher)
    : ICommandHandler<UpdateTagCommand, Result<Tag>>
{
    public async Task<Result<Tag>> HandleAsync(
        UpdateTagCommand command, CancellationToken cancellationToken = default)
    {
        var tag = await repo.GetByIdAsync(command.Id, cancellationToken);
        if (tag is null)
            return Result<Tag>.Fail("Tag not found.", 404);

        var duplicate = await repo.GetByNameAsync(command.Name, cancellationToken);
        if (duplicate is not null && duplicate.Id != command.Id)
            return Result<Tag>.Fail("A tag with this name already exists.", 409);

        tag.Name = command.Name;
        await repo.UpdateAsync(tag, cancellationToken);
        await eventPublisher.PublishAsync(new TagUpdatedEvent(tag.Id), cancellationToken);
        return Result<Tag>.Ok(tag);
    }
}
