using HWT.Api.Contracts.DatasetVersie;
using HWT.Api.Mappings;
using HWT.Domain.Interfaces.Services;
using HWT.Domain.Models;
using Microsoft.AspNetCore.Mvc;

namespace HWT.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DatasetVersieController : CrudControllerBase<
    DatasetVersieModel,
    CreateDatasetVersieRequest,
    UpdateDatasetVersieRequest,
    DatasetVersieResponse>
{
    public DatasetVersieController(IDatasetVersieService datasetVersieService)
        : base(datasetVersieService)
    {
    }

    protected override DatasetVersieModel NaarModel(CreateDatasetVersieRequest aanvraag) => aanvraag.ToModel();
    protected override DatasetVersieModel NaarModel(UpdateDatasetVersieRequest aanvraag, int id) => aanvraag.ToModel(id);
    protected override DatasetVersieResponse NaarResponse(DatasetVersieModel model) => model.ToResponse();
}