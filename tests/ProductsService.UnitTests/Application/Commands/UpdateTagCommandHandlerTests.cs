using ProductsService.Application.Common.Interfaces;
using ProductsService.Application.Features.Tags.Commands.UpdateTag;
using ProductsService.Domain.Entities;
using ProductsService.Domain.Events;

namespace ProductsService.Tests.Unit.Application.Commands;

public class UpdateTagCommandHandlerTests
{
    private readonly ITagRepository _tagRepo;
    private readonly IDomainEventPublisher _eventPublisher;
    private readonly UpdateTagCommandHandler _handler;

    public UpdateTagCommandHandlerTests()
    {
        _tagRepo = Substitute.For<ITagRepository>();
        _eventPublisher = Substitute.For<IDomainEventPublisher>();
        _handler = new UpdateTagCommandHandler(_tagRepo, _eventPublisher);
    }

    private static Tag MakeTag(Guid? id = null, string name = "old") =>
        new() { Id = id ?? Guid.NewGuid(), Name = name };

    [Fact]
    public async Task HandleAsync_Exists_NoDuplicate_ReturnsSuccess()
    {
        var id = Guid.NewGuid();
        _tagRepo.GetByIdAsync(id, Arg.Any<CancellationToken>()).Returns(MakeTag(id));
        _tagRepo.GetByNameAsync("new", Arg.Any<CancellationToken>()).Returns((Tag?)null);

        var result = await _handler.HandleAsync(new UpdateTagCommand(id, "new"));

        result.IsSuccess.Should().BeTrue();
    }

    [Fact]
    public async Task HandleAsync_Exists_NoDuplicate_UpdatesName()
    {
        var id = Guid.NewGuid();
        _tagRepo.GetByIdAsync(id, Arg.Any<CancellationToken>()).Returns(MakeTag(id));
        _tagRepo.GetByNameAsync("new", Arg.Any<CancellationToken>()).Returns((Tag?)null);

        var result = await _handler.HandleAsync(new UpdateTagCommand(id, "new"));

        result.Value!.Name.Should().Be("new");
    }

    [Fact]
    public async Task HandleAsync_Exists_NoDuplicate_PublishesTagUpdatedEvent()
    {
        var id = Guid.NewGuid();
        _tagRepo.GetByIdAsync(id, Arg.Any<CancellationToken>()).Returns(MakeTag(id));
        _tagRepo.GetByNameAsync("new", Arg.Any<CancellationToken>()).Returns((Tag?)null);

        await _handler.HandleAsync(new UpdateTagCommand(id, "new"));

        await _eventPublisher.Received(1).PublishAsync(
            Arg.Is<TagUpdatedEvent>(e => e.TagId == id), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task HandleAsync_NotFound_Returns404()
    {
        var id = Guid.NewGuid();
        _tagRepo.GetByIdAsync(id, Arg.Any<CancellationToken>()).Returns((Tag?)null);

        var result = await _handler.HandleAsync(new UpdateTagCommand(id, "new"));

        result.IsSuccess.Should().BeFalse();
        result.StatusCode.Should().Be(404);
    }

    [Fact]
    public async Task HandleAsync_NotFound_DoesNotPublishEvent()
    {
        var id = Guid.NewGuid();
        _tagRepo.GetByIdAsync(id, Arg.Any<CancellationToken>()).Returns((Tag?)null);

        await _handler.HandleAsync(new UpdateTagCommand(id, "new"));

        await _eventPublisher.DidNotReceive().PublishAsync(Arg.Any<TagUpdatedEvent>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task HandleAsync_DuplicateName_Returns409()
    {
        var id = Guid.NewGuid();
        _tagRepo.GetByIdAsync(id, Arg.Any<CancellationToken>()).Returns(MakeTag(id, "old"));
        _tagRepo.GetByNameAsync("dup", Arg.Any<CancellationToken>())
            .Returns(MakeTag(Guid.NewGuid(), "dup"));

        var result = await _handler.HandleAsync(new UpdateTagCommand(id, "dup"));

        result.IsSuccess.Should().BeFalse();
        result.StatusCode.Should().Be(409);
    }

    [Fact]
    public async Task HandleAsync_Exists_NoDuplicate_CallsUpdateOnRepository()
    {
        var id = Guid.NewGuid();
        var tag = MakeTag(id);
        _tagRepo.GetByIdAsync(id, Arg.Any<CancellationToken>()).Returns(tag);
        _tagRepo.GetByNameAsync("new", Arg.Any<CancellationToken>()).Returns((Tag?)null);

        await _handler.HandleAsync(new UpdateTagCommand(id, "new"));

        await _tagRepo.Received(1).UpdateAsync(tag, Arg.Any<CancellationToken>());
    }
}
