namespace LYL.Api.Contracts.Game;

public class AddTableResponse
{
    public string RoomCode { get; set; } = string.Empty;
    public int TableNumber { get; set; }
    public int TotalTables { get; set; }
}