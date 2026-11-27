namespace HWT.Api.Contracts.WijzigingLog;

public class CreateWijzigingLogRequest : WijzigingLogContractBase
{
    public DateTime? GewijzigdOp { get; set; }
}