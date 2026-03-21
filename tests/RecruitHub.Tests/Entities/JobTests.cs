using RecruitHub.Core.Entities;
using RecruitHub.Core.MetaDatas;

namespace RecruitHub.Tests.Entities;

public class JobTests
{
    [Fact]
    public void NewJob_ShouldHaveDefaultValues()
    {
        var job = new Job();

        Assert.Equal(string.Empty, job.Title);
        Assert.Equal(string.Empty, job.Description);
        Assert.Equal(string.Empty, job.Requirements);
        Assert.Equal(Guid.Empty, job.CompanyId);
        Assert.NotNull(job.Metadata);
    }

    [Fact]
    public void NewJob_ShouldHaveCreatedAtSet()
    {
        var before = DateTimeOffset.UtcNow;
        var job = new Job();
        var after = DateTimeOffset.UtcNow;

        Assert.InRange(job.CreatedAt, before, after);
    }

    [Fact]
    public void NewJob_UpdatedAt_ShouldBeNull()
    {
        var job = new Job();

        Assert.Null(job.UpdatedAt);
    }

    [Fact]
    public void Job_CanSetProperties()
    {
        var id = Guid.NewGuid();
        var companyId = Guid.NewGuid();
        var metadata = new JobMetadata
        {
            Skills = ["C#", "SQL"],
            JobType = "Remote"
        };

        var job = new Job
        {
            Id = id,
            Title = "Senior Developer",
            Description = "Lead development projects",
            Requirements = "5+ years experience",
            CompanyId = companyId,
            Metadata = metadata
        };

        Assert.Equal(id, job.Id);
        Assert.Equal("Senior Developer", job.Title);
        Assert.Equal("Lead development projects", job.Description);
        Assert.Equal("5+ years experience", job.Requirements);
        Assert.Equal(companyId, job.CompanyId);
        Assert.Equal(metadata, job.Metadata);
    }

    [Fact]
    public void Job_DefaultMetadata_ShouldHaveDefaults()
    {
        var job = new Job();

        Assert.Empty(job.Metadata.Skills);
        Assert.Empty(job.Metadata.Benefits);
        Assert.Equal("Full-time", job.Metadata.JobType);
        Assert.Equal(0, job.Metadata.Salary.Min);
        Assert.Equal(0, job.Metadata.Salary.Max);
    }

    [Fact]
    public void Job_CanSetUpdatedAt()
    {
        var job = new Job();
        var now = DateTimeOffset.UtcNow;

        job.UpdatedAt = now;

        Assert.Equal(now, job.UpdatedAt);
    }
}
