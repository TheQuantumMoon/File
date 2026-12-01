using System.Diagnostics.CodeAnalysis;
using LYL.Api.Contracts.EventCards;
using LYL.Api.Contracts.FirstWorkPhase;
using LYL.Api.Contracts.Game;
using LYL.Api.Contracts.Supervisor;
using LYL.Api.Contracts.StudentPhase;
using LYL.Domain.Model;
using LYL.Domain.Model.Dossiers;
using LYL.Domain.Model.Interfaces;
using LYL.Domain.Model.JsonModel;
using LYL.Domain.Model.JsonModel.Event;
using LYL.Domain.Model.States;
using LYL.Domain.Services.Interfaces;
using LYL.Domain.Services.Mapping;

namespace LYL.Domain.Services;

public class GameSessionService : IGameSessionService
{
    private readonly IGameRoomRepository roomRepo;
    private readonly ISupervisorRepository supervisorRepo;
    private readonly IJsonSerializerService jsonSerializer;
    private readonly IMemoryAccessService memoryAccessService;
    private readonly IInvestmentCalculator investmentCalculator;

    public GameSessionService(IGameRoomRepository roomRepo, ISupervisorRepository supervisorRepo,
        IJsonSerializerService jsonSerializer, IMemoryAccessService memoryService, IInvestmentCalculator investmentCalculator)
    {
        this.roomRepo = roomRepo;
        this.supervisorRepo = supervisorRepo;
        this.jsonSerializer = jsonSerializer;
        this.memoryAccessService = memoryService;
        this.investmentCalculator =  investmentCalculator;
    }

    public async Task<CreateRoomResponse> CreateRoomAsync(CreateRoomRequest request)
    {
        var supervisor = await supervisorRepo.GetByIdAsync(request.SupervisorId);
        //TODO: Handle this cleaner
        if (supervisor == null)
        {
            throw new ArgumentException("Docent niet gevonden.");
        }

        var roomConfig = memoryAccessService.CreateRoomConfigSnapshot() ?? new RoomGameConfig();
        var room = new GameRoom(supervisor, GenerateRoomCode(), roomConfig);

        await roomRepo.AddAsync(room);
        
        return new CreateRoomResponse
        {
            RoomCode = room.RoomCode
        };
    }

    public async Task<JoinTableResponse> JoinTableAsync(JoinTableRequest request)
    {
        var room = await roomRepo.GetByRoomCodeAsync(request.RoomCode);
        if (room == null) throw new ArgumentException("Room does not exist.");

        var table = room.Tables.FirstOrDefault(t => t.TableNumber == request.TableNumber);
        if (table == null) throw new ArgumentException("Table does not exist.");

        var existingPlayer = table.Players.FirstOrDefault(p => p.Nickname == request.NickName);

        Player activePlayer;

        if (existingPlayer != null)
        {
            activePlayer = existingPlayer;
        }
        else
        {
            activePlayer = new Player
            {
                PlayerId = Guid.NewGuid(),
                Nickname = request.NickName,
                CurrentPhase = room.IsActive ? "student-phase" : "waiting"
            };

            if (!table.TryAddPlayer(activePlayer))
            {
                throw new InvalidOperationException("This table is full.");
            }
        }

        var response = new JoinTableResponse
        {
            NickName = request.NickName,
            TableNumber = request.TableNumber,
            PlayerId = activePlayer.PlayerId,
            IsGameAlreadyStarted = room.IsActive,
            CurrentPhase = activePlayer.CurrentPhase
        };

        await roomRepo.UpdateAsync(room);

        return response;
    }

    public async Task<LeaveTableResponse> LeaveTableAsync(LeaveTableRequest request)
    {
        var room = await roomRepo.GetByRoomCodeAsync(request.RoomCode);
        if (room == null) throw new ArgumentException("Room does not exist.");

        var table = room.Tables.FirstOrDefault(t => t.Players.Any(p => p.PlayerId == request.PlayerId));
        if (table == null) throw new ArgumentException("Table does not exist.");

        //If players are not inside the DB we can use linq to find them?
        var playerToRemove = table.Players.FirstOrDefault(p => p.PlayerId == request.PlayerId);
        if (playerToRemove == null)
        {
            throw new ArgumentException("Player zit niet aan deze tafel.");
        }

        table.RemovePlayer(playerToRemove);

        await roomRepo.UpdateAsync(room);

        var response = new LeaveTableResponse
        {
            TableNumber = request.TableNumber,
            PlayerId = playerToRemove.PlayerId
        };
        return response;
    }

