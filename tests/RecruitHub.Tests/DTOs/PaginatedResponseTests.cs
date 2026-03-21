using RecruitHub.Core.DTOs;

namespace RecruitHub.Tests.DTOs;

public class PaginatedResponseTests
{
    [Fact]
    public void NewPaginatedResponse_ShouldHaveDefaults()
    {
        var response = new PaginatedResponse<string>();

        Assert.NotNull(response.Items);
        Assert.Empty(response.Items);
        Assert.Null(response.NextCursor);
        Assert.False(response.HasMore);
    }

    [Fact]
    public void PaginatedResponse_CanSetItems()
    {
        var response = new PaginatedResponse<int>
        {
            Items = [1, 2, 3]
        };

        Assert.Equal(3, response.Items.Count);
        Assert.Equal(1, response.Items[0]);
    }

    [Fact]
    public void PaginatedResponse_CanSetNextCursor()
    {
        var cursor = "2025-01-01T00:00:00Z";
        var response = new PaginatedResponse<string>
        {
            NextCursor = cursor
        };

        Assert.Equal(cursor, response.NextCursor);
    }

    [Fact]
    public void PaginatedResponse_CanSetHasMore()
    {
        var response = new PaginatedResponse<string>
        {
            HasMore = true
        };

        Assert.True(response.HasMore);
    }

    [Fact]
    public void PaginatedResponse_WithFullData_ShouldRetainAllProperties()
    {
        var response = new PaginatedResponse<string>
        {
            Items = ["item1", "item2"],
            NextCursor = "cursor-abc",
            HasMore = true
        };

        Assert.Equal(2, response.Items.Count);
        Assert.Equal("cursor-abc", response.NextCursor);
        Assert.True(response.HasMore);
    }
}
