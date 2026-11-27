using HWT.Domain.Interfaces.Repositories;
using HWT.Domain.Interfaces.Services;
using HWT.Domain.Models;

namespace HWT.Services.Services;

public class StaalnameService : CrudServiceBase<StaalnameModel>, IStaalnameService
{
    public StaalnameService(IStaalnameRepository staalnameRepository)
        : base(staalnameRepository, "Geen staalnamegegevens opgegeven.")
    {
    }

    protected override void SetId(StaalnameModel model, int id) => model.Id = id;

    protected override string? ValiderenSpecifiek(StaalnameModel staalname)
    {
        if (staalname.LocatieId <= 0)
        {
            return "Het veld 'LocatieId' moet groter zijn dan 0.";
        }

        if (staalname.DatasetVersieId <= 0)
        {
            return "Het veld 'DatasetVersieId' moet groter zijn dan 0.";
        }

        if (staalname.DatumTijdstip == default)
        {
            return "Het veld 'DatumTijdstip' is verplicht.";
        }

        if (string.IsNullOrWhiteSpace(staalname.FilterStatus))
        {
            return "Het veld 'FilterStatus' is verplicht.";
        }

        if (staalname.FilterStatus.Length > 20)
        {
            return "Het veld 'FilterStatus' mag maximaal 20 tekens bevatten.";
        }

        if (string.IsNullOrWhiteSpace(staalname.MeetInstantie))
        {
            return "Het veld 'MeetInstantie' is verplicht.";
        }

        if (staalname.MeetInstantie.Length > 30)
        {
            return "Het veld 'MeetInstantie' mag maximaal 30 tekens bevatten.";
        }

        return ValideerGetal(staalname.FinaleMmifScore, "FinaleMmifScore");
    }
}