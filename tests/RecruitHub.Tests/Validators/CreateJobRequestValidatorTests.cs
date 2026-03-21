using FluentValidation.TestHelper;
using RecruitHub.Api.Validators;
using RecruitHub.Core.DTOs;
using RecruitHub.Core.MetaDatas;

namespace RecruitHub.Tests.Validators;

public class CreateJobRequestValidatorTests
{
    private readonly CreateJobRequestValidator _validator = new();

    private static CreateJobRequest CreateValidRequest() =>
        new("Software Engineer", "Build great software", "3+ years C#",
            Guid.NewGuid(), new JobMetadata());

    [Fact]
    public async Task ValidRequest_ShouldPassValidation()
    {
        var request = CreateValidRequest();

        var result = await _validator.TestValidateAsync(request);

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Theory]
    [InlineData("")]
    [InlineData(null)]
    public async Task Title_WhenEmpty_ShouldHaveError(string? title)
    {
        var request = CreateValidRequest() with { Title = title! };

        var result = await _validator.TestValidateAsync(request);

        result.ShouldHaveValidationErrorFor(x => x.Title)
              .WithErrorMessage("Title is required.");
    }

    [Fact]
    public async Task Title_WhenExceeds100Characters_ShouldHaveError()
    {
        var request = CreateValidRequest() with { Title = new string('T', 101) };

        var result = await _validator.TestValidateAsync(request);

        result.ShouldHaveValidationErrorFor(x => x.Title);
    }

    [Theory]
    [InlineData("")]
    [InlineData(null)]
    public async Task Description_WhenEmpty_ShouldHaveError(string? description)
    {
        var request = CreateValidRequest() with { Description = description! };

        var result = await _validator.TestValidateAsync(request);

        result.ShouldHaveValidationErrorFor(x => x.Description)
              .WithErrorMessage("Description is required.");
    }

    [Fact]
    public async Task Description_WhenExceeds2000Characters_ShouldHaveError()
    {
        var request = CreateValidRequest() with { Description = new string('D', 2001) };

        var result = await _validator.TestValidateAsync(request);

        result.ShouldHaveValidationErrorFor(x => x.Description);
    }

    [Theory]
    [InlineData("")]
    [InlineData(null)]
    public async Task Requirements_WhenEmpty_ShouldHaveError(string? requirements)
    {
        var request = CreateValidRequest() with { Requirements = requirements! };

        var result = await _validator.TestValidateAsync(request);

        result.ShouldHaveValidationErrorFor(x => x.Requirements)
              .WithErrorMessage("Requirements is required.");
    }

    [Fact]
    public async Task Requirements_WhenExceeds500Characters_ShouldHaveError()
    {
        var request = CreateValidRequest() with { Requirements = new string('R', 501) };

        var result = await _validator.TestValidateAsync(request);

        result.ShouldHaveValidationErrorFor(x => x.Requirements);
    }

    [Fact]
    public async Task CompanyId_WhenEmpty_ShouldHaveError()
    {
        var request = CreateValidRequest() with { CompanyId = Guid.Empty };

        var result = await _validator.TestValidateAsync(request);

        result.ShouldHaveValidationErrorFor(x => x.CompanyId)
              .WithErrorMessage("Company Id is required");
    }

    [Fact]
    public async Task AllFieldsInvalid_ShouldHaveMultipleErrors()
    {
        var request = new CreateJobRequest("", "", "", Guid.Empty, new JobMetadata());

        var result = await _validator.TestValidateAsync(request);

        result.ShouldHaveValidationErrorFor(x => x.Title);
        result.ShouldHaveValidationErrorFor(x => x.Description);
        result.ShouldHaveValidationErrorFor(x => x.Requirements);
        result.ShouldHaveValidationErrorFor(x => x.CompanyId);
    }

    [Fact]
    public async Task Title_AtBoundary100Characters_ShouldPass()
    {
        var request = CreateValidRequest() with { Title = new string('T', 100) };

        var result = await _validator.TestValidateAsync(request);

        result.ShouldNotHaveValidationErrorFor(x => x.Title);
    }

    [Fact]
    public async Task Description_AtBoundary2000Characters_ShouldPass()
    {
        var request = CreateValidRequest() with { Description = new string('D', 2000) };

        var result = await _validator.TestValidateAsync(request);

        result.ShouldNotHaveValidationErrorFor(x => x.Description);
    }

    [Fact]
    public async Task Requirements_AtBoundary500Characters_ShouldPass()
    {
        var request = CreateValidRequest() with { Requirements = new string('R', 500) };

        var result = await _validator.TestValidateAsync(request);

        result.ShouldNotHaveValidationErrorFor(x => x.Requirements);
    }
}
