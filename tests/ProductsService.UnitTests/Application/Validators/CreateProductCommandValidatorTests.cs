using FluentValidation.TestHelper;
using ProductsService.Application.Features.Products.Commands.CreateProduct;

namespace ProductsService.Tests.Unit.Application.Validators;

public class CreateProductCommandValidatorTests
{
    private readonly CreateProductCommandValidator _validator = new();

    [Fact]
    public void Validate_ValidCommand_HasNoErrors()
    {
        var result = _validator.TestValidate(new CreateProductCommand("Widget", "A great widget", 9.99, [], true));
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Validate_NullDescription_HasNoErrors()
    {
        var result = _validator.TestValidate(new CreateProductCommand("Widget", null, 9.99, null, true));
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Theory]
    [InlineData("")]
    [InlineData("  ")]
    public void Validate_EmptyName_HasError(string name)
    {
        var result = _validator.TestValidate(new CreateProductCommand(name, null, 9.99, null, true));
        result.ShouldHaveValidationErrorFor(x => x.Name);
    }

    [Fact]
    public void Validate_NameTooLong_HasError()
    {
        var result = _validator.TestValidate(new CreateProductCommand(new string('a', 201), null, 9.99, null, true));
        result.ShouldHaveValidationErrorFor(x => x.Name);
    }

    [Fact]
    public void Validate_NegativePrice_HasError()
    {
        var result = _validator.TestValidate(new CreateProductCommand("Widget", null, -0.01, null, true));
        result.ShouldHaveValidationErrorFor(x => x.Price);
    }

    [Fact]
    public void Validate_ZeroPrice_HasNoErrors()
    {
        var result = _validator.TestValidate(new CreateProductCommand("Widget", null, 0, null, true));
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Validate_DescriptionTooLong_HasError()
    {
        var result = _validator.TestValidate(new CreateProductCommand("Widget", new string('x', 2001), 9.99, null, true));
        result.ShouldHaveValidationErrorFor(x => x.Description);
    }
}
