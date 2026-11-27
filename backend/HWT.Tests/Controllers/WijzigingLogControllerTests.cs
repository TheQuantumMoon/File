using HWT.Api.Contracts.WijzigingLog;
using HWT.Api.Controllers;
using HWT.Domain.Interfaces.Services;
using HWT.Domain.Models;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace HWT.Tests.Controllers;

public class WijzigingLogControllerTests
{
    private readonly Mock<IWijzigingLogService> _wijzigingLogServiceMock;
    private readonly WijzigingLogController _controller;

    public WijzigingLogControllerTests()
    {
        _wijzigingLogServiceMock = new Mock<IWijzigingLogService>();
        _controller = new WijzigingLogController(_wijzigingLogServiceMock.Object);
    }

    [Fact]
    public async Task AlleOphalen_Valid_ReturnsOkWithMappedResponses()
    {
        using var cts = new CancellationTokenSource();
        var gewijzigdOp = new DateTime(2025, 4, 10, 9, 15, 0, DateTimeKind.Utc);
        var logs = new List<WijzigingLogModel>
        {
            new()
            {
                Id = 1,
                MetingId = 10,
                GewijzigdDoorId = 3,
                OudeWaarde = 12.5,
                NieuweWaarde = 13.0,
                Reden = "Kalibratiecorrectie",
                GewijzigdOp = gewijzigdOp
            },
            new()
            {
                Id = 2,
                MetingId = 11,
                GewijzigdDoorId = 4,
                OudeWaarde = null,
                NieuweWaarde = 5.5,
                Reden = "Controle afgerond",
                GewijzigdOp = gewijzigdOp.AddHours(2)
            }
        };

        _wijzigingLogServiceMock
            .Setup(s => s.AlleOphalen(cts.Token))
            .ReturnsAsync(logs);

        var result = await _controller.AlleOphalen(cts.Token);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var items = Assert.IsAssignableFrom<IEnumerable<WijzigingLogResponse>>(ok.Value).ToList();
        Assert.Equal(2, items.Count);
        Assert.Equal(12.5, items[0].OudeWaarde);
        Assert.Equal(13.0, items[0].NieuweWaarde);
        Assert.Equal("Controle afgerond", items[1].Reden);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(-7)]
    public async Task OpIdOphalen_InvalidId_ReturnsBadRequest(int id)
    {
        var result = await _controller.OpIdOphalen(id, CancellationToken.None);

        var badRequest = Assert.IsType<BadRequestObjectResult>(result.Result);
        Assert.Equal("Ongeldig id.", badRequest.Value);
        _wijzigingLogServiceMock.Verify(s => s.OpIdOphalen(It.IsAny<int>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task OpIdOphalen_NotFound_ReturnsNotFound()
    {
        _wijzigingLogServiceMock
            .Setup(s => s.OpIdOphalen(55, It.IsAny<CancellationToken>()))
            .ReturnsAsync((WijzigingLogModel?)null);

        var result = await _controller.OpIdOphalen(55, CancellationToken.None);

        Assert.IsType<NotFoundResult>(result.Result);
    }

    [Fact]
    public async Task OpIdOphalen_ValidId_ReturnsOkWithResponse()
    {
        var gewijzigdOp = new DateTime(2025, 5, 2, 11, 30, 0, DateTimeKind.Utc);
        var log = new WijzigingLogModel
        {
            Id = 6,
            MetingId = 22,
            GewijzigdDoorId = 2,
            OudeWaarde = 4.2,
            NieuweWaarde = 4.5,
            Reden = "Herberekening",
            GewijzigdOp = gewijzigdOp
        };

        _wijzigingLogServiceMock
            .Setup(s => s.OpIdOphalen(6, It.IsAny<CancellationToken>()))
            .ReturnsAsync(log);

        var result = await _controller.OpIdOphalen(6, CancellationToken.None);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var response = Assert.IsType<WijzigingLogResponse>(ok.Value);
        Assert.Equal(6, response.Id);
        Assert.Equal(22, response.MetingId);
        Assert.Equal(gewijzigdOp, response.GewijzigdOp);
    }

    [Fact]
    public async Task Aanmaken_InvalidNullRequest_ReturnsBadRequest()
    {
        var result = await _controller.Aanmaken(null!, CancellationToken.None);

        var badRequest = Assert.IsType<BadRequestObjectResult>(result.Result);
        Assert.Equal("Geen gegevens meegegeven.", badRequest.Value);
        _wijzigingLogServiceMock.Verify(s => s.Aanmaken(It.IsAny<WijzigingLogModel>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Aanmaken_InvalidServiceResult_ReturnsBadRequest()
    {
        var request = new CreateWijzigingLogRequest
        {
            MetingId = 0,
            GewijzigdDoorId = 1,
            OudeWaarde = 1.0,
            NieuweWaarde = 2.0,
            Reden = "Test"
        };

        _wijzigingLogServiceMock
            .Setup(s => s.Aanmaken(It.IsAny<WijzigingLogModel>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((false, "Het veld 'MetingId' moet groter zijn dan 0.", null));

        var result = await _controller.Aanmaken(request, CancellationToken.None);

        var badRequest = Assert.IsType<BadRequestObjectResult>(result.Result);
        Assert.Equal("Het veld 'MetingId' moet groter zijn dan 0.", badRequest.Value);
    }

    [Fact]
    public async Task Aanmaken_ValidRequestWithoutGewijzigdOp_MapsDefaultAndReturnsCreatedAtAction()
    {
        var request = new CreateWijzigingLogRequest
        {
            MetingId = 14,
            GewijzigdDoorId = 5,
            OudeWaarde = 8.1,
            NieuweWaarde = 8.4,
            Reden = "Sensorcorrectie",
            GewijzigdOp = null
        };

        WijzigingLogModel? mappedInput = null;
        var created = new WijzigingLogModel
        {
            Id = 31,
            MetingId = 14,
            GewijzigdDoorId = 5,
            OudeWaarde = 8.1,
            NieuweWaarde = 8.4,
            Reden = "Sensorcorrectie",
            GewijzigdOp = default
        };

        _wijzigingLogServiceMock
            .Setup(s => s.Aanmaken(It.IsAny<WijzigingLogModel>(), It.IsAny<CancellationToken>()))
            .Callback(new Action<WijzigingLogModel, CancellationToken>((m, _) => mappedInput = m))
            .ReturnsAsync((true, null, created));

        var result = await _controller.Aanmaken(request, CancellationToken.None);

        var createdResult = Assert.IsType<CreatedAtActionResult>(result.Result);
        Assert.Equal(nameof(WijzigingLogController.OpIdOphalen), createdResult.ActionName);
        Assert.Equal(31, createdResult.RouteValues?["id"]);

        var response = Assert.IsType<WijzigingLogResponse>(createdResult.Value);
        Assert.Equal(31, response.Id);
        Assert.Equal("Sensorcorrectie", response.Reden);

        Assert.NotNull(mappedInput);
        Assert.Equal(default, mappedInput.GewijzigdOp);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task Bijwerken_InvalidId_ReturnsBadRequest(int id)
    {
        var request = new UpdateWijzigingLogRequest
        {
            MetingId = 1,
            GewijzigdDoorId = 1,
            OudeWaarde = 1.0,
            NieuweWaarde = 2.0,
            Reden = "Update"
        };

        var result = await _controller.Bijwerken(id, request, CancellationToken.None);

        var badRequest = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal("Ongeldig id.", badRequest.Value);
        _wijzigingLogServiceMock.Verify(s => s.Bijwerken(It.IsAny<int>(), It.IsAny<WijzigingLogModel>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Bijwerken_InvalidNullRequest_ReturnsBadRequest()
    {
        var result = await _controller.Bijwerken(4, null!, CancellationToken.None);

        var badRequest = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal("Geen gegevens meegegeven.", badRequest.Value);
        _wijzigingLogServiceMock.Verify(s => s.Bijwerken(It.IsAny<int>(), It.IsAny<WijzigingLogModel>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Bijwerken_InvalidData_ReturnsBadRequest()
    {
        var request = new UpdateWijzigingLogRequest
        {
            MetingId = 1,
            GewijzigdDoorId = 1,
            OudeWaarde = 1.0,
            NieuweWaarde = 2.0,
            Reden = ""
        };

        _wijzigingLogServiceMock
            .Setup(s => s.Bijwerken(4, It.IsAny<WijzigingLogModel>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((true, false, "Het veld 'Reden' is verplicht."));

        var result = await _controller.Bijwerken(4, request, CancellationToken.None);

        var badRequest = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal("Het veld 'Reden' is verplicht.", badRequest.Value);
    }

    [Fact]
    public async Task Bijwerken_NotFound_ReturnsNotFound()
    {
        var request = new UpdateWijzigingLogRequest
        {
            MetingId = 1,
            GewijzigdDoorId = 1,
            OudeWaarde = 1.0,
            NieuweWaarde = 2.0,
            Reden = "Update"
        };

        _wijzigingLogServiceMock
            .Setup(s => s.Bijwerken(4, It.IsAny<WijzigingLogModel>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((false, true, null));

        var result = await _controller.Bijwerken(4, request, CancellationToken.None);

        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task Bijwerken_Valid_ReturnsNoContent()
    {
        var gewijzigdOp = new DateTime(2025, 6, 1, 16, 0, 0, DateTimeKind.Utc);
        var request = new UpdateWijzigingLogRequest
        {
            MetingId = 9,
            GewijzigdDoorId = 2,
            OudeWaarde = 5.0,
            NieuweWaarde = 5.2,
            Reden = "Aangepast na review",
            GewijzigdOp = gewijzigdOp
        };

        WijzigingLogModel? sentModel = null;
        _wijzigingLogServiceMock
            .Setup(s => s.Bijwerken(8, It.IsAny<WijzigingLogModel>(), It.IsAny<CancellationToken>()))
            .Callback(new Action<int, WijzigingLogModel, CancellationToken>((_, m, _) => sentModel = m))
            .ReturnsAsync((true, true, null));

        var result = await _controller.Bijwerken(8, request, CancellationToken.None);

        Assert.IsType<NoContentResult>(result);
        Assert.NotNull(sentModel);
        Assert.Equal(8, sentModel.Id);
        Assert.Equal("Aangepast na review", sentModel.Reden);
        Assert.Equal(gewijzigdOp, sentModel.GewijzigdOp);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-4)]
    public async Task Verwijderen_InvalidId_ReturnsBadRequest(int id)
    {
        var result = await _controller.Verwijderen(id, CancellationToken.None);

        var badRequest = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal("Ongeldig id.", badRequest.Value);
        _wijzigingLogServiceMock.Verify(s => s.Verwijderen(It.IsAny<int>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Verwijderen_NotFound_ReturnsNotFound()
    {
        _wijzigingLogServiceMock
            .Setup(s => s.Verwijderen(15, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        var result = await _controller.Verwijderen(15, CancellationToken.None);

        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task Verwijderen_Valid_ReturnsNoContent()
    {
        _wijzigingLogServiceMock
            .Setup(s => s.Verwijderen(15, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var result = await _controller.Verwijderen(15, CancellationToken.None);

        Assert.IsType<NoContentResult>(result);
    }
}