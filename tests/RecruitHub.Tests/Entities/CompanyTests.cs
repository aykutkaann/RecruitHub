using RecruitHub.Core.Entities;

namespace RecruitHub.Tests.Entities;

public class CompanyTests
{
    [Fact]
    public void NewCompany_ShouldHaveDefaultValues()
    {
        var company = new Company();

        Assert.Equal(string.Empty, company.CompanyName);
        Assert.Equal(string.Empty, company.Address);
        Assert.Equal(string.Empty, company.Field);
        Assert.NotNull(company.Jobs);
        Assert.Empty(company.Jobs);
    }

    [Fact]
    public void NewCompany_ShouldHaveCreatedAtSet()
    {
        var before = DateTimeOffset.UtcNow;
        var company = new Company();
        var after = DateTimeOffset.UtcNow;

        Assert.InRange(company.CreatedAt, before, after);
    }

    [Fact]
    public void NewCompany_UpdatedAt_ShouldBeNull()
    {
        var company = new Company();

        Assert.Null(company.UpdatedAt);
    }

    [Fact]
    public void Company_CanSetProperties()
    {
        var id = Guid.NewGuid();
        var company = new Company
        {
            Id = id,
            CompanyName = "Acme Corp",
            Address = "123 Main St",
            Field = "Technology"
        };

        Assert.Equal(id, company.Id);
        Assert.Equal("Acme Corp", company.CompanyName);
        Assert.Equal("123 Main St", company.Address);
        Assert.Equal("Technology", company.Field);
    }

    [Fact]
    public void Company_Jobs_CanAddJobs()
    {
        var company = new Company();
        var job = new Job { Title = "Developer", CompanyId = company.Id };

        company.Jobs.Add(job);

        Assert.Single(company.Jobs);
        Assert.Contains(job, company.Jobs);
    }
}
