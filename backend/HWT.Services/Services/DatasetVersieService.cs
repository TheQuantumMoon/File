using HWT.Domain.Interfaces.Repositories;
using HWT.Domain.Interfaces.Services;
using HWT.Domain.Models;

namespace HWT.Services.Services;

public class DatasetVersieService : CrudServiceBase<DatasetVersieModel>, IDatasetVersieService
{
    public DatasetVersieService(IDatasetVersieRepository datasetVersieRepository)
        : base(datasetVersieRepository, "Geen datasetversiegegevens opgegeven.")
    {
    }

    protected override void SetId(DatasetVersieModel model, int id) => model.Id = id;

    protected override void VoorbereidenBijAanmaken(DatasetVersieModel datasetVersie)
    {
        if (datasetVersie.GeuploadOp == default)
        {
            datasetVersie.GeuploadOp = DateTime.UtcNow;
        }
    }

    protected override string? ValiderenSpecifiek(DatasetVersieModel datasetVersie)
    {
        if (datasetVersie.ProjectId <= 0)
        {
            return "Het veld 'ProjectId' moet groter zijn dan 0.";
        }

        if (datasetVersie.GeuploadDoorId <= 0)
        {
            return "Het veld 'GeuploadDoorId' moet groter zijn dan 0.";
        }

        if (datasetVersie.VersieNummer <= 0)
        {
            return "Het veld 'VersieNummer' moet groter zijn dan 0.";
        }

        if (string.IsNullOrWhiteSpace(datasetVersie.Status))
        {
            return "Het veld 'Status' is verplicht.";
        }

        if (string.IsNullOrWhiteSpace(datasetVersie.TemplateType))
        {
            return "Het veld 'TemplateType' is verplicht.";
        }

        if (string.IsNullOrWhiteSpace(datasetVersie.BronBestandNaam))
        {
            return "Het veld 'BronBestandNaam' is verplicht.";
        }

        if (string.IsNullOrWhiteSpace(datasetVersie.BestandPadOfUrl))
        {
            return "Het veld 'BestandPadOfUrl' is verplicht.";
        }

        return null;
    }
}