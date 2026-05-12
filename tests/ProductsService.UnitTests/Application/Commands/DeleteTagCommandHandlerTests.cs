using ProductsService.Application.Common.Interfaces;
using ProductsService.Application.Features.Tags.Commands.DeleteTag;
using ProductsService.Domain.Entities;
using ProductsService.Domain.Events;

namespace ProductsService.Tests.Unit.Application.Commands;

public class DeleteTagCommandHandlerTests
{
    private readonly ITagRepository _tagRepo;
    private readonly IDomainEventPublisher _eventPublisher;
    private readonly DeleteTagCommandHandler _handler;

    public DeleteTagCommandHandlerTests()
    {
        _tagRepo = Substitute.For<ITagRepository>();
        _eventPublisher = Substitute.For<IDomainEventPublisher>();
        _handler = new DeleteTagCommandHandler(_tagRepo, _eventPublisher);
    }

    [Fact]
    public async Task HandleAsync_TagExists_ReturnsSuccess()
    {
        var id = Guid.NewGuid();
        _tagRepo.GetByIdAsync(id, Arg.Any<CancellationToken>())
            .Returns(new Tag { Id = id, Name = "electronics" });

        var result = await _handler.HandleAsync(new DeleteTagCommand(id));

        result.IsSuccess.Should().BeTrue();
    }

    [Fact]
    public async Task HandleAsync_TagExists_CallsDeleteOnRepository()
    {
        var id = Guid.NewGuid();
        var tag = new Tag { Id = id, Name = "electronics" };
        _tagRepo.GetByIdAsync(id, Arg.Any<CancellationToken>()).Returns(tag);

        await _handler.HandleAsync(new DeleteTagCommand(id));

        await _tagRepo.Received(1).DeleteAsync(tag, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task HandleAsync_TagExists_PublishesTagDeletedEvent()
    {
        var id = Guid.NewGuid();
        _tagRepo.GetByIdAsync(id, Arg.Any<CancellationToken>())
            .Returns(new Tag { Id = id, Name = "electronics" });

        await _handler.HandleAsync(new DeleteTagCommand(id));

        await _eventPublisher.Received(1).PublishAsync(
            Arg.Is<TagDeletedEvent>(e => e.TagId == id), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task HandleAsync_TagNotFound_Returns404()
    {
        var id = Guid.NewGuid();
        _tagRepo.GetByIdAsync(id, Arg.Any<CancellationToken>()).Returns((Tag?)null);

        var result = await _handler.HandleAsync(new DeleteTagCommand(id));

        result.IsSuccess.Should().BeFalse();
        result.StatusCode.Should().Be(404);
    }

    [Fact]
    public async Task HandleAsync_TagNotFound_DoesNotCallDelete()
    {
        var id = Guid.NewGuid();
        _tagRepo.GetByIdAsync(id, Arg.Any<CancellationToken>()).Returns((Tag?)null);

        await _handler.HandleAsync(new DeleteTagCommand(id));

        await _tagRepo.DidNotReceive().DeleteAsync(Arg.Any<Tag>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task HandleAsync_TagNotFound_DoesNotPublishEvent()
    {
        var id = Guid.NewGuid();
        _tagRepo.GetByIdAsync(id, Arg.Any<CancellationToken>()).Returns((Tag?)null);

        await _handler.HandleAsync(new DeleteTagCommand(id));

        await _eventPublisher.DidNotReceive().PublishAsync(Arg.Any<TagDeletedEvent>(), Arg.Any<CancellationToken>());
    }
}
