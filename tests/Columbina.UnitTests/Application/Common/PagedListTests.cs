using Columbina.Application.Common.Models;

namespace Columbina.UnitTests.Application.Common;

public class PagedListTests
{
    [Theory]
    [InlineData(0, 10, 0)]
    [InlineData(10, 10, 1)]
    [InlineData(11, 10, 2)]
    [InlineData(25, 10, 3)]
    public void TotalPages_RoundsUp(int totalCount, int pageSize, int expectedPages)
    {
        var list = new PagedList<int>([], pageNumber: 1, pageSize, totalCount);

        Assert.Equal(expectedPages, list.TotalPages);
    }

    [Fact]
    public void FirstOfSeveralPages_HasNextButNoPrevious()
    {
        var list = new PagedList<int>([1, 2], pageNumber: 1, pageSize: 2, totalCount: 5);

        Assert.True(list.HasNextPage);
        Assert.False(list.HasPreviousPage);
    }

    [Fact]
    public void LastPage_HasPreviousButNoNext()
    {
        var list = new PagedList<int>([5], pageNumber: 3, pageSize: 2, totalCount: 5);

        Assert.False(list.HasNextPage);
        Assert.True(list.HasPreviousPage);
    }

    [Fact]
    public void PaginationParams_CapsPageSizeAt50()
    {
        Assert.Equal(50, new PaginationParams { PageSize = 500 }.PageSize);
    }
}
