using ProductsService.Application.Common.Interfaces;
using ProductsService.Application.Features.Tags.Queries.GetAllTags;
using ProductsService.Domain.Entities;

namespace ProductsService.Tests.Unit.Application.Queries;

public class GetAllTagsQueryHandlerTests
{
    private readonly ITagRepository _tagRepo;
    private readonly GetAllTagsQueryHandler _handler;

    public GetAllTagsQueryHandlerTests()
    {
        _tagRepo = Substitute.For<ITagRepository>();
        _handler = new GetAllTagsQueryHandler(_tagRepo);
    }

    private static Tag MakeTag(string name) => new() { Id = Guid.NewGuid(), Name = name };

    [Fact]
    public async Task HandleAsync_ReturnsSuccess()
    {
        _tagRepo.GetAllAsync(Arg.Any<CancellationToken>())
            .Returns([MakeTag("electronics"), MakeTag("clothing")]);

        var result = await _handler.HandleAsync(new GetAllTagsQuery());

        result.IsSuccess.Should().BeTrue();
    }

    [Fact]
    public async Task HandleAsync_ReturnsAllTags()
    {
        var tags = new[] { MakeTag("a"), MakeTag("b"), MakeTag("c") };
        _tagRepo.GetAllAsync(Arg.Any<CancellationToken>()).Returns(tags);

        var result = await _handler.HandleAsync(new GetAllTagsQuery());

        result.Value!.Should().HaveCount(3);
    }

    [Fact]
    public async Task HandleAsync_NoTags_ReturnsEmptyCollection()
    {
        _tagRepo.GetAllAsync(Arg.Any<CancellationToken>()).Returns([]);

        var result = await _handler.HandleAsync(new GetAllTagsQuery());

        result.IsSuccess.Should().BeTrue();
        result.Value!.Should().BeEmpty();
    }

    [Fact]
    public async Task HandleAsync_CallsRepositoryGetAllAsync()
    {
        _tagRepo.GetAllAsync(Arg.Any<CancellationToken>()).Returns([]);

        await _handler.HandleAsync(new GetAllTagsQuery());

        await _tagRepo.Received(1).GetAllAsync(Arg.Any<CancellationToken>());
    }
}
