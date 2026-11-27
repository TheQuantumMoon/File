using HWT.Api.Contracts.Locatie;
using HWT.Domain.Models;

namespace HWT.Api.Mappings;

internal static class LocatieMappings
{
    private static void CopyBaseToModel(LocatieContractBase source, LocatieModel target)
    {
        target.Code = source.Code;
        target.WaterloopNaam = source.WaterloopNaam;
        target.Watertype = source.Watertype;
        target.GpsLat = source.GpsLat;
        target.GpsLon = source.GpsLon;
    }

    public static LocatieModel ToModel(this CreateLocatieRequest request)
    {
        var model = new LocatieModel();
        CopyBaseToModel(request, model);
        return model;
    }

    public static LocatieModel ToModel(this UpdateLocatieRequest request, int id)
    {
        var model = new LocatieModel { Id = id };
        CopyBaseToModel(request, model);
        return model;
    }

    public static LocatieResponse ToResponse(this LocatieModel model) => new()
    {
        Id = model.Id,
        Code = model.Code,
        WaterloopNaam = model.WaterloopNaam,
        Watertype = model.Watertype,
        GpsLat = model.GpsLat,
        GpsLon = model.GpsLon
    };
}