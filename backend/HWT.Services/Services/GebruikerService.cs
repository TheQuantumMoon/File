using HWT.Domain.Interfaces.Repositories;
using HWT.Domain.Interfaces.Services;
using HWT.Domain.Models;

namespace HWT.Services.Services;

public class GebruikerService : CrudServiceBase<GebruikerModel>, IGebruikerService
{
    public GebruikerService(IGebruikerRepository gebruikerRepository)
        : base(gebruikerRepository, "Geen gebruikersgegevens opgegeven.")
    {
    }

    protected override void SetId(GebruikerModel model, int id) => model.Id = id;

    protected override void VoorbereidenBijAanmaken(GebruikerModel gebruiker)
    {
        if (gebruiker.AangemaaktOp == default)
        {
            gebruiker.AangemaaktOp = DateTime.UtcNow;
        }
    }

    protected override string? ValiderenSpecifiek(GebruikerModel gebruiker)
    {
        if (string.IsNullOrWhiteSpace(gebruiker.Naam))
        {
            return "Het veld 'Naam' is verplicht.";
        }

        if (string.IsNullOrWhiteSpace(gebruiker.Email))
        {
            return "Het veld 'Email' is verplicht.";
        }

        if (string.IsNullOrWhiteSpace(gebruiker.Rol))
        {
            return "Het veld 'Rol' is verplicht.";
        }

        return null;
    }
}