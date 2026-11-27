using HWT.Api.Contracts.Parameter;
using HWT.Api.Mappings;
using HWT.Domain.Interfaces.Services;
using HWT.Domain.Models;
using Microsoft.AspNetCore.Mvc;

namespace HWT.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ParameterController : CrudControllerBase<
    ParameterModel,
    CreateParameterRequest,
    UpdateParameterRequest,
    ParameterResponse>
{
    public ParameterController(IParameterService parameterService)
        : base(parameterService)
    {
    }

    protected override ParameterModel NaarModel(CreateParameterRequest aanvraag) => aanvraag.ToModel();
    protected override ParameterModel NaarModel(UpdateParameterRequest aanvraag, int id) => aanvraag.ToModel(id);
    protected override ParameterResponse NaarResponse(ParameterModel model) => model.ToResponse();
}