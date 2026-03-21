using RecruitHub.Core.Entities;

namespace RecruitHub.Tests.Entities;

public class AppUserTests
{
    [Fact]
    public void NewAppUser_ShouldHaveDefaultValues()
    {
        var user = new AppUser();

        Assert.Equal(string.Empty, user.FullName);
        Assert.Null(user.Bio);
        Assert.Null(user.ProfilePictureUrl);
        Assert.Null(user.ResumeUrl);
        Assert.Null(user.CompanyId);
        Assert.Null(user.Company);
    }

    [Fact]
    public void AppUser_CanSetProperties()
    {
        var companyId = Guid.NewGuid();
        var company = new Company { Id = companyId, CompanyName = "Acme" };

        var user = new AppUser
        {
            FullName = "John Doe",
            Bio = "A developer",
            ProfilePictureUrl = "https://example.com/photo.jpg",
            ResumeUrl = "https://example.com/resume.pdf",
            CompanyId = companyId,
            Company = company,
            Email = "john@example.com",
            UserName = "john@example.com"
        };

        Assert.Equal("John Doe", user.FullName);
        Assert.Equal("A developer", user.Bio);
        Assert.Equal("https://example.com/photo.jpg", user.ProfilePictureUrl);
        Assert.Equal("https://example.com/resume.pdf", user.ResumeUrl);
        Assert.Equal(companyId, user.CompanyId);
        Assert.Equal(company, user.Company);
        Assert.Equal("john@example.com", user.Email);
    }

    [Fact]
    public void AppUser_CompanyId_IsOptional()
    {
        var user = new AppUser { FullName = "Jane Doe" };

        Assert.Null(user.CompanyId);
        Assert.Null(user.Company);
    }
}