    public async Task SetRoomActiveAsync(string roomCode, bool isActive)
    {
        var room = await roomRepo.GetByRoomCodeAsync(roomCode);
        if (room == null) throw new ArgumentException("Room not found");

        room.IsActive = isActive;

        if (isActive)
        {
            foreach (var table in room.Tables)
            {
                table.Characters = room.Config.Characters.Select(c => c.Clone()).ToList();
                var tablePartners = room.Config.Partners.Select(p => p.Clone()).ToList();
                table.AssignCharactersToPlayers(tablePartners);
                foreach (var player in table.Players)
                {
                    player.CurrentPhase = "character-discovery";
                }
            }
        }

        await roomRepo.UpdateAsync(room);
    }

    public async Task UpdatePlayerPhaseAsync(string roomCode, Guid playerId, string newPhase)
    {
        var room = await roomRepo.GetByRoomCodeAsync(roomCode);
        if (room == null) throw new ArgumentException("Room not found");

        var player = room.Tables
            .SelectMany(t => t.Players)
            .FirstOrDefault(p => p.PlayerId == playerId);

        if (player == null) throw new ArgumentException("Player not found");

        player.CurrentPhase = newPhase;
        await roomRepo.UpdateAsync(room);
    }

    //TODO Use mapping? 
    public async Task<RoomStateResponse?> GetRoomStateAsync(string roomCode)
    {
        var room = await roomRepo.GetByRoomCodeAsync(roomCode);

        if (room == null) return null;

        var response = new RoomStateResponse
        {
            RoomCode = room.RoomCode,
            IsActive = room.IsActive,
            TableCount = room.Tables.Count,
            Players = new List<PlayerStateDto>()
        };

        foreach (var table in room.Tables)
        {
            foreach (var player in table.Players)
            {
                response.Players.Add(new PlayerStateDto
                {
                    PlayerId = player.PlayerId.ToString(),
                    NickName = player.Nickname,
                    TableNumber = table.TableNumber,
                    IsOffline = false,
                    CurrentPhase = player.CurrentPhase
                });
            }
        }
        return response;
    }

    public async Task<SupervisorDashboardResponse> GetSupervisorDashboardAsync(string roomCode)
    {
        var room = await roomRepo.GetByRoomCodeAsync(roomCode);
        if (room == null) throw new ArgumentException("Room not found");

        var players = room.Tables.SelectMany(t => t.Players).ToList();
        var totalPlayers = players.Count;

        var response = new SupervisorDashboardResponse
        {
            TotalPlayers = totalPlayers
        };

        if (totalPlayers == 0)
        {
            return response;
        }

        var mobilityCounts = new Dictionary<string, int>
        {
            ["Geen wagen"] = 0,
            ["Kleine wagen"] = 0,
            ["Gezinswagen"] = 0,
            ["Sportwagen"] = 0
        };

        var insuranceCounts = new Dictionary<string, int>
        {
            ["Autoverzekering"] = 0,
            ["Brandverzekering"] = 0,
            ["Familiale verzekering"] = 0,
            ["Hospitalisatieverzekering"] = 0,
            ["Ongevallenverzekering"] = 0
        };

        var amountAtThirty = new List<decimal>();
        var playersWithData = 0;
        var stillAtHome = 0;

        foreach (var player in players)
        {
            var data = GetLatestDossierData(player);
            if (data == null)
            {
                continue;
            }

            playersWithData++;

            if (data.HousingCost > 0)
            {
                var houseId = memoryAccessService.GetHouseId(data.HousingCost);
                if (houseId == "stay_home")
                {
                    stillAtHome++;
                }
            }

            var mobilityLabel = GetMobilityLabel(player, data);
            mobilityCounts[mobilityLabel]++;

            if (data.TransportInsuranceCost.GetValueOrDefault() > 0) insuranceCounts["Autoverzekering"]++;
            if (data.FireInsuranceCost.GetValueOrDefault() > 0) insuranceCounts["Brandverzekering"]++;
            if (data.FamilyInsuranceCost.GetValueOrDefault() > 0) insuranceCounts["Familiale verzekering"]++;
            if (data.HospitalisationInsuranceCost.GetValueOrDefault() > 0) insuranceCounts["Hospitalisatieverzekering"]++;
            if (data.AccidentInsuranceCost.GetValueOrDefault() > 0) insuranceCounts["Ongevallenverzekering"]++;

            var amount = player.Dossier?.secondWorkphaseDossier.Total2
                         ?? player.Dossier?.firstWorkphaseDossier.Total1;
            if (amount.HasValue)
            {
                amountAtThirty.Add(amount.Value);
            }
        }

        response.PlayersWithSubmittedData = playersWithData;
        response.StillAtHomePercentage = Math.Round((decimal)stillAtHome / totalPlayers * 100m, 1);
        response.AverageAmountAtThirty = amountAtThirty.Count > 0
            ? Math.Round(amountAtThirty.Average(), 2)
            : 0m;
        response.MobilityBreakdown = ToBreakdownItems(mobilityCounts, totalPlayers);
        response.InsuranceBreakdown = ToBreakdownItems(insuranceCounts, totalPlayers);

        return response;
    }

