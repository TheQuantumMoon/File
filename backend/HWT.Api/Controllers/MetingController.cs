using HWT.Api.Contracts.Meting;
using HWT.Api.Mappings;
using HWT.Domain.Interfaces.Services;
using HWT.Domain.Models;
using Microsoft.AspNetCore.Mvc;

namespace HWT.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MetingController : CrudControllerBase<
    MetingModel,
    CreateMetingRequest,
    UpdateMetingRequest,
    MetingResponse>
{
    public MetingController(IMetingService metingService)
        : base(metingService)
    {
    }

    protected override MetingModel NaarModel(CreateMetingRequest aanvraag) => aanvraag.ToModel();
    protected override MetingModel NaarModel(UpdateMetingRequest aanvraag, int id) => aanvraag.ToModel(id);
    protected override MetingResponse NaarResponse(MetingModel model) => model.ToResponse();
}