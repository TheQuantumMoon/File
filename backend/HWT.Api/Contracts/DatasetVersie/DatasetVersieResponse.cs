namespace HWT.Api.Contracts.DatasetVersie;

public class DatasetVersieResponse : DatasetVersieContractBase, IHasId
{
    public int Id { get; set; }
    public DateTime GeuploadOp { get; set; }
}