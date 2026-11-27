namespace HWT.Api.Contracts.Gebruiker;

public class GebruikerResponse : GebruikerContractBase, IHasId
{
    public int Id { get; set; }
    public DateTime AangemaaktOp { get; set; }
}