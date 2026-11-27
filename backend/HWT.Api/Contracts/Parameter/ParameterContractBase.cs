namespace HWT.Api.Contracts.Parameter;

public abstract class ParameterContractBase
{
    public string Code { get; set; } = string.Empty;
    public string Naam { get; set; } = string.Empty;
    public string StandaardEenheid { get; set; } = string.Empty;
    public string Categorie { get; set; } = string.Empty;
}