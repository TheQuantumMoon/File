using HWT.Domain.Interfaces.Repositories;
using HWT.Domain.Interfaces.Services;
using HWT.Domain.Models;

namespace HWT.Services.Services;

public class LocatieService : CrudServiceBase<LocatieModel>, ILocatieService
{
    public LocatieService(ILocatieRepository locatieRepository)
        : base(locatieRepository, "Geen locatiegegevens opgegeven.")
    {
    }

    protected override void SetId(LocatieModel model, int id) => model.Id = id;

    protected override string? ValiderenSpecifiek(LocatieModel locatie)
    {
        if (string.IsNullOrWhiteSpace(locatie.Code))
        {
            return "Het veld 'Code' is verplicht.";
        }

        if (locatie.GpsLat is < -90 or > 90)
        {
            return "GpsLat moet tussen -90 en 90 liggen.";
        }

        if (locatie.GpsLon is < -180 or > 180)
        {
            return "GpsLon moet tussen -180 en 180 liggen.";
        }

        return null;
    }
}