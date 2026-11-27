namespace HWT.Api.Contracts.Parameter;

public class CreateParameterRequest : ParameterContractBase
{
    public bool IsActief { get; set; } = true;
}