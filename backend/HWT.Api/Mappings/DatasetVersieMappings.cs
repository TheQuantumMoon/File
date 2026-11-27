using HWT.Api.Contracts.DatasetVersie;
using HWT.Domain.Models;

namespace HWT.Api.Mappings;

internal static class DatasetVersieMappings
{
    private static void CopyBaseToModel(DatasetVersieContractBase source, DatasetVersieModel target)
    {
        target.ProjectId = source.ProjectId;
        target.GeuploadDoorId = source.GeuploadDoorId;
        target.VersieNummer = source.VersieNummer;
        target.Status = source.Status;
        target.TemplateType = source.TemplateType;
        target.BronBestandNaam = source.BronBestandNaam;
        target.BestandPadOfUrl = source.BestandPadOfUrl;
    }

    public static DatasetVersieModel ToModel(this CreateDatasetVersieRequest request)
    {
        var model = new DatasetVersieModel
        {
            GeuploadOp = request.GeuploadOp ?? DateTime.UtcNow
        };
        CopyBaseToModel(request, model);
        return model;
    }

    public static DatasetVersieModel ToModel(this UpdateDatasetVersieRequest request, int id)
    {
        var model = new DatasetVersieModel
        {
            Id = id,
            GeuploadOp = request.GeuploadOp
        };
        CopyBaseToModel(request, model);
        return model;
    }

    public static DatasetVersieResponse ToResponse(this DatasetVersieModel model) => new()
    {
        Id = model.Id,
        ProjectId = model.ProjectId,
        GeuploadDoorId = model.GeuploadDoorId,
        VersieNummer = model.VersieNummer,
        Status = model.Status,
        TemplateType = model.TemplateType,
        BronBestandNaam = model.BronBestandNaam,
        BestandPadOfUrl = model.BestandPadOfUrl,
        GeuploadOp = model.GeuploadOp
    };
}