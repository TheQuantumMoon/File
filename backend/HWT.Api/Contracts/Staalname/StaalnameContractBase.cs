namespace HWT.Api.Contracts.Staalname;

public abstract class StaalnameContractBase
{
    public int LocatieId { get; set; }
    public int DatasetVersieId { get; set; }
    public DateTime DatumTijdstip { get; set; }
    public string FilterStatus { get; set; } = string.Empty;
    public string MeetInstantie { get; set; } = string.Empty;
    public double? FinaleMmifScore { get; set; }
    public string? Opmerkingen { get; set; }
}