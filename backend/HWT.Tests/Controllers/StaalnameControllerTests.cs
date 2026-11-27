using HWT.Api.Contracts.Staalname;
using HWT.Api.Controllers;
using HWT.Domain.Interfaces.Services;
using HWT.Domain.Models;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace HWT.Tests.Controllers;

public class StaalnameControllerTests
{
    private readonly Mock<IStaalnameService> _staalnameServiceMock;
    private readonly StaalnameController _controller;

    public StaalnameControllerTests()
    {
        _staalnameServiceMock = new Mock<IStaalnameService>();
        _controller = new StaalnameController(_staalnameServiceMock.Object);
    }

    [Fact]
    public async Task AlleOphalen_Valid_ReturnsOkWithMappedResponses()
    {
        using var cts = new CancellationTokenSource();
        var datumTijdstip = new DateTime(2025, 3, 22, 10, 30, 0, DateTimeKind.Utc);
        var staalnames = new List<StaalnameModel>
        {
            new()
            {
                Id = 1,
                LocatieId = 4,
                DatasetVersieId = 2,
                DatumTijdstip = datumTijdstip,
                FilterStatus = "Gevalideerd",
                MeetInstantie = "VMM",
                FinaleMmifScore = 0.75,
                Opmerkingen = "Standaard staalname"
            },
            new()
            {
                Id = 2,
                LocatieId = 5,
                DatasetVersieId = 2,
                DatumTijdstip = datumTijdstip.AddDays(1),
                FilterStatus = "In behandeling",
                MeetInstantie = "INBO",
                FinaleMmifScore = 0.50,
                Opmerkingen = null
            }
        };

        _staalnameServiceMock
            .Setup(s => s.AlleOphalen(cts.Token))
            .ReturnsAsync(staalnames);

        var result = await _controller.AlleOphalen(cts.Token);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var items = Assert.IsAssignableFrom<IEnumerable<StaalnameResponse>>(ok.Value).ToList();
        Assert.Equal(2, items.Count);
        Assert.Equal("VMM", items[0].MeetInstantie);
        Assert.Equal((double?)0.75, items[0].FinaleMmifScore);
        Assert.Null(items[1].Opmerkingen);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(-8)]
    public async Task OpIdOphalen_InvalidId_ReturnsBadRequest(int id)
    {
        var result = await _controller.OpIdOphalen(id, CancellationToken.None);

        var badRequest = Assert.IsType<BadRequestObjectResult>(result.Result);
        Assert.Equal("Ongeldig id.", badRequest.Value);
        _staalnameServiceMock.Verify(s => s.OpIdOphalen(It.IsAny<int>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task OpIdOphalen_NotFound_ReturnsNotFound()
    {
        _staalnameServiceMock
            .Setup(s => s.OpIdOphalen(99, It.IsAny<CancellationToken>()))
            .ReturnsAsync((StaalnameModel?)null);

        var result = await _controller.OpIdOphalen(99, CancellationToken.None);

        Assert.IsType<NotFoundResult>(result.Result);
    }

    [Fact]
    public async Task OpIdOphalen_ValidId_ReturnsOkWithResponse()
    {
        var datumTijdstip = new DateTime(2025, 4, 5, 8, 0, 0, DateTimeKind.Utc);
        var staalname = new StaalnameModel
        {
            Id = 7,
            LocatieId = 3,
            DatasetVersieId = 1,
            DatumTijdstip = datumTijdstip,
            FilterStatus = "Goedgekeurd",
            MeetInstantie = "VMM",
            FinaleMmifScore = 0.85,
            Opmerkingen = "Geen bijzonderheden"
        };

        _staalnameServiceMock
            .Setup(s => s.OpIdOphalen(7, It.IsAny<CancellationToken>()))
            .ReturnsAsync(staalname);

        var result = await _controller.OpIdOphalen(7, CancellationToken.None);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var response = Assert.IsType<StaalnameResponse>(ok.Value);
        Assert.Equal(7, response.Id);
        Assert.Equal("Goedgekeurd", response.FilterStatus);
        Assert.Equal((double?)0.85, response.FinaleMmifScore);
    }

    [Fact]
    public async Task Aanmaken_InvalidNullRequest_ReturnsBadRequest()
    {
        var result = await _controller.Aanmaken(null!, CancellationToken.None);

        var badRequest = Assert.IsType<BadRequestObjectResult>(result.Result);
        Assert.Equal("Geen gegevens meegegeven.", badRequest.Value);
        _staalnameServiceMock.Verify(s => s.Aanmaken(It.IsAny<StaalnameModel>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Aanmaken_InvalidServiceResult_ReturnsBadRequest()
    {
        var request = new CreateStaalnameRequest
        {
            LocatieId = 0,
            DatasetVersieId = 1,
            DatumTijdstip = new DateTime(2025, 3, 1, 10, 0, 0, DateTimeKind.Utc),
            FilterStatus = "Nieuw",
            MeetInstantie = "VMM",
            FinaleMmifScore = 0.40,
            Opmerkingen = null
        };

        _staalnameServiceMock
            .Setup(s => s.Aanmaken(It.IsAny<StaalnameModel>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((false, "Het veld 'LocatieId' moet groter zijn dan 0.", null));

        var result = await _controller.Aanmaken(request, CancellationToken.None);

        var badRequest = Assert.IsType<BadRequestObjectResult>(result.Result);
        Assert.Equal("Het veld 'LocatieId' moet groter zijn dan 0.", badRequest.Value);
    }

    [Fact]
    public async Task Aanmaken_ValidRequest_ReturnsCreatedAtAction()
    {
        var datumTijdstip = new DateTime(2025, 5, 12, 13, 45, 0, DateTimeKind.Utc);
        var request = new CreateStaalnameRequest
        {
            LocatieId = 6,
            DatasetVersieId = 3,
            DatumTijdstip = datumTijdstip,
            FilterStatus = "Actief",
            MeetInstantie = "VMM",
            FinaleMmifScore = 0.90,
            Opmerkingen = "Nieuwe monstername"
        };

        var created = new StaalnameModel
        {
            Id = 24,
            LocatieId = 6,
            DatasetVersieId = 3,
            DatumTijdstip = datumTijdstip,
            FilterStatus = "Actief",
            MeetInstantie = "VMM",
            FinaleMmifScore = 0.90,
            Opmerkingen = "Nieuwe monstername"
        };

        _staalnameServiceMock
            .Setup(s => s.Aanmaken(It.IsAny<StaalnameModel>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((true, null, created));

        var result = await _controller.Aanmaken(request, CancellationToken.None);

        var createdResult = Assert.IsType<CreatedAtActionResult>(result.Result);
        Assert.Equal(nameof(StaalnameController.OpIdOphalen), createdResult.ActionName);
        Assert.Equal(24, createdResult.RouteValues?["id"]);

        var response = Assert.IsType<StaalnameResponse>(createdResult.Value);
        Assert.Equal(24, response.Id);
        Assert.Equal((double?)0.90, response.FinaleMmifScore);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task Bijwerken_InvalidId_ReturnsBadRequest(int id)
    {
        var request = new UpdateStaalnameRequest
        {
            LocatieId = 1,
            DatasetVersieId = 1,
            DatumTijdstip = new DateTime(2025, 3, 1, 10, 0, 0, DateTimeKind.Utc),
            FilterStatus = "Actief",
            MeetInstantie = "VMM",
            FinaleMmifScore = 0.60,
            Opmerkingen = null
        };

        var result = await _controller.Bijwerken(id, request, CancellationToken.None);

        var badRequest = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal("Ongeldig id.", badRequest.Value);
        _staalnameServiceMock.Verify(s => s.Bijwerken(It.IsAny<int>(), It.IsAny<StaalnameModel>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Bijwerken_InvalidNullRequest_ReturnsBadRequest()
    {
        var result = await _controller.Bijwerken(4, null!, CancellationToken.None);

        var badRequest = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal("Geen gegevens meegegeven.", badRequest.Value);
        _staalnameServiceMock.Verify(s => s.Bijwerken(It.IsAny<int>(), It.IsAny<StaalnameModel>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Bijwerken_InvalidData_ReturnsBadRequest()
    {
        var request = new UpdateStaalnameRequest
        {
            LocatieId = 1,
            DatasetVersieId = 1,
            DatumTijdstip = new DateTime(2025, 3, 1, 10, 0, 0, DateTimeKind.Utc),
            FilterStatus = "",
            MeetInstantie = "VMM",
            FinaleMmifScore = 0.60,
            Opmerkingen = null
        };

        _staalnameServiceMock
            .Setup(s => s.Bijwerken(4, It.IsAny<StaalnameModel>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((true, false, "Het veld 'FilterStatus' is verplicht."));

        var result = await _controller.Bijwerken(4, request, CancellationToken.None);

        var badRequest = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal("Het veld 'FilterStatus' is verplicht.", badRequest.Value);
    }

    [Fact]
    public async Task Bijwerken_NotFound_ReturnsNotFound()
    {
        var request = new UpdateStaalnameRequest
        {
            LocatieId = 1,
            DatasetVersieId = 1,
            DatumTijdstip = new DateTime(2025, 3, 1, 10, 0, 0, DateTimeKind.Utc),
            FilterStatus = "Actief",
            MeetInstantie = "VMM",
            FinaleMmifScore = 0.60,
            Opmerkingen = null
        };

        _staalnameServiceMock
            .Setup(s => s.Bijwerken(4, It.IsAny<StaalnameModel>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((false, true, null));

        var result = await _controller.Bijwerken(4, request, CancellationToken.None);

        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task Bijwerken_Valid_ReturnsNoContent()
    {
        var datumTijdstip = new DateTime(2025, 7, 1, 14, 0, 0, DateTimeKind.Utc);
        var request = new UpdateStaalnameRequest
        {
            LocatieId = 8,
            DatasetVersieId = 4,
            DatumTijdstip = datumTijdstip,
            FilterStatus = "Voltooid",
            MeetInstantie = "VMM",
            FinaleMmifScore = 0.80,
            Opmerkingen = "Bijgewerkt"
        };

        StaalnameModel? sentModel = null;
        _staalnameServiceMock
            .Setup(s => s.Bijwerken(10, It.IsAny<StaalnameModel>(), It.IsAny<CancellationToken>()))
            .Callback(new Action<int, StaalnameModel, CancellationToken>((_, m, _) => sentModel = m))
            .ReturnsAsync((true, true, null));

        var result = await _controller.Bijwerken(10, request, CancellationToken.None);

        Assert.IsType<NoContentResult>(result);
        Assert.NotNull(sentModel);
        Assert.Equal(10, sentModel.Id);
        Assert.Equal("Voltooid", sentModel.FilterStatus);
        Assert.Equal((double?)0.80, sentModel.FinaleMmifScore);
        Assert.Equal(datumTijdstip, sentModel.DatumTijdstip);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    public async Task Verwijderen_InvalidId_ReturnsBadRequest(int id)
    {
        var result = await _controller.Verwijderen(id, CancellationToken.None);

        var badRequest = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal("Ongeldig id.", badRequest.Value);
        _staalnameServiceMock.Verify(s => s.Verwijderen(It.IsAny<int>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Verwijderen_NotFound_ReturnsNotFound()
    {
        _staalnameServiceMock
            .Setup(s => s.Verwijderen(18, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        var result = await _controller.Verwijderen(18, CancellationToken.None);

        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task Verwijderen_Valid_ReturnsNoContent()
    {
        _staalnameServiceMock
            .Setup(s => s.Verwijderen(18, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var result = await _controller.Verwijderen(18, CancellationToken.None);

        Assert.IsType<NoContentResult>(result);
    }
}