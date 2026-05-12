using ProductsService.Domain.Entities;
using ProductsService.Infrastructure.Persistence;

namespace ProductsService.Tests.Unit.Infrastructure.Persistence;

public class ProductQueryExtensionsTests
{
    private static Tag MakeTag(string name) => new() { Id = Guid.NewGuid(), Name = name };

    private static Product CreateProduct(string name, double price = 10.0, string[]? tags = null) => new()
    {
        Id = Guid.NewGuid(),
        Name = name,
        Price = price,
        Tags = tags?.Select(MakeTag).ToList() ?? [],
        IsAvailable = true,
    };

    private static IQueryable<Product> AsQueryable(params Product[] products) => products.AsQueryable();

    // -- ApplySearch -----------------------------------------------------------

    [Fact]
    public void ApplySearch_MatchesNameSubstring()
    {
        var result = AsQueryable(CreateProduct("Apple"), CreateProduct("Banana"), CreateProduct("Apricot"))
            .ApplySearch("ap");

        result.Select(p => p.Name).Should().BeEquivalentTo("Apple", "Apricot");
    }

    [Fact]
    public void ApplySearch_IsCaseInsensitive()
    {
        var result = AsQueryable(CreateProduct("WIDGET"), CreateProduct("Gadget"))
            .ApplySearch("widget");

        result.Should().ContainSingle(p => p.Name == "WIDGET");
    }

    [Fact]
    public void ApplySearch_NoMatch_ReturnsEmpty()
    {
        var result = AsQueryable(CreateProduct("Apple"), CreateProduct("Banana"))
            .ApplySearch("xyz");

        result.Should().BeEmpty();
    }

    [Fact]
    public void ApplySearch_NullSearch_ReturnsAll()
    {
        var result = AsQueryable(CreateProduct("A"), CreateProduct("B"), CreateProduct("C"))
            .ApplySearch(null);

        result.Should().HaveCount(3);
    }

    [Fact]
    public void ApplySearch_WhitespaceSearch_ReturnsAll()
    {
        var result = AsQueryable(CreateProduct("A"), CreateProduct("B"))
            .ApplySearch("   ");

        result.Should().HaveCount(2);
    }

    // -- ApplyTagFilter --------------------------------------------------------

    [Fact]
    public void ApplyTagFilter_SingleTag_ReturnsOnlyMatchingProducts()
    {
        var result = AsQueryable(
            CreateProduct("A", tags: ["electronics"]),
            CreateProduct("B", tags: ["clothing"]),
            CreateProduct("C", tags: ["electronics", "sale"])
        ).ApplyTagFilter(["electronics"]);

        result.Should().HaveCount(2);
    }

    [Fact]
    public void ApplyTagFilter_MultipleTags_ReturnsProductsMatchingAnyTag()
    {
        var result = AsQueryable(
            CreateProduct("A", tags: ["electronics"]),
            CreateProduct("B", tags: ["clothing"]),
            CreateProduct("C", tags: ["books"])
        ).ApplyTagFilter(["electronics", "clothing"]);

        result.Should().HaveCount(2);
    }

    [Fact]
    public void ApplyTagFilter_NullTags_ReturnsAll()
    {
        var result = AsQueryable(CreateProduct("A", tags: ["x"]), CreateProduct("B", tags: ["y"]))
            .ApplyTagFilter(null);

        result.Should().HaveCount(2);
    }

    [Fact]
    public void ApplyTagFilter_EmptyArray_ReturnsAll()
    {
        var result = AsQueryable(CreateProduct("A", tags: ["x"]), CreateProduct("B", tags: ["y"]))
            .ApplyTagFilter([]);

        result.Should().HaveCount(2);
    }

    [Fact]
    public void ApplyTagFilter_NoMatch_ReturnsEmpty()
    {
        var result = AsQueryable(CreateProduct("A", tags: ["books"]))
            .ApplyTagFilter(["electronics"]);

        result.Should().BeEmpty();
    }

    // -- ApplySort -------------------------------------------------------------

    [Fact]
    public void ApplySort_NameAsc_ReturnsSortedAscending()
    {
        var result = AsQueryable(CreateProduct("Zebra"), CreateProduct("Apple"), CreateProduct("Mango"))
            .ApplySort("name", false);

        result.Select(p => p.Name).Should().BeInAscendingOrder();
    }

    [Fact]
    public void ApplySort_NameDesc_ReturnsSortedDescending()
    {
        var result = AsQueryable(CreateProduct("Zebra"), CreateProduct("Apple"), CreateProduct("Mango"))
            .ApplySort("name", true);

        result.Select(p => p.Name).Should().BeInDescendingOrder();
    }

    [Fact]
    public void ApplySort_PriceAsc_ReturnsSortedAscending()
    {
        var result = AsQueryable(
                CreateProduct("C", price: 30),
                CreateProduct("A", price: 10),
                CreateProduct("B", price: 20))
            .ApplySort("price", false);

        result.Select(p => p.Price).Should().BeInAscendingOrder();
    }

    [Fact]
    public void ApplySort_PriceDesc_ReturnsSortedDescending()
    {
        var result = AsQueryable(
                CreateProduct("C", price: 30),
                CreateProduct("A", price: 10),
                CreateProduct("B", price: 20))
            .ApplySort("price", true);

        result.Select(p => p.Price).Should().BeInDescendingOrder();
    }

    [Fact]
    public void ApplySort_UnknownSortKey_DefaultsToNameAsc()
    {
        var result = AsQueryable(CreateProduct("Zebra"), CreateProduct("Apple"), CreateProduct("Mango"))
            .ApplySort("unknown", false);

        result.Select(p => p.Name).Should().BeInAscendingOrder();
    }
}
