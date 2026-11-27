using HWT.Api.Contracts.Project;
using HWT.Api.Mappings;
using HWT.Domain.Interfaces.Services;
using HWT.Domain.Models;
using Microsoft.AspNetCore.Mvc;

namespace HWT.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProjectController : CrudControllerBase<
    ProjectModel,
    CreateProjectRequest,
    UpdateProjectRequest,
    ProjectResponse>
{
    public ProjectController(IProjectService projectService)
        : base(projectService)
    {
    }

    protected override ProjectModel NaarModel(CreateProjectRequest aanvraag) => aanvraag.ToModel();
    protected override ProjectModel NaarModel(UpdateProjectRequest aanvraag, int id) => aanvraag.ToModel(id);
    protected override ProjectResponse NaarResponse(ProjectModel model) => model.ToResponse();
}