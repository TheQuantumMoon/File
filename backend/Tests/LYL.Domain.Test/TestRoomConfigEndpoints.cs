using LYL.Api.Contracts.Config;
using LYL.Api.Contracts.Game;
using LYL.Api.Controllers;
using LYL.Api.Hubs;
using LYL.Domain.Model.JsonModel.Event;
using LYL.Domain.Services;
using LYL.Domain.Services.Interfaces;
using LYL.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Moq;

namespace LYL.Domain.Test;

public class TestRoomConfigEndpoints
{
    private static (GameController Controller, GameSessionService Service, GameRoomRepository RoomRepo, InMemoryDataRepository DataRepo) CreateFixture()
    {
        var dataRepo = TestRoomGameConfigIsolation.CreateSeededRepository();
        var memoryAccess = new InMemoryAccessService(dataRepo);
        var roomRepo = new GameRoomRepository();
        var supervisorRepo = new SupervisorRepository();
        var jsonSerializerMock = new Mock<IJsonSerializerService>();
        var investmentService = new InvestmentReturnsService(memoryAccess);
        var hubContextMock = new Mock<IHubContext<GameHub>>();

        var service = new GameSessionService(
            roomRepo,
            supervisorRepo,
            jsonSerializerMock.Object,
            memoryAccess,
            investmentService);

        var controller = new GameController(service, hubContextMock.Object, investmentService);
        return (controller, service, roomRepo, dataRepo);
    }

    [Fact]
    public async Task GetRoomConfig_Returns200WithFullConfig_WhenRoomExists()
    {
        var (controller, service, _, _) = CreateFixture();
        var created = await service.CreateRoomAsync(new CreateRoomRequest { SupervisorId = Guid.NewGuid() });

        var actionResult = await controller.GetRoomConfig(created.RoomCode);

        var ok = Assert.IsType<OkObjectResult>(actionResult.Result);
        var dto = Assert.IsType<RoomConfigDto>(ok.Value);
        Assert.False(dto.IsLocked);
        Assert.Single(dto.Characters);
        Assert.Equal("char1", dto.Characters[0].CharacterId);
        Assert.Equal(1800, dto.Characters[0].Jobs[0].NetStart);
        Assert.Equal(0.02m, dto.Investments.Config.InflationRate);
        Assert.Equal(900m, dto.DossierData.Housing.Rent.Options[0].Monthly);
        Assert.Null(dto.DossierData.LivingCosts.Options.First(o => o.Id == "stay_home").OneChild);
        Assert.Equal(1400m, dto.DossierData.LivingCosts.Options.First(o => o.Id == "other_single").OneChild);
        Assert.Equal("EUR", dto.Currency?.Code);
        Assert.Equal("€", dto.Currency?.Symbol);
        Assert.Equal(1.0m, dto.Currency?.ExchangeRate);
    }

    [Fact]
    public async Task GetRoomConfig_Returns404_WhenRoomDoesNotExist()
    {
        var (controller, _, _, _) = CreateFixture();

        var actionResult = await controller.GetRoomConfig("999999");

        Assert.IsType<NotFoundObjectResult>(actionResult.Result);
    }

