using HWT.Api.Contracts.Locatie;
using HWT.Api.Controllers;
using HWT.Domain.Interfaces.Services;
using HWT.Domain.Models;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace HWT.Tests.Controllers;

public class LocatieControllerTests
{
    private readonly Mock<ILocatieService> _locatieServiceMock;
    private readonly LocatieController _controller;

    public LocatieControllerTests()
    {
        _locatieServiceMock = new Mock<ILocatieService>();
        _controller = new LocatieController(_locatieServiceMock.Object);
    }

    [Fact]
    public async Task AlleOphalen_Valid_ReturnsOkWithMappedResponses()
    {
        using var cts = new CancellationTokenSource();
        var locaties = new List<LocatieModel>
        {
            new()
            {
                Id = 1,
                Code = "LOC-001",
                WaterloopNaam = "Schelde",
                Watertype = "Rivier",
                GpsLat = 51.0543,
                GpsLon = 3.7174
            },
            new()
            {
                Id = 2,
                Code = "LOC-002",
                WaterloopNaam = "Leie",
                Watertype = "Kanaal",
                GpsLat = 50.8279,
                GpsLon = 3.2649
            }
        };

        _locatieServiceMock
            .Setup(s => s.AlleOphalen(cts.Token))
            .ReturnsAsync(locaties);

        var result = await _controller.AlleOphalen(cts.Token);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var items = Assert.IsAssignableFrom<IEnumerable<LocatieResponse>>(ok.Value).ToList();
        Assert.Equal(2, items.Count);
        Assert.Equal("LOC-001", items[0].Code);
        Assert.Equal("Schelde", items[0].WaterloopNaam);
        Assert.Equal(51.0543, items[0].GpsLat);
        Assert.Equal("LOC-002", items[1].Code);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(-3)]
    public async Task OpIdOphalen_InvalidId_ReturnsBadRequest(int id)
    {
        var result = await _controller.OpIdOphalen(id, CancellationToken.None);

        var badRequest = Assert.IsType<BadRequestObjectResult>(result.Result);
        Assert.Equal("Ongeldig id.", badRequest.Value);
        _locatieServiceMock.Verify(s => s.OpIdOphalen(It.IsAny<int>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task OpIdOphalen_NotFound_ReturnsNotFound()
    {
        _locatieServiceMock
            .Setup(s => s.OpIdOphalen(55, It.IsAny<CancellationToken>()))
            .ReturnsAsync((LocatieModel?)null);

        var result = await _controller.OpIdOphalen(55, CancellationToken.None);

        Assert.IsType<NotFoundResult>(result.Result);
    }

    [Fact]
    public async Task OpIdOphalen_ValidId_ReturnsOkWithResponse()
    {
        var locatie = new LocatieModel
        {
            Id = 7,
            Code = "LOC-007",
            WaterloopNaam = "Dender",
            Watertype = "Rivier",
            GpsLat = 50.9412,
            GpsLon = 4.1034
        };

        _locatieServiceMock
            .Setup(s => s.OpIdOphalen(7, It.IsAny<CancellationToken>()))
            .ReturnsAsync(locatie);

        var result = await _controller.OpIdOphalen(7, CancellationToken.None);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var response = Assert.IsType<LocatieResponse>(ok.Value);
        Assert.Equal(7, response.Id);
        Assert.Equal("LOC-007", response.Code);
        Assert.Equal("Dender", response.WaterloopNaam);
        Assert.Equal(4.1034, response.GpsLon);
    }

    [Fact]
    public async Task Aanmaken_InvalidNullRequest_ReturnsBadRequest()
    {
        var result = await _controller.Aanmaken(null!, CancellationToken.None);

        var badRequest = Assert.IsType<BadRequestObjectResult>(result.Result);
        Assert.Equal("Geen gegevens meegegeven.", badRequest.Value);
        _locatieServiceMock.Verify(s => s.Aanmaken(It.IsAny<LocatieModel>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Aanmaken_InvalidServiceResult_ReturnsBadRequest()
    {
        var request = new CreateLocatieRequest
        {
            Code = "LOC-DUP",
            WaterloopNaam = "Schelde"
        };

        _locatieServiceMock
            .Setup(s => s.Aanmaken(It.IsAny<LocatieModel>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((false, "Locatiecode bestaat al.", null));

        var result = await _controller.Aanmaken(request, CancellationToken.None);

        var badRequest = Assert.IsType<BadRequestObjectResult>(result.Result);
        Assert.Equal("Locatiecode bestaat al.", badRequest.Value);
    }

    [Fact]
    public async Task Aanmaken_ValidRequest_ReturnsCreatedAtAction()
    {
        var request = new CreateLocatieRequest
        {
            Code = "LOC-120",
            WaterloopNaam = "IJzer",
            Watertype = "Rivier",
            GpsLat = 51.0123,
            GpsLon = 2.7543
        };

        LocatieModel? mappedInput = null;
        var created = new LocatieModel
        {
            Id = 24,
            Code = "LOC-120",
            WaterloopNaam = "IJzer",
            Watertype = "Rivier",
            GpsLat = 51.0123,
            GpsLon = 2.7543
        };

        _locatieServiceMock
            .Setup(s => s.Aanmaken(It.IsAny<LocatieModel>(), It.IsAny<CancellationToken>()))
            .Callback<LocatieModel, CancellationToken>((m, _) => mappedInput = m)
            .ReturnsAsync((true, null, created));

        var result = await _controller.Aanmaken(request, CancellationToken.None);

        var createdResult = Assert.IsType<CreatedAtActionResult>(result.Result);
        Assert.Equal(nameof(LocatieController.OpIdOphalen), createdResult.ActionName);
        Assert.Equal(24, createdResult.RouteValues?["id"]);

        var response = Assert.IsType<LocatieResponse>(createdResult.Value);
        Assert.Equal(24, response.Id);
        Assert.Equal("LOC-120", response.Code);

        Assert.NotNull(mappedInput);
        Assert.Equal("IJzer", mappedInput.WaterloopNaam);
        Assert.Equal(51.0123, mappedInput.GpsLat);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task Bijwerken_InvalidId_ReturnsBadRequest(int id)
    {
        var request = new UpdateLocatieRequest { Code = "LOC-1", WaterloopNaam = "Schelde" };

        var result = await _controller.Bijwerken(id, request, CancellationToken.None);

        var badRequest = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal("Ongeldig id.", badRequest.Value);
        _locatieServiceMock.Verify(s => s.Bijwerken(It.IsAny<int>(), It.IsAny<LocatieModel>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Bijwerken_InvalidNullRequest_ReturnsBadRequest()
    {
        var result = await _controller.Bijwerken(4, null!, CancellationToken.None);

        var badRequest = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal("Geen gegevens meegegeven.", badRequest.Value);
        _locatieServiceMock.Verify(s => s.Bijwerken(It.IsAny<int>(), It.IsAny<LocatieModel>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Bijwerken_InvalidData_ReturnsBadRequest()
    {
        var request = new UpdateLocatieRequest { Code = "", WaterloopNaam = "Zonder code" };

        _locatieServiceMock
            .Setup(s => s.Bijwerken(4, It.IsAny<LocatieModel>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((true, false, "Code is verplicht."));

        var result = await _controller.Bijwerken(4, request, CancellationToken.None);

        var badRequest = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal("Code is verplicht.", badRequest.Value);
    }

    [Fact]
    public async Task Bijwerken_NotFound_ReturnsNotFound()
    {
        var request = new UpdateLocatieRequest { Code = "LOC-4", WaterloopNaam = "Bestaat niet" };

        _locatieServiceMock
            .Setup(s => s.Bijwerken(4, It.IsAny<LocatieModel>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((false, true, null));

        var result = await _controller.Bijwerken(4, request, CancellationToken.None);

        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task Bijwerken_Valid_ReturnsNoContent()
    {
        var request = new UpdateLocatieRequest
        {
            Code = "LOC-015",
            WaterloopNaam = "Demer",
            Watertype = "Rivier",
            GpsLat = 50.9801,
            GpsLon = 4.8355
        };

        LocatieModel? sentModel = null;
        _locatieServiceMock
            .Setup(s => s.Bijwerken(15, It.IsAny<LocatieModel>(), It.IsAny<CancellationToken>()))
            .Callback(new Action<int, LocatieModel, CancellationToken>((_, m, _) => sentModel = m))
            .ReturnsAsync((true, true, null));

        var result = await _controller.Bijwerken(15, request, CancellationToken.None);

        Assert.IsType<NoContentResult>(result);
        Assert.NotNull(sentModel);
        Assert.Equal(15, sentModel.Id);
        Assert.Equal("Demer", sentModel.WaterloopNaam);
        Assert.Equal(4.8355, sentModel.GpsLon);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task Verwijderen_InvalidId_ReturnsBadRequest(int id)
    {
        var result = await _controller.Verwijderen(id, CancellationToken.None);

        var badRequest = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal("Ongeldig id.", badRequest.Value);
        _locatieServiceMock.Verify(s => s.Verwijderen(It.IsAny<int>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Verwijderen_NotFound_ReturnsNotFound()
    {
        _locatieServiceMock
            .Setup(s => s.Verwijderen(18, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        var result = await _controller.Verwijderen(18, CancellationToken.None);

        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task Verwijderen_Valid_ReturnsNoContent()
    {
        _locatieServiceMock
            .Setup(s => s.Verwijderen(18, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var result = await _controller.Verwijderen(18, CancellationToken.None);

        Assert.IsType<NoContentResult>(result);
    }
}