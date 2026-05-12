using FluentValidation.TestHelper;
using ProductsService.Application.Features.Products.Commands.UpdateProduct;

namespace ProductsService.Tests.Unit.Application.Validators;

public class UpdateProductCommandValidatorTests
{
    private readonly UpdateProductCommandValidator _validator = new();

    [Fact]
    public void Validate_ValidCommand_HasNoErrors()
    {
        var result = _validator.TestValidate(new UpdateProductCommand(Guid.NewGuid(), "Widget", "desc", 9.99, null, true));
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Validate_AllNullOptionals_HasNoErrors()
    {
        var result = _validator.TestValidate(new UpdateProductCommand(Guid.NewGuid(), null, null, null, null, null));
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Validate_EmptyId_HasError()
    {
        var result = _validator.TestValidate(new UpdateProductCommand(Guid.Empty, "Widget", null, 9.99, null, null));
        result.ShouldHaveValidationErrorFor(x => x.Id);
    }

    [Theory]
    [InlineData("")]
    [InlineData("  ")]
    public void Validate_EmptyName_HasError(string name)
    {
        var result = _validator.TestValidate(new UpdateProductCommand(Guid.NewGuid(), name, null, null, null, null));
        result.ShouldHaveValidationErrorFor(x => x.Name);
    }

    [Fact]
    public void Validate_NameTooLong_HasError()
    {
        var result = _validator.TestValidate(new UpdateProductCommand(Guid.NewGuid(), new string('a', 201), null, null, null, null));
        result.ShouldHaveValidationErrorFor(x => x.Name);
    }

    [Fact]
    public void Validate_NegativePrice_HasError()
    {
        var result = _validator.TestValidate(new UpdateProductCommand(Guid.NewGuid(), null, null, -0.01, null, null));
        result.ShouldHaveValidationErrorFor(x => x.Price);
    }

    [Fact]
    public void Validate_DescriptionTooLong_HasError()
    {
        var result = _validator.TestValidate(new UpdateProductCommand(Guid.NewGuid(), null, new string('x', 2001), null, null, null));
        result.ShouldHaveValidationErrorFor(x => x.Description);
    }
}
