using HWT.Api.Contracts.Project;
using HWT.Domain.Models;

namespace HWT.Api.Mappings;

internal static class ProjectMappings
{
    private static void CopyBaseToModel(ProjectContractBase source, ProjectModel target)
    {
        target.AangemaaktDoorId = source.AangemaaktDoorId;
        target.ProjectCode = source.ProjectCode;
        target.Titel = source.Titel;
        target.TypeAnalyse = source.TypeAnalyse;
        target.BeschrijvingMetadata = source.BeschrijvingMetadata;
        target.SharepointUrl = source.SharepointUrl;
        target.CkanPackageId = source.CkanPackageId;
        target.IsHistorisch = source.IsHistorisch;
    }

    public static ProjectModel ToModel(this CreateProjectRequest request)
    {
        var model = new ProjectModel();
        CopyBaseToModel(request, model);
        return model;
    }

    public static ProjectModel ToModel(this UpdateProjectRequest request, int id)
    {
        var model = new ProjectModel { Id = id };
        CopyBaseToModel(request, model);
        return model;
    }

    public static ProjectResponse ToResponse(this ProjectModel model) => new()
    {
        Id = model.Id,
        AangemaaktDoorId = model.AangemaaktDoorId,
        ProjectCode = model.ProjectCode,
        Titel = model.Titel,
        TypeAnalyse = model.TypeAnalyse,
        BeschrijvingMetadata = model.BeschrijvingMetadata,
        SharepointUrl = model.SharepointUrl,
        CkanPackageId = model.CkanPackageId,
        IsHistorisch = model.IsHistorisch
    };
}