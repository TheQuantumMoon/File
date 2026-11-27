using HWT.Api.Contracts.Parameter;
using HWT.Api.Controllers;
using HWT.Domain.Interfaces.Services;
using HWT.Domain.Models;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace HWT.Tests.Controllers;

public class ParameterControllerTests
{
    private readonly Mock<IParameterService> _parameterServiceMock;
    private readonly ParameterController _controller;

    public ParameterControllerTests()
    {
        _parameterServiceMock = new Mock<IParameterService>();
        _controller = new ParameterController(_parameterServiceMock.Object);
    }

    [Fact]
    public async Task AlleOphalen_Valid_ReturnsOkWithMappedResponses()
    {
        using var cts = new CancellationTokenSource();
        var parameters = new List<ParameterModel>
        {
            new()
            {
                Id = 1,
                Code = "TEMP",
                Naam = "Temperatuur",
                StandaardEenheid = "°C",
                Categorie = "Fysisch",
                IsActief = true
            },
            new()
            {
                Id = 2,
                Code = "PH",
                Naam = "Zuurgraad",
                StandaardEenheid = "pH",
                Categorie = "Chemisch",
                IsActief = false
            }
        };

        _parameterServiceMock
            .Setup(s => s.AlleOphalen(cts.Token))
            .ReturnsAsync(parameters);

        var result = await _controller.AlleOphalen(cts.Token);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var items = Assert.IsAssignableFrom<IEnumerable<ParameterResponse>>(ok.Value).ToList();
        Assert.Equal(2, items.Count);
        Assert.Equal("TEMP", items[0].Code);
        Assert.True(items[0].IsActief);
        Assert.Equal("Zuurgraad", items[1].Naam);
        Assert.False(items[1].IsActief);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(-9)]
    public async Task OpIdOphalen_InvalidId_ReturnsBadRequest(int id)
    {
        var result = await _controller.OpIdOphalen(id, CancellationToken.None);

        var badRequest = Assert.IsType<BadRequestObjectResult>(result.Result);
        Assert.Equal("Ongeldig id.", badRequest.Value);
        _parameterServiceMock.Verify(s => s.OpIdOphalen(It.IsAny<int>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task OpIdOphalen_NotFound_ReturnsNotFound()
    {
        _parameterServiceMock
            .Setup(s => s.OpIdOphalen(42, It.IsAny<CancellationToken>()))
            .ReturnsAsync((ParameterModel?)null);

        var result = await _controller.OpIdOphalen(42, CancellationToken.None);

        Assert.IsType<NotFoundResult>(result.Result);
    }

    [Fact]
    public async Task OpIdOphalen_ValidId_ReturnsOkWithResponse()
    {
        var parameter = new ParameterModel
        {
            Id = 7,
            Code = "EC",
            Naam = "Geleidbaarheid",
            StandaardEenheid = "µS/cm",
            Categorie = "Fysisch",
            IsActief = true
        };

        _parameterServiceMock
            .Setup(s => s.OpIdOphalen(7, It.IsAny<CancellationToken>()))
            .ReturnsAsync(parameter);

        var result = await _controller.OpIdOphalen(7, CancellationToken.None);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var response = Assert.IsType<ParameterResponse>(ok.Value);
        Assert.Equal(7, response.Id);
        Assert.Equal("EC", response.Code);
        Assert.Equal("µS/cm", response.StandaardEenheid);
        Assert.True(response.IsActief);
    }

    [Fact]
    public async Task Aanmaken_InvalidNullRequest_ReturnsBadRequest()
    {
        var result = await _controller.Aanmaken(null!, CancellationToken.None);

        var badRequest = Assert.IsType<BadRequestObjectResult>(result.Result);
        Assert.Equal("Geen gegevens meegegeven.", badRequest.Value);
        _parameterServiceMock.Verify(s => s.Aanmaken(It.IsAny<ParameterModel>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Aanmaken_InvalidServiceResult_ReturnsBadRequest()
    {
        var request = new CreateParameterRequest
        {
            Code = "",
            Naam = "Temperatuur",
            StandaardEenheid = "°C",
            Categorie = "Fysisch",
            IsActief = true
        };

        _parameterServiceMock
            .Setup(s => s.Aanmaken(It.IsAny<ParameterModel>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((false, "Het veld 'Code' is verplicht.", null));

        var result = await _controller.Aanmaken(request, CancellationToken.None);

        var badRequest = Assert.IsType<BadRequestObjectResult>(result.Result);
        Assert.Equal("Het veld 'Code' is verplicht.", badRequest.Value);
    }

    [Fact]
    public async Task Aanmaken_ValidRequest_ReturnsCreatedAtAction()
    {
        var request = new CreateParameterRequest
        {
            Code = "DO",
            Naam = "Opgelost zuurstof",
            StandaardEenheid = "mg/L",
            Categorie = "Chemisch",
            IsActief = true
        };

        var created = new ParameterModel
        {
            Id = 19,
            Code = "DO",
            Naam = "Opgelost zuurstof",
            StandaardEenheid = "mg/L",
            Categorie = "Chemisch",
            IsActief = true
        };

        _parameterServiceMock
            .Setup(s => s.Aanmaken(It.IsAny<ParameterModel>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((true, null, created));

        var result = await _controller.Aanmaken(request, CancellationToken.None);

        var createdResult = Assert.IsType<CreatedAtActionResult>(result.Result);
        Assert.Equal(nameof(ParameterController.OpIdOphalen), createdResult.ActionName);
        Assert.Equal(19, createdResult.RouteValues?["id"]);

        var response = Assert.IsType<ParameterResponse>(createdResult.Value);
        Assert.Equal(19, response.Id);
        Assert.Equal("DO", response.Code);
        Assert.Equal("mg/L", response.StandaardEenheid);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task Bijwerken_InvalidId_ReturnsBadRequest(int id)
    {
        var request = new UpdateParameterRequest
        {
            Code = "TEMP",
            Naam = "Temperatuur",
            StandaardEenheid = "°C",
            Categorie = "Fysisch",
            IsActief = true
        };

        var result = await _controller.Bijwerken(id, request, CancellationToken.None);

        var badRequest = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal("Ongeldig id.", badRequest.Value);
        _parameterServiceMock.Verify(s => s.Bijwerken(It.IsAny<int>(), It.IsAny<ParameterModel>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Bijwerken_InvalidNullRequest_ReturnsBadRequest()
    {
        var result = await _controller.Bijwerken(4, null!, CancellationToken.None);

        var badRequest = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal("Geen gegevens meegegeven.", badRequest.Value);
        _parameterServiceMock.Verify(s => s.Bijwerken(It.IsAny<int>(), It.IsAny<ParameterModel>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Bijwerken_InvalidData_ReturnsBadRequest()
    {
        var request = new UpdateParameterRequest
        {
            Code = "TEMP",
            Naam = "",
            StandaardEenheid = "°C",
            Categorie = "Fysisch",
            IsActief = true
        };

        _parameterServiceMock
            .Setup(s => s.Bijwerken(4, It.IsAny<ParameterModel>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((true, false, "Het veld 'Naam' is verplicht."));

        var result = await _controller.Bijwerken(4, request, CancellationToken.None);

        var badRequest = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal("Het veld 'Naam' is verplicht.", badRequest.Value);
    }

    [Fact]
    public async Task Bijwerken_NotFound_ReturnsNotFound()
    {
        var request = new UpdateParameterRequest
        {
            Code = "TEMP",
            Naam = "Temperatuur",
            StandaardEenheid = "°C",
            Categorie = "Fysisch",
            IsActief = false
        };

        _parameterServiceMock
            .Setup(s => s.Bijwerken(4, It.IsAny<ParameterModel>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((false, true, null));

        var result = await _controller.Bijwerken(4, request, CancellationToken.None);

        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task Bijwerken_Valid_ReturnsNoContent()
    {
        var request = new UpdateParameterRequest
        {
            Code = "TURB",
            Naam = "Troebelheid",
            StandaardEenheid = "NTU",
            Categorie = "Fysisch",
            IsActief = true
        };

        ParameterModel? sentModel = null;
        _parameterServiceMock
            .Setup(s => s.Bijwerken(8, It.IsAny<ParameterModel>(), It.IsAny<CancellationToken>()))
            .Callback(new Action<int, ParameterModel, CancellationToken>((_, m, _) => sentModel = m))
            .ReturnsAsync((true, true, null));

        var result = await _controller.Bijwerken(8, request, CancellationToken.None);

        Assert.IsType<NoContentResult>(result);
        Assert.NotNull(sentModel);
        Assert.Equal(8, sentModel.Id);
        Assert.Equal("TURB", sentModel.Code);
        Assert.Equal("NTU", sentModel.StandaardEenheid);
        Assert.True(sentModel.IsActief);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-3)]
    public async Task Verwijderen_InvalidId_ReturnsBadRequest(int id)
    {
        var result = await _controller.Verwijderen(id, CancellationToken.None);

        var badRequest = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal("Ongeldig id.", badRequest.Value);
        _parameterServiceMock.Verify(s => s.Verwijderen(It.IsAny<int>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Verwijderen_NotFound_ReturnsNotFound()
    {
        _parameterServiceMock
            .Setup(s => s.Verwijderen(11, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        var result = await _controller.Verwijderen(11, CancellationToken.None);

        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task Verwijderen_Valid_ReturnsNoContent()
    {
        _parameterServiceMock
            .Setup(s => s.Verwijderen(11, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var result = await _controller.Verwijderen(11, CancellationToken.None);

        Assert.IsType<NoContentResult>(result);
    }
}