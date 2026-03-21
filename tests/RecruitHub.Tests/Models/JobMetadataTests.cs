using RecruitHub.Core.MetaDatas;

namespace RecruitHub.Tests.Models;

public class JobMetadataTests
{
    [Fact]
    public void NewJobMetadata_ShouldHaveDefaults()
    {
        var metadata = new JobMetadata();

        Assert.NotNull(metadata.Skills);
        Assert.Empty(metadata.Skills);
        Assert.NotNull(metadata.Benefits);
        Assert.Empty(metadata.Benefits);
        Assert.NotNull(metadata.Salary);
        Assert.Equal("Full-time", metadata.JobType);
    }

    [Fact]
    public void JobMetadata_CanSetSkills()
    {
        var metadata = new JobMetadata
        {
            Skills = ["C#", "ASP.NET", "PostgreSQL"]
        };

        Assert.Equal(3, metadata.Skills.Count);
        Assert.Contains("C#", metadata.Skills);
        Assert.Contains("ASP.NET", metadata.Skills);
        Assert.Contains("PostgreSQL", metadata.Skills);
    }

    [Fact]
    public void JobMetadata_CanSetBenefits()
    {
        var metadata = new JobMetadata
        {
            Benefits = ["Health Insurance", "Remote Work"]
        };

        Assert.Equal(2, metadata.Benefits.Count);
        Assert.Contains("Health Insurance", metadata.Benefits);
    }

    [Fact]
    public void JobMetadata_CanSetJobType()
    {
        var metadata = new JobMetadata { JobType = "Part-time" };

        Assert.Equal("Part-time", metadata.JobType);
    }

    [Fact]
    public void SalaryRange_ShouldHaveDefaultZeroValues()
    {
        var salary = new SalaryRange();

        Assert.Equal(0, salary.Min);
        Assert.Equal(0, salary.Max);
    }

    [Fact]
    public void SalaryRange_CanSetValues()
    {
        var salary = new SalaryRange { Min = 50_000m, Max = 120_000m };

        Assert.Equal(50_000m, salary.Min);
        Assert.Equal(120_000m, salary.Max);
    }

    [Fact]
    public void JobMetadata_CanSetSalaryRange()
    {
        var metadata = new JobMetadata
        {
            Salary = new SalaryRange { Min = 80_000m, Max = 150_000m }
        };

        Assert.Equal(80_000m, metadata.Salary.Min);
        Assert.Equal(150_000m, metadata.Salary.Max);
    }
}
