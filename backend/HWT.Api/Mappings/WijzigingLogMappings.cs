using HWT.Api.Contracts.WijzigingLog;
using HWT.Domain.Models;

namespace HWT.Api.Mappings;

internal static class WijzigingLogMappings
{
    private static void CopyBaseToModel(WijzigingLogContractBase source, WijzigingLogModel target)
    {
        target.MetingId = source.MetingId;
        target.GewijzigdDoorId = source.GewijzigdDoorId;
        target.OudeWaarde = source.OudeWaarde;
        target.NieuweWaarde = source.NieuweWaarde;
        target.Reden = source.Reden;
    }

    public static WijzigingLogModel ToModel(this CreateWijzigingLogRequest request)
    {
        var model = new WijzigingLogModel
        {
            GewijzigdOp = request.GewijzigdOp ?? default
        };
        CopyBaseToModel(request, model);
        return model;
    }

    public static WijzigingLogModel ToModel(this UpdateWijzigingLogRequest request, int id)
    {
        var model = new WijzigingLogModel
        {
            Id = id,
            GewijzigdOp = request.GewijzigdOp ?? default
        };
        CopyBaseToModel(request, model);
        return model;
    }

    public static WijzigingLogResponse ToResponse(this WijzigingLogModel model) => new()
    {
        Id = model.Id,
        MetingId = model.MetingId,
        GewijzigdDoorId = model.GewijzigdDoorId,
        OudeWaarde = model.OudeWaarde,
        NieuweWaarde = model.NieuweWaarde,
        Reden = model.Reden,
        GewijzigdOp = model.GewijzigdOp
    };
}