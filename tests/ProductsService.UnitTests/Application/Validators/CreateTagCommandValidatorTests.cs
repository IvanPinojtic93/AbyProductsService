using FluentValidation.TestHelper;
using ProductsService.Application.Features.Tags.Commands.CreateTag;

namespace ProductsService.Tests.Unit.Application.Validators;

public class CreateTagCommandValidatorTests
{
    private readonly CreateTagCommandValidator _validator = new();

    [Fact]
    public void Validate_ValidCommand_HasNoErrors()
    {
        var result = _validator.TestValidate(new CreateTagCommand("Electronics"));
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Theory]
    [InlineData("")]
    [InlineData("  ")]
    public void Validate_EmptyName_HasError(string name)
    {
        var result = _validator.TestValidate(new CreateTagCommand(name));
        result.ShouldHaveValidationErrorFor(x => x.Name);
    }

    [Fact]
    public void Validate_NameTooLong_HasError()
    {
        var result = _validator.TestValidate(new CreateTagCommand(new string('a', 101)));
        result.ShouldHaveValidationErrorFor(x => x.Name);
    }
}
