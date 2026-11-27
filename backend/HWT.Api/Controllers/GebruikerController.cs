using HWT.Api.Contracts.Gebruiker;
using HWT.Api.Mappings;
using HWT.Domain.Interfaces.Services;
using HWT.Domain.Models;
using Microsoft.AspNetCore.Mvc;

namespace HWT.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class GebruikerController : CrudControllerBase<
    GebruikerModel,
    CreateGebruikerRequest,
    UpdateGebruikerRequest,
    GebruikerResponse>
{
    public GebruikerController(IGebruikerService gebruikerService)
        : base(gebruikerService)
    {
    }

    protected override GebruikerModel NaarModel(CreateGebruikerRequest aanvraag) => aanvraag.ToModel();
    protected override GebruikerModel NaarModel(UpdateGebruikerRequest aanvraag, int id) => aanvraag.ToModel(id);
    protected override GebruikerResponse NaarResponse(GebruikerModel model) => model.ToResponse();
}