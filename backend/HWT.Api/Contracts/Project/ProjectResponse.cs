namespace HWT.Api.Contracts.Project;

public class ProjectResponse : ProjectContractBase, IHasId
{
    public int Id { get; set; }
}