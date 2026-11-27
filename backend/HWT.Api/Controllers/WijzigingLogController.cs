using HWT.Api.Contracts.WijzigingLog;
using HWT.Api.Mappings;
using HWT.Domain.Interfaces.Services;
using HWT.Domain.Models;
using Microsoft.AspNetCore.Mvc;

namespace HWT.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class WijzigingLogController : CrudControllerBase<
    WijzigingLogModel,
    CreateWijzigingLogRequest,
    UpdateWijzigingLogRequest,
    WijzigingLogResponse>
{
    public WijzigingLogController(IWijzigingLogService wijzigingLogService)
        : base(wijzigingLogService)
    {
    }

    protected override WijzigingLogModel NaarModel(CreateWijzigingLogRequest aanvraag) => aanvraag.ToModel();
    protected override WijzigingLogModel NaarModel(UpdateWijzigingLogRequest aanvraag, int id) => aanvraag.ToModel(id);
    protected override WijzigingLogResponse NaarResponse(WijzigingLogModel model) => model.ToResponse();
}