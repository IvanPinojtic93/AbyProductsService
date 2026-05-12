using ProductsService.Application.Common.Interfaces;
using ProductsService.Application.Features.Tags.Commands.CreateTag;
using ProductsService.Domain.Entities;
using ProductsService.Domain.Events;

namespace ProductsService.Tests.Unit.Application.Commands;

public class CreateTagCommandHandlerTests
{
    private readonly ITagRepository _tagRepo;
    private readonly IDomainEventPublisher _eventPublisher;
    private readonly CreateTagCommandHandler _handler;

    public CreateTagCommandHandlerTests()
    {
        _tagRepo = Substitute.For<ITagRepository>();
        _eventPublisher = Substitute.For<IDomainEventPublisher>();
        _handler = new CreateTagCommandHandler(_tagRepo, _eventPublisher);
    }

    [Fact]
    public async Task HandleAsync_NewName_ReturnsSuccess()
    {
        _tagRepo.GetByNameAsync("electronics", Arg.Any<CancellationToken>()).Returns((Tag?)null);
        _tagRepo.CreateAsync(Arg.Any<Tag>(), Arg.Any<CancellationToken>())
            .Returns(info => info.Arg<Tag>());

        var result = await _handler.HandleAsync(new CreateTagCommand("electronics"));

        result.IsSuccess.Should().BeTrue();
    }

    [Fact]
    public async Task HandleAsync_NewName_ReturnsCreatedTag()
    {
        _tagRepo.GetByNameAsync("electronics", Arg.Any<CancellationToken>()).Returns((Tag?)null);
        _tagRepo.CreateAsync(Arg.Any<Tag>(), Arg.Any<CancellationToken>())
            .Returns(info => info.Arg<Tag>());

        var result = await _handler.HandleAsync(new CreateTagCommand("electronics"));

        result.Value!.Name.Should().Be("electronics");
    }

    [Fact]
    public async Task HandleAsync_NewName_PublishesTagCreatedEvent()
    {
        _tagRepo.GetByNameAsync("electronics", Arg.Any<CancellationToken>()).Returns((Tag?)null);
        _tagRepo.CreateAsync(Arg.Any<Tag>(), Arg.Any<CancellationToken>())
            .Returns(info => info.Arg<Tag>());

        await _handler.HandleAsync(new CreateTagCommand("electronics"));

        await _eventPublisher.Received(1).PublishAsync(Arg.Any<TagCreatedEvent>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task HandleAsync_DuplicateName_ReturnsConflict()
    {
        _tagRepo.GetByNameAsync("electronics", Arg.Any<CancellationToken>())
            .Returns(new Tag { Id = Guid.NewGuid(), Name = "electronics" });

        var result = await _handler.HandleAsync(new CreateTagCommand("electronics"));

        result.IsSuccess.Should().BeFalse();
        result.StatusCode.Should().Be(409);
    }

    [Fact]
    public async Task HandleAsync_DuplicateName_DoesNotCallCreate()
    {
        _tagRepo.GetByNameAsync("electronics", Arg.Any<CancellationToken>())
            .Returns(new Tag { Id = Guid.NewGuid(), Name = "electronics" });

        await _handler.HandleAsync(new CreateTagCommand("electronics"));

        await _tagRepo.DidNotReceive().CreateAsync(Arg.Any<Tag>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task HandleAsync_DuplicateName_DoesNotPublishEvent()
    {
        _tagRepo.GetByNameAsync("electronics", Arg.Any<CancellationToken>())
            .Returns(new Tag { Id = Guid.NewGuid(), Name = "electronics" });

        await _handler.HandleAsync(new CreateTagCommand("electronics"));

        await _eventPublisher.DidNotReceive().PublishAsync(Arg.Any<TagCreatedEvent>(), Arg.Any<CancellationToken>());
    }
}
