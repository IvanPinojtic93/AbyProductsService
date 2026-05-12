using ProductsService.Application.Common;
using ProductsService.Application.Common.CQRS;
using ProductsService.Application.Common.Interfaces;
using ProductsService.Domain.Events;

namespace ProductsService.Application.Features.Tags.Commands.DeleteTag;

public record DeleteTagCommand(Guid Id);

public sealed class DeleteTagCommandHandler(ITagRepository repo, IDomainEventPublisher eventPublisher)
    : ICommandHandler<DeleteTagCommand, Result>
{
    public async Task<Result> HandleAsync(
        DeleteTagCommand command, CancellationToken cancellationToken = default)
    {
        var tag = await repo.GetByIdAsync(command.Id, cancellationToken);
        if (tag is null)
            return Result.Fail("Tag not found.", 404);

        await repo.DeleteAsync(tag, cancellationToken);
        await eventPublisher.PublishAsync(new TagDeletedEvent(command.Id), cancellationToken);
        return Result.Ok();
    }
}
