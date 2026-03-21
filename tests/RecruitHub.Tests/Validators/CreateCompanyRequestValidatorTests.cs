using FluentValidation.TestHelper;
using RecruitHub.Api.Validators;
using RecruitHub.Core.DTOs;

namespace RecruitHub.Tests.Validators;

public class CreateCompanyRequestValidatorTests
{
    private readonly CreateCompanyRequestValidator _validator = new();

    [Fact]
    public async Task ValidRequest_ShouldPassValidation()
    {
        var request = new CreateCompanyRequest("Acme Corp", "123 Main St", "Technology");

        var result = await _validator.TestValidateAsync(request);

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Theory]
    [InlineData("")]
    [InlineData(null)]
    public async Task CompanyName_WhenEmpty_ShouldHaveError(string? companyName)
    {
        var request = new CreateCompanyRequest(companyName!, "123 Main St", "Technology");

        var result = await _validator.TestValidateAsync(request);

        result.ShouldHaveValidationErrorFor(x => x.CompanyName)
              .WithErrorMessage("Company name is required");
    }

    [Fact]
    public async Task CompanyName_WhenExceeds100Characters_ShouldHaveError()
    {
        var longName = new string('A', 101);
        var request = new CreateCompanyRequest(longName, "123 Main St", "Technology");

        var result = await _validator.TestValidateAsync(request);

        result.ShouldHaveValidationErrorFor(x => x.CompanyName)
              .WithErrorMessage("Maximum length for company name is 100 characters");
    }

    [Fact]
    public async Task CompanyName_WhenExactly100Characters_ShouldPass()
    {
        var name = new string('A', 100);
        var request = new CreateCompanyRequest(name, "123 Main St", "Technology");

        var result = await _validator.TestValidateAsync(request);

        result.ShouldNotHaveValidationErrorFor(x => x.CompanyName);
    }

    [Theory]
    [InlineData("")]
    [InlineData(null)]
    public async Task Address_WhenEmpty_ShouldHaveError(string? address)
    {
        var request = new CreateCompanyRequest("Acme Corp", address!, "Technology");

        var result = await _validator.TestValidateAsync(request);

        result.ShouldHaveValidationErrorFor(x => x.Address)
              .WithErrorMessage("Address is required.");
    }

    [Fact]
    public async Task Address_WhenExceeds200Characters_ShouldHaveError()
    {
        var longAddress = new string('X', 201);
        var request = new CreateCompanyRequest("Acme Corp", longAddress, "Technology");

        var result = await _validator.TestValidateAsync(request);

        result.ShouldHaveValidationErrorFor(x => x.Address);
    }

    [Theory]
    [InlineData("")]
    [InlineData(null)]
    public async Task Field_WhenEmpty_ShouldHaveError(string? field)
    {
        var request = new CreateCompanyRequest("Acme Corp", "123 Main St", field!);

        var result = await _validator.TestValidateAsync(request);

        result.ShouldHaveValidationErrorFor(x => x.Field)
              .WithErrorMessage("Field is required.");
    }

    [Fact]
    public async Task Field_WhenExceeds200Characters_ShouldHaveError()
    {
        var longField = new string('F', 201);
        var request = new CreateCompanyRequest("Acme Corp", "123 Main St", longField);

        var result = await _validator.TestValidateAsync(request);

        result.ShouldHaveValidationErrorFor(x => x.Field);
    }

    [Fact]
    public async Task AllFieldsEmpty_ShouldHaveMultipleErrors()
    {
        var request = new CreateCompanyRequest("", "", "");

        var result = await _validator.TestValidateAsync(request);

        result.ShouldHaveValidationErrorFor(x => x.CompanyName);
        result.ShouldHaveValidationErrorFor(x => x.Address);
        result.ShouldHaveValidationErrorFor(x => x.Field);
    }
}