    private static List<DashboardBreakdownItem> ToBreakdownItems(Dictionary<string, int> counts, int denominator)
    {
        return counts
            .Select(x => new DashboardBreakdownItem
            {
                Label = x.Key,
                Count = x.Value,
                Percentage = denominator > 0
                    ? Math.Round((decimal)x.Value / denominator * 100m, 1)
                    : 0m
            })
            .OrderByDescending(x => x.Count)
            .ToList();
    }

    private string GetMobilityLabel(Player player, DossierData data)
    {
        if (data.TransportPurchaseCost <= 0 && data.TransportMonthlyCost <= 0)
        {
            return "Geen wagen";
        }

        var adults = 1;
        var children = 0;

        if (player.Dossier != null)
        {
            children = player.Dossier.LivingSituation.Children;
            if (player.Dossier.LivingSituation.Partner.Wage > 0)
            {
                adults = 2;
            }
        }

        var (_, isSport, seats) = memoryAccessService.GetCarInfo(data.TransportPurchaseCost, adults + children);
        if (isSport) return "Sportwagen";
        if (seats >= 5) return "Gezinswagen";
        return "Kleine wagen";
    }

    private static DossierData? GetLatestDossierData(Player player)
    {
        if (player.Dossier == null)
        {
            return null;
        }

        var second = player.Dossier.secondWorkphaseDossier;
        if (HasMeaningfulData(second))
        {
            return second;
        }

        var first = player.Dossier.firstWorkphaseDossier;
        return HasMeaningfulData(first) ? first : null;
    }

    private static bool HasMeaningfulData(DossierData data)
    {
        return data.NetSalary > 0
            || data.HousingCost > 0
            || data.OtherLivingCost > 0
            || data.TransportPurchaseCost > 0
            || data.TransportMonthlyCost > 0
            || data.Total1.HasValue
            || data.Total2.HasValue;
    }

    public async Task CloseRoomAsync(string roomCode)
    {
        var room = await roomRepo.GetByRoomCodeAsync(roomCode);
        if (room == null) throw new ArgumentException("Room not found");
        await roomRepo.RemoveAsync(roomCode);
    }

    public Task<Dictionary<int, List<EventCard>>> GetEventCards()
    {
        var eventCards = memoryAccessService.GetAllEventCards();
        return Task.FromResult(BuildEventCardPackages(eventCards));
    }

    public async Task<Dictionary<int, List<EventCard>>> GetEventCardsAsync(string roomCode)
    {
        var room = await roomRepo.GetByRoomCodeAsync(roomCode);
        var eventCards = room?.Config.EventCards is { Count: > 0 }
            ? room.Config.EventCards
            : memoryAccessService.GetAllEventCards();

        return BuildEventCardPackages(eventCards);
    }

