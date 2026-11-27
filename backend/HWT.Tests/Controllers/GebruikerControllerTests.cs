using HWT.Api.Contracts.Gebruiker;
using HWT.Api.Controllers;
using HWT.Domain.Interfaces.Services;
using HWT.Domain.Models;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace HWT.Tests.Controllers;

public class GebruikerControllerTests
{
    private readonly Mock<IGebruikerService> _gebruikerServiceMock;
    private readonly GebruikerController _controller;

    public GebruikerControllerTests()
    {
        _gebruikerServiceMock = new Mock<IGebruikerService>();
        _controller = new GebruikerController(_gebruikerServiceMock.Object);
    }

    [Fact]
    public async Task AlleOphalen_Valid_ReturnsOkWithMappedResponses()
    {
        using var cts = new CancellationTokenSource();
        var aangemaaktOp = new DateTime(2025, 2, 14, 10, 0, 0, DateTimeKind.Utc);
        var gebruikers = new List<GebruikerModel>
        {
            new()
            {
                Id = 1,
                HogentId = "HG-1001",
                IdentityserverId = "ids-1001",
                Naam = "Jan Peeters",
                Email = "jan.peeters@hogent.be",
                Rol = "Onderzoeker",
                AangemaaktOp = aangemaaktOp
            },
            new()
            {
                Id = 2,
                HogentId = "HG-1002",
                IdentityserverId = "ids-1002",
                Naam = "An De Vries",
                Email = "an.devries@hogent.be",
                Rol = "Beheerder",
                AangemaaktOp = aangemaaktOp.AddDays(1)
            }
        };

        _gebruikerServiceMock
            .Setup(s => s.AlleOphalen(cts.Token))
            .ReturnsAsync(gebruikers);

        var result = await _controller.AlleOphalen(cts.Token);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var items = Assert.IsAssignableFrom<IEnumerable<GebruikerResponse>>(ok.Value).ToList();
        Assert.Equal(2, items.Count);
        Assert.Equal("HG-1001", items[0].HogentId);
        Assert.Equal("jan.peeters@hogent.be", items[0].Email);
        Assert.Equal("Beheerder", items[1].Rol);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(-6)]
    public async Task OpIdOphalen_InvalidId_ReturnsBadRequest(int id)
    {
        var result = await _controller.OpIdOphalen(id, CancellationToken.None);

        var badRequest = Assert.IsType<BadRequestObjectResult>(result.Result);
        Assert.Equal("Ongeldig id.", badRequest.Value);
        _gebruikerServiceMock.Verify(s => s.OpIdOphalen(It.IsAny<int>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task OpIdOphalen_NotFound_ReturnsNotFound()
    {
        _gebruikerServiceMock
            .Setup(s => s.OpIdOphalen(88, It.IsAny<CancellationToken>()))
            .ReturnsAsync((GebruikerModel?)null);

        var result = await _controller.OpIdOphalen(88, CancellationToken.None);

        Assert.IsType<NotFoundResult>(result.Result);
    }

    [Fact]
    public async Task OpIdOphalen_ValidId_ReturnsOkWithResponse()
    {
        var aangemaaktOp = new DateTime(2025, 4, 20, 14, 15, 0, DateTimeKind.Utc);
        var gebruiker = new GebruikerModel
        {
            Id = 5,
            HogentId = "HG-1005",
            IdentityserverId = "ids-1005",
            Naam = "Pieter Janssens",
            Email = "pieter.janssens@hogent.be",
            Rol = "Student",
            AangemaaktOp = aangemaaktOp
        };

        _gebruikerServiceMock
            .Setup(s => s.OpIdOphalen(5, It.IsAny<CancellationToken>()))
            .ReturnsAsync(gebruiker);

        var result = await _controller.OpIdOphalen(5, CancellationToken.None);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var response = Assert.IsType<GebruikerResponse>(ok.Value);
        Assert.Equal(5, response.Id);
        Assert.Equal("HG-1005", response.HogentId);
        Assert.Equal(aangemaaktOp, response.AangemaaktOp);
    }

    [Fact]
    public async Task Aanmaken_InvalidNullRequest_ReturnsBadRequest()
    {
        var result = await _controller.Aanmaken(null!, CancellationToken.None);

        var badRequest = Assert.IsType<BadRequestObjectResult>(result.Result);
        Assert.Equal("Geen gegevens meegegeven.", badRequest.Value);
        _gebruikerServiceMock.Verify(s => s.Aanmaken(It.IsAny<GebruikerModel>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Aanmaken_InvalidServiceResult_ReturnsBadRequest()
    {
        var request = new CreateGebruikerRequest
        {
            HogentId = "HG-DUP",
            IdentityserverId = "ids-dup",
            Naam = "Dubbele Gebruiker",
            Email = "dup@hogent.be",
            Rol = "Student"
        };

        _gebruikerServiceMock
            .Setup(s => s.Aanmaken(It.IsAny<GebruikerModel>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((false, "E-mailadres is al in gebruik.", null));

        var result = await _controller.Aanmaken(request, CancellationToken.None);

        var badRequest = Assert.IsType<BadRequestObjectResult>(result.Result);
        Assert.Equal("E-mailadres is al in gebruik.", badRequest.Value);
    }

    [Fact]
    public async Task Aanmaken_ValidRequestWithoutAangemaaktOp_SetsUtcNowAndReturnsCreatedAtAction()
    {
        var beforeCall = DateTime.UtcNow;
        var request = new CreateGebruikerRequest
        {
            HogentId = "HG-2001",
            IdentityserverId = "ids-2001",
            Naam = "Sofie Vermeulen",
            Email = "sofie.vermeulen@hogent.be",
            Rol = "Onderzoeker",
            AangemaaktOp = null
        };

        GebruikerModel? mappedInput = null;
        var created = new GebruikerModel
        {
            Id = 17,
            HogentId = "HG-2001",
            IdentityserverId = "ids-2001",
            Naam = "Sofie Vermeulen",
            Email = "sofie.vermeulen@hogent.be",
            Rol = "Onderzoeker",
            AangemaaktOp = beforeCall
        };

        _gebruikerServiceMock
            .Setup(s => s.Aanmaken(It.IsAny<GebruikerModel>(), It.IsAny<CancellationToken>()))
            .Callback(new Action<GebruikerModel, CancellationToken>((m, _) => mappedInput = m))
            .ReturnsAsync((true, null, created));

        var result = await _controller.Aanmaken(request, CancellationToken.None);
        var afterCall = DateTime.UtcNow;

        var createdResult = Assert.IsType<CreatedAtActionResult>(result.Result);
        Assert.Equal(nameof(GebruikerController.OpIdOphalen), createdResult.ActionName);
        Assert.Equal(17, createdResult.RouteValues?["id"]);

        var response = Assert.IsType<GebruikerResponse>(createdResult.Value);
        Assert.Equal(17, response.Id);
        Assert.Equal("sofie.vermeulen@hogent.be", response.Email);

        Assert.NotNull(mappedInput);
        Assert.InRange(mappedInput.AangemaaktOp, beforeCall.AddSeconds(-1), afterCall.AddSeconds(1));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task Bijwerken_InvalidId_ReturnsBadRequest(int id)
    {
        var request = new UpdateGebruikerRequest
        {
            HogentId = "HG-1",
            IdentityserverId = "ids-1",
            Naam = "Test",
            Email = "test@hogent.be",
            Rol = "Student"
        };

        var result = await _controller.Bijwerken(id, request, CancellationToken.None);

        var badRequest = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal("Ongeldig id.", badRequest.Value);
        _gebruikerServiceMock.Verify(s => s.Bijwerken(It.IsAny<int>(), It.IsAny<GebruikerModel>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Bijwerken_InvalidNullRequest_ReturnsBadRequest()
    {
        var result = await _controller.Bijwerken(3, null!, CancellationToken.None);

        var badRequest = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal("Geen gegevens meegegeven.", badRequest.Value);
        _gebruikerServiceMock.Verify(s => s.Bijwerken(It.IsAny<int>(), It.IsAny<GebruikerModel>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Bijwerken_InvalidData_ReturnsBadRequest()
    {
        var request = new UpdateGebruikerRequest
        {
            HogentId = "HG-3",
            IdentityserverId = "ids-3",
            Naam = "",
            Email = "test3@hogent.be",
            Rol = "Student"
        };

        _gebruikerServiceMock
            .Setup(s => s.Bijwerken(3, It.IsAny<GebruikerModel>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((true, false, "Naam is verplicht."));

        var result = await _controller.Bijwerken(3, request, CancellationToken.None);

        var badRequest = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal("Naam is verplicht.", badRequest.Value);
    }

    [Fact]
    public async Task Bijwerken_NotFound_ReturnsNotFound()
    {
        var request = new UpdateGebruikerRequest
        {
            HogentId = "HG-3",
            IdentityserverId = "ids-3",
            Naam = "Bestaat niet",
            Email = "test3@hogent.be",
            Rol = "Student"
        };

        _gebruikerServiceMock
            .Setup(s => s.Bijwerken(3, It.IsAny<GebruikerModel>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((false, true, null));

        var result = await _controller.Bijwerken(3, request, CancellationToken.None);

        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task Bijwerken_Valid_ReturnsNoContent()
    {
        var aangemaaktOp = new DateTime(2025, 1, 10, 7, 45, 0, DateTimeKind.Utc);
        var request = new UpdateGebruikerRequest
        {
            HogentId = "HG-1009",
            IdentityserverId = "ids-1009",
            Naam = "Lukas Maes",
            Email = "lukas.maes@hogent.be",
            Rol = "Beheerder",
            AangemaaktOp = aangemaaktOp
        };

        GebruikerModel? sentModel = null;
        _gebruikerServiceMock
            .Setup(s => s.Bijwerken(9, It.IsAny<GebruikerModel>(), It.IsAny<CancellationToken>()))
            .Callback(new Action<int, GebruikerModel, CancellationToken>((_, m, _) => sentModel = m))
            .ReturnsAsync((true, true, null));

        var result = await _controller.Bijwerken(9, request, CancellationToken.None);

        Assert.IsType<NoContentResult>(result);
        Assert.NotNull(sentModel);
        Assert.Equal(9, sentModel.Id);
        Assert.Equal("Lukas Maes", sentModel.Naam);
        Assert.Equal("Beheerder", sentModel.Rol);
        Assert.Equal(aangemaaktOp, sentModel.AangemaaktOp);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-2)]
    public async Task Verwijderen_InvalidId_ReturnsBadRequest(int id)
    {
        var result = await _controller.Verwijderen(id, CancellationToken.None);

        var badRequest = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal("Ongeldig id.", badRequest.Value);
        _gebruikerServiceMock.Verify(s => s.Verwijderen(It.IsAny<int>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Verwijderen_NotFound_ReturnsNotFound()
    {
        _gebruikerServiceMock
            .Setup(s => s.Verwijderen(13, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        var result = await _controller.Verwijderen(13, CancellationToken.None);

        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task Verwijderen_Valid_ReturnsNoContent()
    {
        _gebruikerServiceMock
            .Setup(s => s.Verwijderen(13, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var result = await _controller.Verwijderen(13, CancellationToken.None);

        Assert.IsType<NoContentResult>(result);
    }
}