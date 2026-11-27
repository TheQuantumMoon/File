using HWT.Domain.Interfaces.Repositories;
using HWT.Domain.Interfaces.Services;
using HWT.Domain.Models;

namespace HWT.Services.Services;

public class ParameterService : CrudServiceBase<ParameterModel>, IParameterService
{
    public ParameterService(IParameterRepository parameterRepository)
        : base(parameterRepository, "Geen parametergegevens opgegeven.")
    {
    }

    protected override void SetId(ParameterModel model, int id) => model.Id = id;

    protected override string? ValiderenSpecifiek(ParameterModel parameter)
    {
        if (string.IsNullOrWhiteSpace(parameter.Code))
        {
            return "Het veld 'Code' is verplicht.";
        }

        if (parameter.Code.Length > 100)
        {
            return "Het veld 'Code' mag maximaal 100 tekens bevatten.";
        }

        if (string.IsNullOrWhiteSpace(parameter.Naam))
        {
            return "Het veld 'Naam' is verplicht.";
        }

        if (parameter.Naam.Length > 150)
        {
            return "Het veld 'Naam' mag maximaal 150 tekens bevatten.";
        }

        if (string.IsNullOrWhiteSpace(parameter.StandaardEenheid))
        {
            return "Het veld 'StandaardEenheid' is verplicht.";
        }

        if (parameter.StandaardEenheid.Length > 50)
        {
            return "Het veld 'StandaardEenheid' mag maximaal 50 tekens bevatten.";
        }

        if (string.IsNullOrWhiteSpace(parameter.Categorie))
        {
            return "Het veld 'Categorie' is verplicht.";
        }

        if (parameter.Categorie.Length > 50)
        {
            return "Het veld 'Categorie' mag maximaal 50 tekens bevatten.";
        }

        return null;
    }
}