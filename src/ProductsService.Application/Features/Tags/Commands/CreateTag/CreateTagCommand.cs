using ProductsService.Application.Common;
using ProductsService.Application.Common.CQRS;
using ProductsService.Application.Common.Interfaces;
using ProductsService.Domain.Entities;
using ProductsService.Domain.Events;

namespace ProductsService.Application.Features.Tags.Commands.CreateTag;

public record CreateTagCommand(string Name);

public sealed class CreateTagCommandHandler(ITagRepository repo, IDomainEventPublisher eventPublisher)
    : ICommandHandler<CreateTagCommand, Result<Tag>>
{
    public async Task<Result<Tag>> HandleAsync(
        CreateTagCommand command, CancellationToken cancellationToken = default)
    {
        var existing = await repo.GetByNameAsync(command.Name, cancellationToken);
        if (existing is not null)
            return Result<Tag>.Fail("A tag with this name already exists.", 409);

        var tag = new Tag { Id = Guid.NewGuid(), Name = command.Name };
        var created = await repo.CreateAsync(tag, cancellationToken);
        await eventPublisher.PublishAsync(new TagCreatedEvent(created.Id), cancellationToken);
        return Result<Tag>.Ok(created);
    }
}
