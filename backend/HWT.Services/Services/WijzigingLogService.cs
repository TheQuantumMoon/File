using HWT.Domain.Interfaces.Repositories;
using HWT.Domain.Interfaces.Services;
using HWT.Domain.Models;

namespace HWT.Services.Services;

public class WijzigingLogService : CrudServiceBase<WijzigingLogModel>, IWijzigingLogService
{
    public WijzigingLogService(IWijzigingLogRepository wijzigingLogRepository)
        : base(wijzigingLogRepository, "Geen wijzigingloggegevens opgegeven.")
    {
    }

    protected override void SetId(WijzigingLogModel model, int id) => model.Id = id;

    protected override string? ValiderenSpecifiek(WijzigingLogModel wijzigingLog)
    {
        if (wijzigingLog.MetingId <= 0)
        {
            return "Het veld 'MetingId' moet groter zijn dan 0.";
        }

        if (wijzigingLog.GewijzigdDoorId <= 0)
        {
            return "Het veld 'GewijzigdDoorId' moet groter zijn dan 0.";
        }

        return ValideerGetal(wijzigingLog.OudeWaarde, "OudeWaarde")
            ?? ValideerGetal(wijzigingLog.NieuweWaarde, "NieuweWaarde");
    }
}