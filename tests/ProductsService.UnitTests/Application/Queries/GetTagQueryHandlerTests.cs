using ProductsService.Application.Common.Interfaces;
using ProductsService.Application.Features.Tags.Queries.GetTag;
using ProductsService.Domain.Entities;

namespace ProductsService.Tests.Unit.Application.Queries;

public class GetTagQueryHandlerTests
{
    private readonly ITagRepository _tagRepo;
    private readonly GetTagQueryHandler _handler;

    public GetTagQueryHandlerTests()
    {
        _tagRepo = Substitute.For<ITagRepository>();
        _handler = new GetTagQueryHandler(_tagRepo);
    }

    [Fact]
    public async Task HandleAsync_TagExists_ReturnsSuccess()
    {
        var id = Guid.NewGuid();
        _tagRepo.GetByIdAsync(id, Arg.Any<CancellationToken>())
            .Returns(new Tag { Id = id, Name = "electronics" });

        var result = await _handler.HandleAsync(new GetTagQuery(id));

        result.IsSuccess.Should().BeTrue();
    }

    [Fact]
    public async Task HandleAsync_TagExists_ReturnsTag()
    {
        var id = Guid.NewGuid();
        _tagRepo.GetByIdAsync(id, Arg.Any<CancellationToken>())
            .Returns(new Tag { Id = id, Name = "electronics" });

        var result = await _handler.HandleAsync(new GetTagQuery(id));

        result.Value!.Id.Should().Be(id);
        result.Value.Name.Should().Be("electronics");
    }

    [Fact]
    public async Task HandleAsync_TagNotFound_Returns404()
    {
        var id = Guid.NewGuid();
        _tagRepo.GetByIdAsync(id, Arg.Any<CancellationToken>()).Returns((Tag?)null);

        var result = await _handler.HandleAsync(new GetTagQuery(id));

        result.IsSuccess.Should().BeFalse();
        result.StatusCode.Should().Be(404);
    }

    [Fact]
    public async Task HandleAsync_TagNotFound_ReturnsExpectedError()
    {
        var id = Guid.NewGuid();
        _tagRepo.GetByIdAsync(id, Arg.Any<CancellationToken>()).Returns((Tag?)null);

        var result = await _handler.HandleAsync(new GetTagQuery(id));

        result.Error.Should().NotBeNullOrEmpty();
    }
}
