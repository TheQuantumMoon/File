namespace HWT.Api.Contracts.WijzigingLog;

public class WijzigingLogResponse : WijzigingLogContractBase, IHasId
{
    public int Id { get; set; }
    public DateTime GewijzigdOp { get; set; }
}