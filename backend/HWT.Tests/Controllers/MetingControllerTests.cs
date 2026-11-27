using HWT.Api.Contracts.Meting;
using HWT.Api.Controllers;
using HWT.Domain.Interfaces.Services;
using HWT.Domain.Models;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace HWT.Tests.Controllers;

public class MetingControllerTests
{
    private readonly Mock<IMetingService> _metingServiceMock;
    private readonly MetingController _controller;

    public MetingControllerTests()
    {
        _metingServiceMock = new Mock<IMetingService>();
        _controller = new MetingController(_metingServiceMock.Object);
    }

    [Fact]
    public async Task AlleOphalen_Valid_ReturnsOkWithMappedResponses()
    {
        using var cts = new CancellationTokenSource();
        var metingen = new List<MetingModel>
        {
            new() { Id = 1, StaalnameId = 10, ParameterId = 2, Waarde = 7.4 },
            new() { Id = 2, StaalnameId = 10, ParameterId = 3, Waarde = 12.1 }
        };

        _metingServiceMock
            .Setup(s => s.AlleOphalen(cts.Token))
            .ReturnsAsync(metingen);

        var result = await _controller.AlleOphalen(cts.Token);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var items = Assert.IsAssignableFrom<IEnumerable<MetingResponse>>(ok.Value).ToList();
        Assert.Equal(2, items.Count);
        Assert.Equal(1, items[0].Id);
        Assert.Equal(7.4, items[0].Waarde);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task OpIdOphalen_InvalidId_ReturnsBadRequest(int id)
    {
        var result = await _controller.OpIdOphalen(id, CancellationToken.None);

        var badRequest = Assert.IsType<BadRequestObjectResult>(result.Result);
        Assert.Equal("Ongeldig id.", badRequest.Value);
        _metingServiceMock.Verify(s => s.OpIdOphalen(It.IsAny<int>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task OpIdOphalen_NotFound_ReturnsNotFound()
    {
        _metingServiceMock
            .Setup(s => s.OpIdOphalen(99, It.IsAny<CancellationToken>()))
            .ReturnsAsync((MetingModel?)null);

        var result = await _controller.OpIdOphalen(99, CancellationToken.None);

        Assert.IsType<NotFoundResult>(result.Result);
    }

    [Fact]
    public async Task OpIdOphalen_ValidId_ReturnsOkWithResponse()
    {
        var meting = new MetingModel { Id = 5, StaalnameId = 12, ParameterId = 4, Waarde = 8.2 };
        _metingServiceMock
            .Setup(s => s.OpIdOphalen(5, It.IsAny<CancellationToken>()))
            .ReturnsAsync(meting);

        var result = await _controller.OpIdOphalen(5, CancellationToken.None);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var response = Assert.IsType<MetingResponse>(ok.Value);
        Assert.Equal(5, response.Id);
        Assert.Equal(8.2, response.Waarde);
    }

    [Fact]
    public async Task Aanmaken_InvalidNullRequest_ReturnsBadRequest()
    {
        var result = await _controller.Aanmaken(null!, CancellationToken.None);

        var badRequest = Assert.IsType<BadRequestObjectResult>(result.Result);
        Assert.Equal("Geen gegevens meegegeven.", badRequest.Value);
        _metingServiceMock.Verify(s => s.Aanmaken(It.IsAny<MetingModel>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Aanmaken_InvalidServiceResult_ReturnsBadRequest()
    {
        var request = new CreateMetingRequest { StaalnameId = 10, ParameterId = 2, Waarde = -5.0 };
        _metingServiceMock
            .Setup(s => s.Aanmaken(It.IsAny<MetingModel>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((false, "Ongeldige waarde.", null));

        var result = await _controller.Aanmaken(request, CancellationToken.None);

        var badRequest = Assert.IsType<BadRequestObjectResult>(result.Result);
        Assert.Equal("Ongeldige waarde.", badRequest.Value);
    }

    [Fact]
    public async Task Aanmaken_ValidRequest_ReturnsCreatedAtAction()
    {
        var request = new CreateMetingRequest { StaalnameId = 10, ParameterId = 2, Waarde = 6.5 };
        var created = new MetingModel { Id = 14, StaalnameId = 10, ParameterId = 2, Waarde = 6.5 };

        _metingServiceMock
            .Setup(s => s.Aanmaken(It.IsAny<MetingModel>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((true, null, created));

        var result = await _controller.Aanmaken(request, CancellationToken.None);

        var createdResult = Assert.IsType<CreatedAtActionResult>(result.Result);
        Assert.Equal(nameof(MetingController.OpIdOphalen), createdResult.ActionName);
        Assert.Equal(14, createdResult.RouteValues?["id"]);

        var response = Assert.IsType<MetingResponse>(createdResult.Value);
        Assert.Equal(14, response.Id);
        Assert.Equal(6.5, response.Waarde);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task Bijwerken_InvalidId_ReturnsBadRequest(int id)
    {
        var request = new UpdateMetingRequest { StaalnameId = 10, ParameterId = 2, Waarde = 7.0 };

        var result = await _controller.Bijwerken(id, request, CancellationToken.None);

        var badRequest = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal("Ongeldig id.", badRequest.Value);
    }

    [Fact]
    public async Task Bijwerken_InvalidNullRequest_ReturnsBadRequest()
    {
        var result = await _controller.Bijwerken(3, null!, CancellationToken.None);

        var badRequest = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal("Geen gegevens meegegeven.", badRequest.Value);
    }

    [Fact]
    public async Task Bijwerken_InvalidData_ReturnsBadRequest()
    {
        var request = new UpdateMetingRequest { StaalnameId = 10, ParameterId = 2, Waarde = -1.0 };
        _metingServiceMock
            .Setup(s => s.Bijwerken(3, It.IsAny<MetingModel>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((true, false, "Waarde is ongeldig."));

        var result = await _controller.Bijwerken(3, request, CancellationToken.None);

        var badRequest = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal("Waarde is ongeldig.", badRequest.Value);
    }

    [Fact]
    public async Task Bijwerken_NotFound_ReturnsNotFound()
    {
        var request = new UpdateMetingRequest { StaalnameId = 10, ParameterId = 2, Waarde = 7.0 };
        _metingServiceMock
            .Setup(s => s.Bijwerken(3, It.IsAny<MetingModel>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((false, true, null));

        var result = await _controller.Bijwerken(3, request, CancellationToken.None);

        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task Bijwerken_Valid_ReturnsNoContent()
    {
        var request = new UpdateMetingRequest { StaalnameId = 10, ParameterId = 2, Waarde = 9.1 };
        _metingServiceMock
            .Setup(s => s.Bijwerken(3, It.IsAny<MetingModel>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((true, true, null));

        var result = await _controller.Bijwerken(3, request, CancellationToken.None);

        Assert.IsType<NoContentResult>(result);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task Verwijderen_InvalidId_ReturnsBadRequest(int id)
    {
        var result = await _controller.Verwijderen(id, CancellationToken.None);

        var badRequest = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal("Ongeldig id.", badRequest.Value);
    }

    [Fact]
    public async Task Verwijderen_NotFound_ReturnsNotFound()
    {
        _metingServiceMock
            .Setup(s => s.Verwijderen(7, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        var result = await _controller.Verwijderen(7, CancellationToken.None);

        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task Verwijderen_Valid_ReturnsNoContent()
    {
        _metingServiceMock
            .Setup(s => s.Verwijderen(7, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var result = await _controller.Verwijderen(7, CancellationToken.None);

        Assert.IsType<NoContentResult>(result);
    }
}