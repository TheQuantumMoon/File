namespace HWT.Api.Contracts.WijzigingLog;

public class UpdateWijzigingLogRequest : WijzigingLogContractBase
{
    public DateTime? GewijzigdOp { get; set; }
}