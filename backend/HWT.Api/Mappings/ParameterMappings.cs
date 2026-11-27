using HWT.Api.Contracts.Parameter;
using HWT.Domain.Models;

namespace HWT.Api.Mappings;

internal static class ParameterMappings
{
    private static void CopyBaseToModel(ParameterContractBase source, ParameterModel target)
    {
        target.Code = source.Code;
        target.Naam = source.Naam;
        target.StandaardEenheid = source.StandaardEenheid;
        target.Categorie = source.Categorie;
    }

    public static ParameterModel ToModel(this CreateParameterRequest request)
    {
        var model = new ParameterModel { IsActief = request.IsActief };
        CopyBaseToModel(request, model);
        return model;
    }

    public static ParameterModel ToModel(this UpdateParameterRequest request, int id)
    {
        var model = new ParameterModel
        {
            Id = id,
            IsActief = request.IsActief
        };
        CopyBaseToModel(request, model);
        return model;
    }

    public static ParameterResponse ToResponse(this ParameterModel model) => new()
    {
        Id = model.Id,
        Code = model.Code,
        Naam = model.Naam,
        StandaardEenheid = model.StandaardEenheid,
        Categorie = model.Categorie,
        IsActief = model.IsActief
    };
}