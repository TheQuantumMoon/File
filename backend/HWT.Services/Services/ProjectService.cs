using HWT.Domain.Interfaces.Repositories;
using HWT.Domain.Interfaces.Services;
using HWT.Domain.Models;

namespace HWT.Services.Services;

public class ProjectService : CrudServiceBase<ProjectModel>, IProjectService
{
    public ProjectService(IProjectRepository projectRepository)
        : base(projectRepository, "Geen projectgegevens opgegeven.")
    {
    }

    protected override void SetId(ProjectModel model, int id) => model.Id = id;

    protected override string? ValiderenSpecifiek(ProjectModel project)
    {
        if (project.AangemaaktDoorId <= 0)
        {
            return "Het veld 'AangemaaktDoorId' moet groter zijn dan 0.";
        }

        if (string.IsNullOrWhiteSpace(project.ProjectCode))
        {
            return "Het veld 'ProjectCode' is verplicht.";
        }

        if (project.ProjectCode.Length > 50)
        {
            return "Het veld 'ProjectCode' mag maximaal 50 tekens bevatten.";
        }

        if (string.IsNullOrWhiteSpace(project.Titel))
        {
            return "Het veld 'Titel' is verplicht.";
        }

        if (project.Titel.Length > 200)
        {
            return "Het veld 'Titel' mag maximaal 200 tekens bevatten.";
        }

        if (string.IsNullOrWhiteSpace(project.TypeAnalyse))
        {
            return "Het veld 'TypeAnalyse' is verplicht.";
        }

        if (project.TypeAnalyse.Length > 100)
        {
            return "Het veld 'TypeAnalyse' mag maximaal 100 tekens bevatten.";
        }

        if (!string.IsNullOrEmpty(project.CkanPackageId) && project.CkanPackageId.Length > 255)
        {
            return "Het veld 'CkanPackageId' mag maximaal 255 tekens bevatten.";
        }

        return null;
    }
}