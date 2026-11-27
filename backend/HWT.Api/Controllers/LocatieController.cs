using HWT.Api.Contracts.Locatie;
using HWT.Api.Mappings;
using HWT.Domain.Interfaces.Services;
using HWT.Domain.Models;
using Microsoft.AspNetCore.Mvc;

namespace HWT.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LocatieController : CrudControllerBase<
    LocatieModel,
    CreateLocatieRequest,
    UpdateLocatieRequest,
    LocatieResponse>
{
    public LocatieController(ILocatieService locatieService)
        : base(locatieService)
    {
    }

    protected override LocatieModel NaarModel(CreateLocatieRequest aanvraag) => aanvraag.ToModel();
    protected override LocatieModel NaarModel(UpdateLocatieRequest aanvraag, int id) => aanvraag.ToModel(id);
    protected override LocatieResponse NaarResponse(LocatieModel model) => model.ToResponse();
}