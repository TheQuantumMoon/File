namespace LYL.Domain.Model;

public class GameRoom
{
    private readonly object configLock = new();
    private readonly object _tableLock = new();

    public GameRoom(Supervisor host, string roomCode, RoomGameConfig? config = null)
    {
        Host = host;
        RoomCode = roomCode;
        Config = config ?? new RoomGameConfig();

        for (int i = 1; i <= 4; i++)
        {
            Tables.Add(new Table { TableNumber = i });
        }
    }

    public Guid GameRoomId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string RoomCode { get; set; }
    public bool IsActive { get; set; }
    public Supervisor Host { get; set; }
    public List<Table> Tables { get; set; } = new();

    public RoomGameConfig Config { get; set; } = new();

    public bool TryUpdateConfig(RoomGameConfig updatedConfig)
    {
        lock (configLock)
        {
            if (IsActive)
            {
                return false;
            }

            Config = updatedConfig;
            return true;
        }
    }

    public Table AddTable()
    {
        lock (_tableLock)
        {
            int nextTableNumber = Tables.Count > 0 ? Tables.Max(t => t.TableNumber) + 1 : 1;
            var newTable = new Table { TableNumber = nextTableNumber };
            Tables.Add(newTable);
            return newTable;
        }
    }
}