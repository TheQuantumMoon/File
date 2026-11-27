using HWT.Api.Contracts.Meting;
using HWT.Domain.Models;

namespace HWT.Api.Mappings;

internal static class MetingMappings
{
    private static void CopyBaseToModel(MetingContractBase source, MetingModel target)
    {
        target.StaalnameId = source.StaalnameId;
        target.ParameterId = source.ParameterId;
        target.Waarde = source.Waarde;
        target.EenheidInBestand = source.EenheidInBestand;
        target.RuweTekstWaarde = source.RuweTekstWaarde;
        target.IsAchterafGecorrigeerd = source.IsAchterafGecorrigeerd;
    }

    public static MetingModel ToModel(this CreateMetingRequest request)
    {
        var model = new MetingModel();
        CopyBaseToModel(request, model);
        return model;
    }

    public static MetingModel ToModel(this UpdateMetingRequest request, int id)
    {
        var model = new MetingModel { Id = id };
        CopyBaseToModel(request, model);
        return model;
    }

    public static MetingResponse ToResponse(this MetingModel model) => new()
    {
        Id = model.Id,
        StaalnameId = model.StaalnameId,
        ParameterId = model.ParameterId,
        Waarde = model.Waarde,
        EenheidInBestand = model.EenheidInBestand,
        RuweTekstWaarde = model.RuweTekstWaarde,
        IsAchterafGecorrigeerd = model.IsAchterafGecorrigeerd
    };
}