    private static Dictionary<int, List<EventCard>> BuildEventCardPackages(List<EventCard> eventCards)
    {
        Dictionary<int, List<string>> packages = new()
        {
            { 1, ["divorce", "promotion", "car_accident_parked"] },
            //{ 2, ["inheritance", "house_on_fire", "dismissal"] },
            //{ 3, ["financial_support", "car_accident_hail", "storm_damage_trampoline"] }, //TODO hail vervangen met illness work
            { 4, ["new_job", "depression", "leaking_roof"] },
           // { 5, ["holiday", "hospital_treatment", "car_accident_hail"] },
           // { 6, ["second_car", "housing_costs_1", "storm_damage_roof"] },
            { 7, ["car_accident_traffic_jam", "illness_dice", "housing_costs_2"] }
        };

        Dictionary<int, List<EventCard>> packagesInGroupsToReturn = new();
        var randomKeys = packages.Keys.OrderBy(x => Guid.NewGuid()).Take(3).ToList();

        foreach (var key in randomKeys)
        {
            var selectedPackageStrings = packages[key];
            var cardsForPackage = new List<EventCard>();

            foreach (var stringId in selectedPackageStrings)
            {
                var card = eventCards.FirstOrDefault(x => x.Id == stringId);

                if (card != null)
                {
                    cardsForPackage.Add(card);
                }
            }

            packagesInGroupsToReturn.Add(key, cardsForPackage);
        }

        return packagesInGroupsToReturn;
    }