    [Fact]
    public async Task UpdateRoomConfig_BeforeStart_Returns200AndPersistsChangesWithoutAffectingGlobalRepo()
    {
        var (controller, service, roomRepo, dataRepo) = CreateFixture();
        var created = await service.CreateRoomAsync(new CreateRoomRequest { SupervisorId = Guid.NewGuid() });

        var getResult = await controller.GetRoomConfig(created.RoomCode);
        var dto = Assert.IsType<RoomConfigDto>(Assert.IsType<OkObjectResult>(getResult.Result).Value);

        var divorceDto = dto.EventCards.First(c => c.Id == "divorce");
        dto.Characters[0].Name = "Aangepaste Naam";
        dto.Characters[0].Jobs[0].NetStart = 2350;
        dto.Characters[0].Jobs[0].NetGrowth = 3400;
        dto.Investments.Config.InflationRate = 0.045m;
        dto.Investments.Config.SavingsRate = 0.025m;
        dto.Investments.Config.TimeHorizonYears = 15;
        dto.Investments.Profiles.First(p => p.Id == "neutral").Rate = 0.09m;
        dto.DossierData.Housing.Rent.Options[0].Monthly = 1150m;
        divorceDto.Title = "Aangepaste Scheiding Titel";
        dto.Currency = new CurrencyConfigDto { Code = "USD", Symbol = "$", ExchangeRate = 1.1m };

        var putResult = await controller.UpdateRoomConfig(created.RoomCode, dto);

        var ok = Assert.IsType<OkObjectResult>(putResult.Result);
        var updated = Assert.IsType<RoomConfigDto>(ok.Value);
        Assert.Equal("Aangepaste Naam", updated.Characters[0].Name);
        Assert.Equal(2350, updated.Characters[0].Jobs[0].NetStart);
        Assert.Equal(0.045m, updated.Investments.Config.InflationRate);
        Assert.Equal(1150m, updated.DossierData.Housing.Rent.Options[0].Monthly);
        Assert.Equal("Aangepaste Scheiding Titel", updated.EventCards.First(c => c.Id == "divorce").Title);
        Assert.Equal("USD", updated.Currency?.Code);

        var room = await roomRepo.GetByRoomCodeAsync(created.RoomCode);
        Assert.NotNull(room);
        Assert.Equal(2350, room.Config.Characters[0].Career.AvailableJobs[0].StartNet);
        Assert.Equal(1150m, room.Config.DossierData.Housing.Rent.HousingOptions[0].Monthly);

        Assert.Equal(1800, dataRepo.Characters[0].Career.AvailableJobs[0].StartNet);
        Assert.Equal(0.02m, dataRepo.InvestmentData.Config.InflationRate);
        Assert.Equal(900m, dataRepo.MemoryData.Housing.Rent.HousingOptions[0].Monthly);

        var player = await service.JoinTableAsync(new JoinTableRequest
        {
            RoomCode = created.RoomCode,
            TableNumber = 1,
            NickName = "Speler1"
        });
        var cardsResult = await controller.GetEventCards(created.RoomCode, player.PlayerId.ToString());
        var cardsOk = Assert.IsType<OkObjectResult>(cardsResult);
        var packages = Assert.IsType<Dictionary<int, List<EventCard>>>(cardsOk.Value);
        var divorceCard = packages.Values.SelectMany(x => x).FirstOrDefault(c => c.Id == "divorce");
        Assert.NotNull(divorceCard);
        Assert.Equal("Aangepaste Scheiding Titel", divorceCard.TitleKey);
    }

