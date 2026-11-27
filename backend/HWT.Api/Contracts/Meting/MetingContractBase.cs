namespace HWT.Api.Contracts.Meting;

public abstract class MetingContractBase
{
    public int StaalnameId { get; set; }
    public int ParameterId { get; set; }
    public double? Waarde { get; set; }
    public string? EenheidInBestand { get; set; }
    public string? RuweTekstWaarde { get; set; }
    public bool IsAchterafGecorrigeerd { get; set; }
}