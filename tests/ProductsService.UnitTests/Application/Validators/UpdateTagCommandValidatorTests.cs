using FluentValidation.TestHelper;
using ProductsService.Application.Features.Tags.Commands.UpdateTag;

namespace ProductsService.Tests.Unit.Application.Validators;

public class UpdateTagCommandValidatorTests
{
    private readonly UpdateTagCommandValidator _validator = new();

    [Fact]
    public void Validate_ValidCommand_HasNoErrors()
    {
        var result = _validator.TestValidate(new UpdateTagCommand(Guid.NewGuid(), "Electronics"));
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Validate_EmptyId_HasError()
    {
        var result = _validator.TestValidate(new UpdateTagCommand(Guid.Empty, "Electronics"));
        result.ShouldHaveValidationErrorFor(x => x.Id);
    }

    [Theory]
    [InlineData("")]
    [InlineData("  ")]
    public void Validate_EmptyName_HasError(string name)
    {
        var result = _validator.TestValidate(new UpdateTagCommand(Guid.NewGuid(), name));
        result.ShouldHaveValidationErrorFor(x => x.Name);
    }

    [Fact]
    public void Validate_NameTooLong_HasError()
    {
        var result = _validator.TestValidate(new UpdateTagCommand(Guid.NewGuid(), new string('a', 101)));
        result.ShouldHaveValidationErrorFor(x => x.Name);
    }
}