    public async Task SaveEventCardsInput(string roomId, string playerGuid, EventCardSaveRequestContract request)
    {
        var room = await roomRepo.GetByRoomCodeAsync(roomId);
        if (room == null) throw new Exception("Room not found");

        var player = room.Tables
            .SelectMany(t => t.Players)
            .FirstOrDefault(p => p.PlayerId.ToString() == playerGuid);
        if (player == null) throw new Exception("Player not found");

        try
        {
            var choosenEventsAsModel = request.AsModel();
            player.Dossier.ChoosenEventCards = choosenEventsAsModel; 
            await roomRepo.UpdateAsync(room);
           
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
        
    }

    //Helper, we can extract this into a utils folder and inject via interface
    private string GenerateRoomCode()
    {
        return new Random().Next(100000, 999999).ToString();
    }

    //TODO Look at interface!!
    public async Task<Character?> GetPlayerCharacterAsync(string roomCode, string playerId)
    {
        var room = await roomRepo.GetByRoomCodeAsync(roomCode);
        if (room == null) return null;

        var player = room.Tables
            .SelectMany(t => t.Players)
            .FirstOrDefault(p => p.PlayerId.ToString() == playerId);

        if (player?.Character == null) return null;

        if (player.Character.ChosenJob == null)
        {
            player.Character.AssignRandomJob();

            await roomRepo.UpdateAsync(room);
        }

        return player.Character;
    }

    public async Task<string> CompleteStudentPhaseAsync(string roomCode, Guid playerId,
        CompleteStudentPhaseRequest request)
    {
        var room = await roomRepo.GetByRoomCodeAsync(roomCode);
        if (room == null) throw new ArgumentException("Room not found");

        var player = room.Tables
            .SelectMany(t => t.Players)
            .FirstOrDefault(p => p.PlayerId == playerId);

        if (player?.Character?.StudentPhase == null)
            throw new ArgumentException("Player or Character Data not found");

        int newlyAddedPoints = 0;
        foreach (var selection in request.Selections)
        {
            var existingOption = player.Character.StudentPhase.Options.FirstOrDefault(o => o.Id == selection.Key);
            if (existingOption != null)
            {
                newlyAddedPoints += (selection.Value - existingOption.FilledSlots);
            }
        }

        if (newlyAddedPoints > player.Character.AllocatablePoints)
        {
            throw new ArgumentException("Je hebt te veel punten proberen te verdelen!");
        }

        foreach (var selection in request.Selections)
        {
            var optionToUpdate = player.Character.StudentPhase.Options.FirstOrDefault(o => o.Id == selection.Key);

            if (optionToUpdate != null)
            {
                if (selection.Value > optionToUpdate.MaxSlots)
                {
                    throw new ArgumentException($"Cheat gedetecteerd: Te veel slots voor {optionToUpdate.TitleKey}");
                }

                optionToUpdate.FilledSlots = selection.Value;
            }
        }

        player.CurrentPhase = "first-work-phase";
        await roomRepo.UpdateAsync(room);

        return player.CurrentPhase;
    }

    public async Task<string> CompleteFirstWorkPhaseAsync(string roomCode, Guid playerId)
    {
        var room = await roomRepo.GetByRoomCodeAsync(roomCode);
        if (room == null) throw new ArgumentException("Room not found");

        var player = room.Tables
            .SelectMany(t => t.Players)
            .FirstOrDefault(p => p.PlayerId == playerId);

        if (player == null) throw new ArgumentException("Player not found");

        player.CurrentPhase = "second-work-phase";
        await roomRepo.UpdateAsync(room);

        return player.CurrentPhase;
    }
    

    public async Task<bool> CheckPhaseInputsMonthlyAsync(string roomCode, Guid playerId, DossierCheckRequest request)
    {
        var (player, dossierData) = await PreparePhaseCheckAsync(roomCode, playerId, request);
        return player.CheckMontlhy(dossierData);
    }

    public async Task<bool> CheckPhaseInputsCalcsAsync(string roomCode, Guid playerId, DossierCheckRequest request)
    {
        var (player, dossierData) = await PreparePhaseCheckAsync(roomCode, playerId, request);
        var result = player.CheckCalculations(dossierData, investmentCalculator);
        if (result && player.DossierState is FirstWorkphaseState) player.DossierState.NextPhase(player);
        return result;
    }

    private async Task<(Player Player, DossierData Data)> PreparePhaseCheckAsync(
        string roomCode,
        Guid playerId,
        DossierCheckRequest request)
    {
        var room = await roomRepo.GetByRoomCodeAsync(roomCode)
            ?? throw new ArgumentException("Room not found");

        var player = FindPlayerInRoom(room, playerId)
            ?? throw new ArgumentException("Player not found");

        if (player.DossierState is not SecondWorkphaseState)
            player.DossierState = new FirstWorkphaseState(player.Dossier, memoryAccessService, room.Config);

        var dossierData = player.DossierState is SecondWorkphaseState
            ? request.AsModelPhase2()
            : request.AsModelPhase1();

        return (player, dossierData);
    }

    private static Player? FindPlayerInRoom(GameRoom room, Guid playerId) =>
        room.Tables.SelectMany(t => t.Players).FirstOrDefault(p => p.PlayerId == playerId);

    public async Task<(InvestmentProfile Profile, InvestmentData InvestmentData)?> GetPlayerInvestmentContextAsync(
        string roomCode,
        Guid playerId)
    {
        var room = await roomRepo.GetByRoomCodeAsync(roomCode);
        var player = room == null ? null : FindPlayerInRoom(room, playerId);
        return player == null ? null : (player.InvestmentProfile, room!.Config.InvestmentData);
    }

    public async Task<(RoomGameConfig Config, bool IsActive)?> GetRoomConfigAsync(string roomCode)
    {
        var room = await roomRepo.GetByRoomCodeAsync(roomCode);
        return room == null ? null : (room.Config, room.IsActive);
    }

    public Task<RoomConfigUpdateResult> UpdateRoomConfigAsync(string roomCode, RoomGameConfig updatedConfig) =>
        TryApplyRoomConfigAsync(roomCode, () => updatedConfig);

    public Task<RoomConfigUpdateResult> ResetRoomConfigAsync(string roomCode) =>
        TryApplyRoomConfigAsync(roomCode, () => memoryAccessService.CreateRoomConfigSnapshot() ?? new RoomGameConfig());

    private async Task<RoomConfigUpdateResult> TryApplyRoomConfigAsync(
        string roomCode,
        Func<RoomGameConfig> configFactory)
    {
        var room = await roomRepo.GetByRoomCodeAsync(roomCode);
        if (room == null) return new RoomConfigUpdateResult(RoomConfigUpdateStatus.NotFound);

        if (!room.TryUpdateConfig(configFactory()))
            return new RoomConfigUpdateResult(RoomConfigUpdateStatus.GameAlreadyStarted);

        await roomRepo.UpdateAsync(room);
        return new RoomConfigUpdateResult(RoomConfigUpdateStatus.Success, room.Config);
    }

    public async Task<AddTableResponse> AddTableAsync(string roomCode)
{
    var room = await roomRepo.GetByRoomCodeAsync(roomCode);
    if (room == null)
    {
        throw new ArgumentException("Room not found");
    }

    var newTable = room.AddTable();

    // Indien de kamer al gestart is, worden ook de beschikbare karakters aan de tafel gekoppeld
    if (room.IsActive)
    {
        var characters = jsonSerializer.getCharacters();
        newTable.Characters = characters;
    }

    await roomRepo.UpdateAsync(room);

    return new AddTableResponse
    {
        RoomCode = room.RoomCode,
        TableNumber = newTable.TableNumber,
        TotalTables = room.Tables.Count
    };
}
}