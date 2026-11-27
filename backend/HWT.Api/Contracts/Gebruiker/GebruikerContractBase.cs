namespace HWT.Api.Contracts.Gebruiker;

public abstract class GebruikerContractBase
{
    public string? HogentId { get; set; }
    public string? IdentityserverId { get; set; }
    public string Naam { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Rol { get; set; } = string.Empty;
}