using RecruitHub.Core.DTOs;
using RecruitHub.Core.MetaDatas;

namespace RecruitHub.Tests.DTOs;

public class RecordDtoTests
{
    [Fact]
    public void CreateCompanyRequest_EqualityByValue()
    {
        var a = new CreateCompanyRequest("Acme", "Address", "Tech");
        var b = new CreateCompanyRequest("Acme", "Address", "Tech");

        Assert.Equal(a, b);
    }

    [Fact]
    public void CreateCompanyRequest_InequalityByValue()
    {
        var a = new CreateCompanyRequest("Acme", "Address", "Tech");
        var b = new CreateCompanyRequest("Other", "Address", "Tech");

        Assert.NotEqual(a, b);
    }

    [Fact]
    public void CreateJobRequest_EqualityByValue()
    {
        var companyId = Guid.NewGuid();
        var metadata = new JobMetadata();

        var a = new CreateJobRequest("Dev", "Desc", "Req", companyId, metadata);
        var b = new CreateJobRequest("Dev", "Desc", "Req", companyId, metadata);

        Assert.Equal(a, b);
    }

    [Fact]
    public void RegisterRequests_EqualityByValue()
    {
        var a = new RegisterRequests("test@test.com", "Pass123!", "Test User", "Employer");
        var b = new RegisterRequests("test@test.com", "Pass123!", "Test User", "Employer");

        Assert.Equal(a, b);
    }

    [Fact]
    public void LoginRequests_EqualityByValue()
    {
        var a = new LoginRequests("test@test.com", "Pass123!");
        var b = new LoginRequests("test@test.com", "Pass123!");

        Assert.Equal(a, b);
    }

    [Fact]
    public void AuthResponse_EqualityByValue()
    {
        var a = new AuthResponse("token123", "test@test.com", "Test User");
        var b = new AuthResponse("token123", "test@test.com", "Test User");

        Assert.Equal(a, b);
    }

    [Fact]
    public void AuthResponse_CanAccessProperties()
    {
        var response = new AuthResponse("jwt-token", "user@example.com", "John Doe");

        Assert.Equal("jwt-token", response.Token);
        Assert.Equal("user@example.com", response.Email);
        Assert.Equal("John Doe", response.FullName);
    }

    [Fact]
    public void RegisterRequests_CanAccessProperties()
    {
        var request = new RegisterRequests("test@test.com", "Pass123!", "Test User", "Applicant");

        Assert.Equal("test@test.com", request.Email);
        Assert.Equal("Pass123!", request.Password);
        Assert.Equal("Test User", request.FullName);
        Assert.Equal("Applicant", request.Role);
    }
}
