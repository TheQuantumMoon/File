using HWT.Api.Contracts.DatasetVersie;
using HWT.Api.Controllers;
using HWT.Domain.Interfaces.Services;
using HWT.Domain.Models;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace HWT.Tests.Controllers;

public class DatasetVersieControllerTests
{
    private readonly Mock<IDatasetVersieService> _datasetVersieServiceMock;
    private readonly DatasetVersieController _controller;

    public DatasetVersieControllerTests()
    {
        _datasetVersieServiceMock = new Mock<IDatasetVersieService>();
        _controller = new DatasetVersieController(_datasetVersieServiceMock.Object);
    }

    [Fact]
    public async Task AlleOphalen_Valid_ReturnsOkWithMappedResponses()
    {
        using var cts = new CancellationTokenSource();
        var geuploadOp = new DateTime(2025, 3, 10, 8, 30, 0, DateTimeKind.Utc);
        var versies = new List<DatasetVersieModel>
        {
            new()
            {
                Id = 1,
                ProjectId = 4,
                GeuploadDoorId = 2,
                VersieNummer = 1,
                Status = "Actief",
                TemplateType = "Standaard",
                BronBestandNaam = "metingen_v1.csv",
                BestandPadOfUrl = "/uploads/metingen_v1.csv",
                GeuploadOp = geuploadOp
            },
            new()
            {
                Id = 2,
                ProjectId = 4,
                GeuploadDoorId = 5,
                VersieNummer = 2,
                Status = "Concept",
                TemplateType = "Uitgebreid",
                BronBestandNaam = "metingen_v2.csv",
                BestandPadOfUrl = "https://example.com/metingen_v2.csv",
                GeuploadOp = geuploadOp.AddDays(1)
            }
        };

        _datasetVersieServiceMock
            .Setup(s => s.AlleOphalen(cts.Token))
            .ReturnsAsync(versies);

        var result = await _controller.AlleOphalen(cts.Token);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var items = Assert.IsAssignableFrom<IEnumerable<DatasetVersieResponse>>(ok.Value).ToList();
        Assert.Equal(2, items.Count);
        Assert.Equal("metingen_v1.csv", items[0].BronBestandNaam);
        Assert.Equal("Actief", items[0].Status);
        Assert.Equal(2, items[1].VersieNummer);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(-5)]
    public async Task OpIdOphalen_InvalidId_ReturnsBadRequest(int id)
    {
        var result = await _controller.OpIdOphalen(id, CancellationToken.None);

        var badRequest = Assert.IsType<BadRequestObjectResult>(result.Result);
        Assert.Equal("Ongeldig id.", badRequest.Value);
        _datasetVersieServiceMock.Verify(s => s.OpIdOphalen(It.IsAny<int>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task OpIdOphalen_NotFound_ReturnsNotFound()
    {
        _datasetVersieServiceMock
            .Setup(s => s.OpIdOphalen(77, It.IsAny<CancellationToken>()))
            .ReturnsAsync((DatasetVersieModel?)null);

        var result = await _controller.OpIdOphalen(77, CancellationToken.None);

        Assert.IsType<NotFoundResult>(result.Result);
    }

    [Fact]
    public async Task OpIdOphalen_ValidId_ReturnsOkWithResponse()
    {
        var geuploadOp = new DateTime(2025, 5, 1, 12, 0, 0, DateTimeKind.Utc);
        var versie = new DatasetVersieModel
        {
            Id = 9,
            ProjectId = 3,
            GeuploadDoorId = 1,
            VersieNummer = 1,
            Status = "Gepubliceerd",
            TemplateType = "Standaard",
            BronBestandNaam = "data.xlsx",
            BestandPadOfUrl = "/files/data.xlsx",
            GeuploadOp = geuploadOp
        };

        _datasetVersieServiceMock
            .Setup(s => s.OpIdOphalen(9, It.IsAny<CancellationToken>()))
            .ReturnsAsync(versie);

        var result = await _controller.OpIdOphalen(9, CancellationToken.None);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var response = Assert.IsType<DatasetVersieResponse>(ok.Value);
        Assert.Equal(9, response.Id);
        Assert.Equal("data.xlsx", response.BronBestandNaam);
        Assert.Equal(geuploadOp, response.GeuploadOp);
    }

    [Fact]
    public async Task Aanmaken_InvalidNullRequest_ReturnsBadRequest()
    {
        var result = await _controller.Aanmaken(null!, CancellationToken.None);

        var badRequest = Assert.IsType<BadRequestObjectResult>(result.Result);
        Assert.Equal("Geen gegevens meegegeven.", badRequest.Value);
        _datasetVersieServiceMock.Verify(s => s.Aanmaken(It.IsAny<DatasetVersieModel>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Aanmaken_InvalidServiceResult_ReturnsBadRequest()
    {
        var request = new CreateDatasetVersieRequest
        {
            ProjectId = 0,
            GeuploadDoorId = 1,
            VersieNummer = 1,
            Status = "Concept",
            TemplateType = "Standaard",
            BronBestandNaam = "test.csv",
            BestandPadOfUrl = "/test.csv"
        };

        _datasetVersieServiceMock
            .Setup(s => s.Aanmaken(It.IsAny<DatasetVersieModel>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((false, "Het veld 'ProjectId' moet groter zijn dan 0.", null));

        var result = await _controller.Aanmaken(request, CancellationToken.None);

        var badRequest = Assert.IsType<BadRequestObjectResult>(result.Result);
        Assert.Equal("Het veld 'ProjectId' moet groter zijn dan 0.", badRequest.Value);
    }

    [Fact]
    public async Task Aanmaken_ValidRequestWithoutGeuploadOp_SetsUtcNowAndReturnsCreatedAtAction()
    {
        var beforeCall = DateTime.UtcNow;
        var request = new CreateDatasetVersieRequest
        {
            ProjectId = 6,
            GeuploadDoorId = 2,
            VersieNummer = 3,
            Status = "Actief",
            TemplateType = "CSV",
            BronBestandNaam = "import.csv",
            BestandPadOfUrl = "/imports/import.csv",
            GeuploadOp = null
        };

        DatasetVersieModel? mappedInput = null;
        var created = new DatasetVersieModel
        {
            Id = 21,
            ProjectId = 6,
            GeuploadDoorId = 2,
            VersieNummer = 3,
            Status = "Actief",
            TemplateType = "CSV",
            BronBestandNaam = "import.csv",
            BestandPadOfUrl = "/imports/import.csv",
            GeuploadOp = beforeCall
        };

        _datasetVersieServiceMock
            .Setup(s => s.Aanmaken(It.IsAny<DatasetVersieModel>(), It.IsAny<CancellationToken>()))
            .Callback(new Action<DatasetVersieModel, CancellationToken>((m, _) => mappedInput = m))
            .ReturnsAsync((true, null, created));

        var result = await _controller.Aanmaken(request, CancellationToken.None);
        var afterCall = DateTime.UtcNow;

        var createdResult = Assert.IsType<CreatedAtActionResult>(result.Result);
        Assert.Equal(nameof(DatasetVersieController.OpIdOphalen), createdResult.ActionName);
        Assert.Equal(21, createdResult.RouteValues?["id"]);

        var response = Assert.IsType<DatasetVersieResponse>(createdResult.Value);
        Assert.Equal(21, response.Id);
        Assert.Equal("import.csv", response.BronBestandNaam);

        Assert.NotNull(mappedInput);
        Assert.InRange(mappedInput.GeuploadOp, beforeCall.AddSeconds(-1), afterCall.AddSeconds(1));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task Bijwerken_InvalidId_ReturnsBadRequest(int id)
    {
        var request = new UpdateDatasetVersieRequest
        {
            ProjectId = 1,
            GeuploadDoorId = 1,
            VersieNummer = 1,
            Status = "Actief",
            TemplateType = "CSV",
            BronBestandNaam = "a.csv",
            BestandPadOfUrl = "/a.csv"
        };

        var result = await _controller.Bijwerken(id, request, CancellationToken.None);

        var badRequest = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal("Ongeldig id.", badRequest.Value);
        _datasetVersieServiceMock.Verify(s => s.Bijwerken(It.IsAny<int>(), It.IsAny<DatasetVersieModel>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Bijwerken_InvalidNullRequest_ReturnsBadRequest()
    {
        var result = await _controller.Bijwerken(4, null!, CancellationToken.None);

        var badRequest = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal("Geen gegevens meegegeven.", badRequest.Value);
        _datasetVersieServiceMock.Verify(s => s.Bijwerken(It.IsAny<int>(), It.IsAny<DatasetVersieModel>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Bijwerken_InvalidData_ReturnsBadRequest()
    {
        var request = new UpdateDatasetVersieRequest
        {
            ProjectId = 1,
            GeuploadDoorId = 1,
            VersieNummer = 1,
            Status = "",
            TemplateType = "CSV",
            BronBestandNaam = "a.csv",
            BestandPadOfUrl = "/a.csv"
        };

        _datasetVersieServiceMock
            .Setup(s => s.Bijwerken(4, It.IsAny<DatasetVersieModel>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((true, false, "Het veld 'Status' is verplicht."));

        var result = await _controller.Bijwerken(4, request, CancellationToken.None);

        var badRequest = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal("Het veld 'Status' is verplicht.", badRequest.Value);
    }

    [Fact]
    public async Task Bijwerken_NotFound_ReturnsNotFound()
    {
        var request = new UpdateDatasetVersieRequest
        {
            ProjectId = 1,
            GeuploadDoorId = 1,
            VersieNummer = 1,
            Status = "Actief",
            TemplateType = "CSV",
            BronBestandNaam = "a.csv",
            BestandPadOfUrl = "/a.csv"
        };

        _datasetVersieServiceMock
            .Setup(s => s.Bijwerken(4, It.IsAny<DatasetVersieModel>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((false, true, null));

        var result = await _controller.Bijwerken(4, request, CancellationToken.None);

        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task Bijwerken_Valid_ReturnsNoContent()
    {
        var geuploadOp = new DateTime(2025, 6, 15, 9, 0, 0, DateTimeKind.Utc);
        var request = new UpdateDatasetVersieRequest
        {
            ProjectId = 2,
            GeuploadDoorId = 3,
            VersieNummer = 4,
            Status = "Actief",
            TemplateType = "XLSX",
            BronBestandNaam = "update.xlsx",
            BestandPadOfUrl = "/files/update.xlsx",
            GeuploadOp = geuploadOp
        };

        DatasetVersieModel? sentModel = null;
        _datasetVersieServiceMock
            .Setup(s => s.Bijwerken(12, It.IsAny<DatasetVersieModel>(), It.IsAny<CancellationToken>()))
            .Callback(new Action<int, DatasetVersieModel, CancellationToken>((_, m, _) => sentModel = m))
            .ReturnsAsync((true, true, null));

        var result = await _controller.Bijwerken(12, request, CancellationToken.None);

        Assert.IsType<NoContentResult>(result);
        Assert.NotNull(sentModel);
        Assert.Equal(12, sentModel.Id);
        Assert.Equal("update.xlsx", sentModel.BronBestandNaam);
        Assert.Equal(geuploadOp, sentModel.GeuploadOp);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-2)]
    public async Task Verwijderen_InvalidId_ReturnsBadRequest(int id)
    {
        var result = await _controller.Verwijderen(id, CancellationToken.None);

        var badRequest = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal("Ongeldig id.", badRequest.Value);
        _datasetVersieServiceMock.Verify(s => s.Verwijderen(It.IsAny<int>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Verwijderen_NotFound_ReturnsNotFound()
    {
        _datasetVersieServiceMock
            .Setup(s => s.Verwijderen(16, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        var result = await _controller.Verwijderen(16, CancellationToken.None);

        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task Verwijderen_Valid_ReturnsNoContent()
    {
        _datasetVersieServiceMock
            .Setup(s => s.Verwijderen(16, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var result = await _controller.Verwijderen(16, CancellationToken.None);

        Assert.IsType<NoContentResult>(result);
    }
}