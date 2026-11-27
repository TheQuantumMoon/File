namespace HWT.Api.Contracts.Parameter;

public class ParameterResponse : ParameterContractBase, IHasId
{
    public int Id { get; set; }
    public bool IsActief { get; set; }
}