namespace HWT.Api.Contracts.Parameter;

public class UpdateParameterRequest : ParameterContractBase
{
    public bool IsActief { get; set; } = true;
}