namespace HWT.Api.Contracts.Locatie;

public abstract class LocatieContractBase
{
    public string Code { get; set; } = string.Empty;
    public string? WaterloopNaam { get; set; }
    public string? Watertype { get; set; }
    public double? GpsLat { get; set; }
    public double? GpsLon { get; set; }
}