    [Fact]
    public async Task UpdateRoomConfig_WithInvalidValues_Returns400AndLeavesOriginalConfigUnchanged()
    {
        var (controller, service, roomRepo, _) = CreateFixture();
        var created = await service.CreateRoomAsync(new CreateRoomRequest { SupervisorId = Guid.NewGuid() });

        var getResult = await controller.GetRoomConfig(created.RoomCode);
        var dto = Assert.IsType<RoomConfigDto>(Assert.IsType<OkObjectResult>(getResult.Result).Value);

        dto.Characters[0].Name = "   ";
        dto.Characters[0].Jobs[0].NetStart = -500;
        dto.DossierData.Housing.Rent.Options[0].Monthly = -100m;
        dto.Investments.Config.InflationRate = 2.5m;
        dto.Investments.Config.SavingsRate = -0.8m;
        dto.EventCards[0].Title = "";

        var putResult = await controller.UpdateRoomConfig(created.RoomCode, dto);

        var badRequest = Assert.IsType<BadRequestObjectResult>(putResult.Result);
        var problemDetails = Assert.IsType<ValidationProblemDetails>(badRequest.Value);
        Assert.True(problemDetails.Errors.ContainsKey("characters[0].name"));
        Assert.True(problemDetails.Errors.ContainsKey("characters[0].jobs[0].netStart"));
        Assert.True(problemDetails.Errors.ContainsKey("dossierData.housing.rent.options[0].monthly"));
        Assert.True(problemDetails.Errors.ContainsKey("investments.config.inflationRate"));
        Assert.True(problemDetails.Errors.ContainsKey("investments.config.savingsRate"));
        Assert.True(problemDetails.Errors.ContainsKey("eventCards[0].title"));

        var room = await roomRepo.GetByRoomCodeAsync(created.RoomCode);
        Assert.NotNull(room);
        Assert.Equal("characters.char1.name", room.Config.Characters[0].Profile.Name);
        Assert.Equal(1800, room.Config.Characters[0].Career.AvailableJobs[0].StartNet);
        Assert.Equal(900m, room.Config.DossierData.Housing.Rent.HousingOptions[0].Monthly);
        Assert.Equal(0.02m, room.Config.InvestmentData.Config.InflationRate);
    }

    [Fact]
    public async Task UpdateRoomConfig_AfterGameStarted_Returns409ConflictAndBlocksMutation()
    {
        var (controller, service, roomRepo, _) = CreateFixture();
        var created = await service.CreateRoomAsync(new CreateRoomRequest { SupervisorId = Guid.NewGuid() });

        var getResult = await controller.GetRoomConfig(created.RoomCode);
        var dto = Assert.IsType<RoomConfigDto>(Assert.IsType<OkObjectResult>(getResult.Result).Value);

        await service.SetRoomActiveAsync(created.RoomCode, true);

        dto.Characters[0].Jobs[0].NetStart = 4000;

        var putResult = await controller.UpdateRoomConfig(created.RoomCode, dto);

        Assert.IsType<ConflictObjectResult>(putResult.Result);

        var room = await roomRepo.GetByRoomCodeAsync(created.RoomCode);
        Assert.NotNull(room);
        Assert.Equal(1800, room.Config.Characters[0].Career.AvailableJobs[0].StartNet);
    }

    [Fact]
    public async Task UpdateRoomConfig_Returns404_WhenRoomDoesNotExist()
    {
        var (controller, _, _, _) = CreateFixture();

        var putResult = await controller.UpdateRoomConfig("000000", new RoomConfigDto());

        Assert.IsType<NotFoundObjectResult>(putResult.Result);
    }

    [Fact]
    public async Task ResetRoomConfig_RestoresDefaultsBeforeStart_AndBlocksAfterStart()
    {
        var (controller, service, _, _) = CreateFixture();
        var created = await service.CreateRoomAsync(new CreateRoomRequest { SupervisorId = Guid.NewGuid() });

        var dto = Assert.IsType<RoomConfigDto>(
            Assert.IsType<OkObjectResult>((await controller.GetRoomConfig(created.RoomCode)).Result).Value);

        dto.Characters[0].Jobs[0].NetStart = 3333;
        dto.Investments.Config.InflationRate = 0.09m;
        await controller.UpdateRoomConfig(created.RoomCode, dto);

        var resetResult = await controller.ResetRoomConfig(created.RoomCode);
        var resetOk = Assert.IsType<OkObjectResult>(resetResult.Result);
        var resetDto = Assert.IsType<RoomConfigDto>(resetOk.Value);
        Assert.Equal(1800, resetDto.Characters[0].Jobs[0].NetStart);
        Assert.Equal(0.02m, resetDto.Investments.Config.InflationRate);

        await service.SetRoomActiveAsync(created.RoomCode, true);
        var blockedReset = await controller.ResetRoomConfig(created.RoomCode);
        Assert.IsType<ConflictObjectResult>(blockedReset.Result);
    }
}
