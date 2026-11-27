using HWT.Domain.Interfaces.Repositories;
using HWT.Domain.Interfaces.Services;
using HWT.Domain.Models;

namespace HWT.Services.Services;

public class MetingService : CrudServiceBase<MetingModel>, IMetingService
{
    public MetingService(IMetingRepository metingRepository)
        : base(metingRepository, "Geen metinggegevens opgegeven.")
    {
    }

    protected override void SetId(MetingModel model, int id) => model.Id = id;

    protected override string? ValiderenSpecifiek(MetingModel meting)
    {
        if (meting.StaalnameId <= 0)
        {
            return "Het veld 'StaalnameId' moet groter zijn dan 0.";
        }

        if (meting.ParameterId <= 0)
        {
            return "Het veld 'ParameterId' moet groter zijn dan 0.";
        }

        return ValideerGetal(meting.Waarde, "Waarde");
    }
}