namespace HWT.Api.Contracts.WijzigingLog;

public abstract class WijzigingLogContractBase
{
    public int MetingId { get; set; }
    public int GewijzigdDoorId { get; set; }
    public double? OudeWaarde { get; set; }
    public double? NieuweWaarde { get; set; }
    public string? Reden { get; set; }
}