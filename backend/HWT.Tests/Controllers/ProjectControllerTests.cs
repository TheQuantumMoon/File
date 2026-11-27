using HWT.Api.Contracts.Project;
using HWT.Api.Controllers;
using HWT.Domain.Interfaces.Services;
using HWT.Domain.Models;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace HWT.Tests.Controllers;

public class ProjectControllerTests
{
    private readonly Mock<IProjectService> _projectServiceMock;
    private readonly ProjectController _controller;

    public ProjectControllerTests()
    {
        _projectServiceMock = new Mock<IProjectService>();
        _controller = new ProjectController(_projectServiceMock.Object);
    }

    [Fact]
    public async Task AlleOphalen_Valid_ReturnsOkWithMappedResponses()
    {
        using var cts = new CancellationTokenSource();
        var projects = new List<ProjectModel>
        {
            new()
            {
                Id = 1,
                AangemaaktDoorId = 3,
                ProjectCode = "PRJ-001",
                Titel = "Waterkwaliteit Schelde",
                TypeAnalyse = "Fysisch-chemisch",
                BeschrijvingMetadata = "Basismetingen",
                SharepointUrl = "https://example.sharepoint.com/prj-001",
                CkanPackageId = "pkg-1",
                IsHistorisch = false
            },
            new()
            {
                Id = 2,
                AangemaaktDoorId = 5,
                ProjectCode = "PRJ-002",
                Titel = "Archief 2022",
                TypeAnalyse = "Biologisch",
                IsHistorisch = true
            }
        };

        _projectServiceMock
            .Setup(s => s.AlleOphalen(cts.Token))
            .ReturnsAsync(projects);

        var result = await _controller.AlleOphalen(cts.Token);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var items = Assert.IsAssignableFrom<IEnumerable<ProjectResponse>>(ok.Value).ToList();
        Assert.Equal(2, items.Count);
        Assert.Equal("PRJ-001", items[0].ProjectCode);
        Assert.Equal("https://example.sharepoint.com/prj-001", items[0].SharepointUrl);
        Assert.True(items[1].IsHistorisch);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(-4)]
    public async Task OpIdOphalen_InvalidId_ReturnsBadRequest(int id)
    {
        var result = await _controller.OpIdOphalen(id, CancellationToken.None);

        var badRequest = Assert.IsType<BadRequestObjectResult>(result.Result);
        Assert.Equal("Ongeldig id.", badRequest.Value);
        _projectServiceMock.Verify(s => s.OpIdOphalen(It.IsAny<int>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task OpIdOphalen_NotFound_ReturnsNotFound()
    {
        _projectServiceMock
            .Setup(s => s.OpIdOphalen(40, It.IsAny<CancellationToken>()))
            .ReturnsAsync((ProjectModel?)null);

        var result = await _controller.OpIdOphalen(40, CancellationToken.None);

        Assert.IsType<NotFoundResult>(result.Result);
    }

    [Fact]
    public async Task OpIdOphalen_ValidId_ReturnsOkWithResponse()
    {
        var project = new ProjectModel
        {
            Id = 8,
            AangemaaktDoorId = 2,
            ProjectCode = "PRJ-008",
            Titel = "Bemonstering Kanaal",
            TypeAnalyse = "Chemisch",
            CkanPackageId = "ckan-88"
        };

        _projectServiceMock
            .Setup(s => s.OpIdOphalen(8, It.IsAny<CancellationToken>()))
            .ReturnsAsync(project);

        var result = await _controller.OpIdOphalen(8, CancellationToken.None);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var response = Assert.IsType<ProjectResponse>(ok.Value);
        Assert.Equal(8, response.Id);
        Assert.Equal("PRJ-008", response.ProjectCode);
        Assert.Equal("ckan-88", response.CkanPackageId);
    }

    [Fact]
    public async Task Aanmaken_InvalidNullRequest_ReturnsBadRequest()
    {
        var result = await _controller.Aanmaken(null!, CancellationToken.None);

        var badRequest = Assert.IsType<BadRequestObjectResult>(result.Result);
        Assert.Equal("Geen gegevens meegegeven.", badRequest.Value);
        _projectServiceMock.Verify(s => s.Aanmaken(It.IsAny<ProjectModel>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Aanmaken_InvalidServiceResult_ReturnsBadRequest()
    {
        var request = new CreateProjectRequest
        {
            ProjectCode = "PRJ-DUP",
            Titel = "Dubbel project"
        };

        _projectServiceMock
            .Setup(s => s.Aanmaken(It.IsAny<ProjectModel>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((false, "Projectcode bestaat al.", null));

        var result = await _controller.Aanmaken(request, CancellationToken.None);

        var badRequest = Assert.IsType<BadRequestObjectResult>(result.Result);
        Assert.Equal("Projectcode bestaat al.", badRequest.Value);
    }

    [Fact]
    public async Task Aanmaken_ValidRequest_ReturnsCreatedAtAction()
    {
        var request = new CreateProjectRequest
        {
            AangemaaktDoorId = 6,
            ProjectCode = "PRJ-101",
            Titel = "Nieuw meetnet",
            TypeAnalyse = "Fysisch",
            BeschrijvingMetadata = "Metadata info",
            SharepointUrl = "https://example.sharepoint.com/prj-101",
            CkanPackageId = "pkg-101",
            IsHistorisch = false
        };

        ProjectModel? mappedInput = null;
        var created = new ProjectModel
        {
            Id = 19,
            AangemaaktDoorId = 6,
            ProjectCode = "PRJ-101",
            Titel = "Nieuw meetnet",
            TypeAnalyse = "Fysisch",
            BeschrijvingMetadata = "Metadata info",
            SharepointUrl = "https://example.sharepoint.com/prj-101",
            CkanPackageId = "pkg-101",
            IsHistorisch = false
        };

        _projectServiceMock
            .Setup(s => s.Aanmaken(It.IsAny<ProjectModel>(), It.IsAny<CancellationToken>()))
            .Callback<ProjectModel, CancellationToken>((m, _) => mappedInput = m)
            .ReturnsAsync((true, null, created));

        var result = await _controller.Aanmaken(request, CancellationToken.None);

        var createdResult = Assert.IsType<CreatedAtActionResult>(result.Result);
        Assert.Equal(nameof(ProjectController.OpIdOphalen), createdResult.ActionName);
        Assert.Equal(19, createdResult.RouteValues?["id"]);

        var response = Assert.IsType<ProjectResponse>(createdResult.Value);
        Assert.Equal(19, response.Id);
        Assert.Equal("PRJ-101", response.ProjectCode);

        Assert.NotNull(mappedInput);
        Assert.Equal(6, mappedInput.AangemaaktDoorId);
        Assert.Equal("Nieuw meetnet", mappedInput.Titel);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task Bijwerken_InvalidId_ReturnsBadRequest(int id)
    {
        var request = new UpdateProjectRequest { ProjectCode = "PRJ-1", Titel = "Test" };

        var result = await _controller.Bijwerken(id, request, CancellationToken.None);

        var badRequest = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal("Ongeldig id.", badRequest.Value);
        _projectServiceMock.Verify(s => s.Bijwerken(It.IsAny<int>(), It.IsAny<ProjectModel>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Bijwerken_InvalidNullRequest_ReturnsBadRequest()
    {
        var result = await _controller.Bijwerken(3, null!, CancellationToken.None);

        var badRequest = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal("Geen gegevens meegegeven.", badRequest.Value);
        _projectServiceMock.Verify(s => s.Bijwerken(It.IsAny<int>(), It.IsAny<ProjectModel>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Bijwerken_InvalidData_ReturnsBadRequest()
    {
        var request = new UpdateProjectRequest { ProjectCode = "", Titel = "Zonder code" };

        _projectServiceMock
            .Setup(s => s.Bijwerken(3, It.IsAny<ProjectModel>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((true, false, "Projectcode is verplicht."));

        var result = await _controller.Bijwerken(3, request, CancellationToken.None);

        var badRequest = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal("Projectcode is verplicht.", badRequest.Value);
    }

    [Fact]
    public async Task Bijwerken_NotFound_ReturnsNotFound()
    {
        var request = new UpdateProjectRequest { ProjectCode = "PRJ-3", Titel = "Bestaat niet" };

        _projectServiceMock
            .Setup(s => s.Bijwerken(3, It.IsAny<ProjectModel>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((false, true, null));

        var result = await _controller.Bijwerken(3, request, CancellationToken.None);

        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task Bijwerken_Valid_ReturnsNoContent()
    {
        var request = new UpdateProjectRequest
        {
            AangemaaktDoorId = 4,
            ProjectCode = "PRJ-010",
            Titel = "Bijgewerkt project",
            TypeAnalyse = "Chemisch",
            IsHistorisch = true
        };

        ProjectModel? sentModel = null;
        _projectServiceMock
            .Setup(s => s.Bijwerken(10, It.IsAny<ProjectModel>(), It.IsAny<CancellationToken>()))
            .Callback<int, ProjectModel, CancellationToken>((_, m, _) => sentModel = m)
            .ReturnsAsync((true, true, null));

        var result = await _controller.Bijwerken(10, request, CancellationToken.None);

        Assert.IsType<NoContentResult>(result);
        Assert.NotNull(sentModel);
        Assert.Equal(10, sentModel.Id);
        Assert.Equal("Bijgewerkt project", sentModel.Titel);
        Assert.True(sentModel.IsHistorisch);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-2)]
    public async Task Verwijderen_InvalidId_ReturnsBadRequest(int id)
    {
        var result = await _controller.Verwijderen(id, CancellationToken.None);

        var badRequest = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal("Ongeldig id.", badRequest.Value);
        _projectServiceMock.Verify(s => s.Verwijderen(It.IsAny<int>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Verwijderen_NotFound_ReturnsNotFound()
    {
        _projectServiceMock
            .Setup(s => s.Verwijderen(11, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        var result = await _controller.Verwijderen(11, CancellationToken.None);

        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task Verwijderen_Valid_ReturnsNoContent()
    {
        _projectServiceMock
            .Setup(s => s.Verwijderen(11, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var result = await _controller.Verwijderen(11, CancellationToken.None);

        Assert.IsType<NoContentResult>(result);
    }
}