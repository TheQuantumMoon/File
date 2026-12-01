using LYL.Api.Contracts.EventCards;
using LYL.Api.Contracts.FirstWorkPhase;
using LYL.Api.Contracts.Game;
using LYL.Api.Contracts.StudentPhase;
using LYL.Api.Contracts.Supervisor;
using LYL.Domain.Model;
using LYL.Domain.Model.JsonModel;
using LYL.Domain.Model.JsonModel.Event;


namespace LYL.Domain.Services.Interfaces;

public interface IGameSessionService
{
    Task<CreateRoomResponse> CreateRoomAsync(CreateRoomRequest request);
    Task<JoinTableResponse> JoinTableAsync(JoinTableRequest request);
    Task<AddTableResponse> AddTableAsync(string roomCode);
    Task<LeaveTableResponse> LeaveTableAsync(LeaveTableRequest request);
    Task SetRoomActiveAsync(string roomCode, bool isActive);
    Task UpdatePlayerPhaseAsync(string roomCode, Guid playerId, string newPhase);

    Task<RoomStateResponse?> GetRoomStateAsync(string roomCode);

    //TODO Don't return model here! This was quick and dirty testing!
    Task<Character?> GetPlayerCharacterAsync(string roomCode, string playerId);
    Task<string> CompleteStudentPhaseAsync(string roomCode, Guid playerId, CompleteStudentPhaseRequest request);
    Task<string> CompleteFirstWorkPhaseAsync(string roomCode, Guid playerId);
    Task<bool> CheckPhaseInputsMonthlyAsync(string roomCode, Guid playerId, DossierCheckRequest request); //TODO aanpassen naa request
    Task<bool> CheckPhaseInputsCalcsAsync(string roomCode, Guid playerId, DossierCheckRequest request);
    Task<SupervisorDashboardResponse> GetSupervisorDashboardAsync(string roomCode);
    Task CloseRoomAsync(string roomCode);
    Task<Dictionary<int, List<EventCard>>> GetEventCards();
    Task<Dictionary<int, List<EventCard>>> GetEventCardsAsync(string roomCode);
    Task SaveEventCardsInput(string roomId, string playerId, EventCardSaveRequestContract request);
    Task<(InvestmentProfile Profile, InvestmentData InvestmentData)?> GetPlayerInvestmentContextAsync(string roomCode, Guid playerId);
    Task<(RoomGameConfig Config, bool IsActive)?> GetRoomConfigAsync(string roomCode);
    Task<RoomConfigUpdateResult> UpdateRoomConfigAsync(string roomCode, RoomGameConfig updatedConfig);
    Task<RoomConfigUpdateResult> ResetRoomConfigAsync(string roomCode);
}