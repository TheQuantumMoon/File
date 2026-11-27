using HWT.Api.Contracts.Gebruiker;
using HWT.Domain.Models;

namespace HWT.Api.Mappings;

internal static class GebruikerMappings
{
    private static void CopyBaseToModel(GebruikerContractBase source, GebruikerModel target)
    {
        target.HogentId = source.HogentId;
        target.IdentityserverId = source.IdentityserverId;
        target.Naam = source.Naam;
        target.Email = source.Email;
        target.Rol = source.Rol;
    }

    public static GebruikerModel ToModel(this CreateGebruikerRequest request)
    {
        var model = new GebruikerModel
        {
            AangemaaktOp = request.AangemaaktOp ?? DateTime.UtcNow
        };
        CopyBaseToModel(request, model);
        return model;
    }

    public static GebruikerModel ToModel(this UpdateGebruikerRequest request, int id)
    {
        var model = new GebruikerModel
        {
            Id = id,
            AangemaaktOp = request.AangemaaktOp
        };
        CopyBaseToModel(request, model);
        return model;
    }

    public static GebruikerResponse ToResponse(this GebruikerModel model) => new()
    {
        Id = model.Id,
        HogentId = model.HogentId,
        IdentityserverId = model.IdentityserverId,
        Naam = model.Naam,
        Email = model.Email,
        Rol = model.Rol,
        AangemaaktOp = model.AangemaaktOp
    };
}
