using HWT.Api.Contracts.Staalname;
using HWT.Api.Mappings;
using HWT.Domain.Interfaces.Services;
using HWT.Domain.Models;
using Microsoft.AspNetCore.Mvc;

namespace HWT.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StaalnameController : CrudControllerBase<
    StaalnameModel,
    CreateStaalnameRequest,
    UpdateStaalnameRequest,
    StaalnameResponse>
{
    public StaalnameController(IStaalnameService staalnameService)
        : base(staalnameService)
    {
    }

    protected override StaalnameModel NaarModel(CreateStaalnameRequest aanvraag) => aanvraag.ToModel();
    protected override StaalnameModel NaarModel(UpdateStaalnameRequest aanvraag, int id) => aanvraag.ToModel(id);
    protected override StaalnameResponse NaarResponse(StaalnameModel model) => model.ToResponse();
}