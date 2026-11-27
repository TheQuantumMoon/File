using HWT.Api.Contracts.Staalname;
using HWT.Domain.Models;

namespace HWT.Api.Mappings;

internal static class StaalnameMappings
{
    private static void CopyBaseToModel(StaalnameContractBase source, StaalnameModel target)
    {
        target.LocatieId = source.LocatieId;
        target.DatasetVersieId = source.DatasetVersieId;
        target.DatumTijdstip = source.DatumTijdstip;
        target.FilterStatus = source.FilterStatus;
        target.MeetInstantie = source.MeetInstantie;
        target.FinaleMmifScore = source.FinaleMmifScore;
        target.Opmerkingen = source.Opmerkingen;
    }

    public static StaalnameModel ToModel(this CreateStaalnameRequest request)
    {
        var model = new StaalnameModel();
        CopyBaseToModel(request, model);
        return model;
    }

    public static StaalnameModel ToModel(this UpdateStaalnameRequest request, int id)
    {
        var model = new StaalnameModel { Id = id };
        CopyBaseToModel(request, model);
        return model;
    }

    public static StaalnameResponse ToResponse(this StaalnameModel model) => new()
    {
        Id = model.Id,
        LocatieId = model.LocatieId,
        DatasetVersieId = model.DatasetVersieId,
        DatumTijdstip = model.DatumTijdstip,
        FilterStatus = model.FilterStatus,
        MeetInstantie = model.MeetInstantie,
        FinaleMmifScore = model.FinaleMmifScore,
        Opmerkingen = model.Opmerkingen
    };
}
