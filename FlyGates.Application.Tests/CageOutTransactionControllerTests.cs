using FlyGates.Application.Entities.CageOuts.CageOutTransactions;
using FlyGates.Controllers.CageOuts;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace FlyGates.Application.Tests;

public sealed class CageOutTransactionControllerTests
{
    [Fact]
    public async Task GetAllReturnsValidatedPagedSummary()
    {
        var service = new CapturingService();
        var controller = new CageOutTransactionController(service);

        var result = await controller.GetAll(page: 2, pageSize: 25);

        var response = Assert.IsType<OkObjectResult>(result);
        var page = Assert.IsType<CageOutTransactionPageDto>(response.Value);
        Assert.Equal(2, page.Page);
        Assert.Equal(25, page.PageSize);
        Assert.Equal((2, 25), (service.RequestedPage, service.RequestedPageSize));
    }

    [Theory]
    [InlineData(0, 50)]
    [InlineData(1, 0)]
    [InlineData(1, 101)]
    [InlineData(int.MaxValue, 100)]
    public async Task GetAllRejectsInvalidPageParameters(int page, int pageSize)
    {
        var service = new CapturingService();
        var controller = new CageOutTransactionController(service);

        var result = await controller.GetAll(page, pageSize);

        Assert.IsType<BadRequestObjectResult>(result);
        Assert.False(service.WasCalled);
    }

    private sealed class CapturingService : ICageOutTransactionService
    {
        public int RequestedPage { get; private set; }
        public int RequestedPageSize { get; private set; }
        public bool WasCalled { get; private set; }

        public Task<CageOutTransactionPageDto> GetPageAsync(int page, int pageSize)
        {
            WasCalled = true;
            RequestedPage = page;
            RequestedPageSize = pageSize;
            return Task.FromResult(new CageOutTransactionPageDto([], page, pageSize, 0, 0));
        }

        public Task<CageOutTransactionResponseDto> CreateAsync(CageOutTransactionDto transactionDto) =>
            throw new NotSupportedException();

        public Task<CageOutTransactionResponseDto?> GetByIdAsync(Guid id) =>
            throw new NotSupportedException();
    }
}
