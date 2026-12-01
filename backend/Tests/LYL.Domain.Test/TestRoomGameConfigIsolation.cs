using System.Text.Json;
using LYL.Api.Contracts.Game;
using LYL.Api.Contracts.SecondWorkPhase;
using LYL.Api.Controllers;
using LYL.Api.Hubs;
using LYL.Domain.Model;
using LYL.Domain.Model.Dossiers;
using LYL.Domain.Model.Interfaces;
using LYL.Domain.Model.JsonModel;
using LYL.Domain.Model.JsonModel.Event;
using LYL.Domain.Model.States;
using LYL.Domain.Services;
using LYL.Domain.Services.Interfaces;
using LYL.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Moq;

namespace LYL.Domain.Test;

public class TestRoomGameConfigIsolation
{
    private const string SampleCharactersJson = """
    [
      {
        "profile": {
          "id": "char1",
          "nameKey": "characters.char1.name",
          "age": 20,
          "educationKey": "characters.char1.education",
          "interestsKey": "characters.char1.interests",
          "infoKey": "characters.char1.info",
          "experienceKey": "characters.char1.experience",
          "parentalSupportKey": "/",
          "experienceInMonths": 84
        },
        "studentPhase": {
          "allocatablePoints": 3,
          "categories": [
            { "id": "education", "titleKey": "edu", "descriptionKey": "edu_desc", "preFilledSlots": 0, "maxSlots": 3 },
            { "id": "job_save", "titleKey": "save", "descriptionKey": "save_desc", "preFilledSlots": 1, "maxSlots": 3 }
          ]
        },
        "career": {
          "perksKey": "perks",
          "jobs": [
            { "titleKey": "job1", "startNet": 1800, "startBrut": 2400, "avgBrut": 4200, "avgNet": 2700, "pension": 2000, "hasBenefits": false },
            { "titleKey": "job2", "startNet": 1900, "startBrut": 2600, "avgBrut": 4400, "avgNet": 2800, "pension": 2100, "hasBenefits": true }
          ]
        }
      }
    ]
    """;

    private const string SampleDossierJson = """
    {
      "housing": {
        "buy": {
          "options": [
            { "id": "buy_apt_city", "nameKey": "buy_apt", "spaceKey": "s", "space": 3, "mobilityKey": "m", "needsCar": false, "price": 250000, "maxLoan": 200000, "oneTimeCosts": 17000, "startBudget": 67000, "monthlyLoan": 1000 }
          ]
        },
        "rent": {
          "options": [
            { "id": "rent_apt_city", "nameKey": "rent_apt", "spaceKey": "s", "space": 5, "mobilityKey": "m", "needsCar": false, "monthly": 900 }
          ],
          "social_housing_conditions": { "childDeduction": 200, "maxIncome": 1600, "exampleIncome": 2000, "exampleChildren": 3 }
        }
      },
      "living_costs": {
        "options": [
          { "id": "stay_home", "nameKey": "stay_home", "no_children": 500, "one_child": "/", "two_children": "/", "three_children": "/" },
          { "id": "other_single", "nameKey": "single", "no_children": 900, "one_child": 1400, "two_children": 1900, "three_children": 2500 },
          { "id": "other_partner", "nameKey": "partner", "no_children": 1300, "one_child": 1800, "two_children": 2400, "three_children": 2900 }
        ]
      },
      "mobility": {
        "transport": {
          "options": [
            { "id": "bike", "nameKey": "bike", "infoKey": "i", "purchasePrice": 3000, "monthlyPurchase": 25, "monthlyCost": 20, "space": 1 },
            { "id": "small_car", "nameKey": "car", "infoKey": "i", "purchasePrice": 18000, "monthlyPurchase": 150, "monthlyCost": 150, "space": 4 }
          ]
        },
        "auto_insurance": {
          "options": [
            { "id": "ba_mandatory", "nameKey": "ba", "descKey": "d", "coverageKey": "c", "franchise": 250, "yearlyCost": 300, "monthlyCost": 25, "monthlyCostSports": 50 }
          ]
        }
      },
      "general_insurance": {
        "options": [
          { "id": "fire", "nameKey": "fire", "infoKey": "i", "costsKey": "c", "franchise": 450, "costs": { "rent_apt_city": 10.0 } },
          { "id": "family", "nameKey": "fam", "infoKey": "i", "costsKey": "c", "franchise": 250, "costs": { "standard": 10.0 } },
          { "id": "hospitalization", "nameKey": "hosp", "infoKey": "i", "costsKey": "c", "franchise": 75, "costs": { "adult": 10.0, "child": 5.0 } },
          { "id": "accident", "nameKey": "acc", "infoKey": "i", "costsKey": "c", "franchise": 50, "costs": { "perPerson": 7.0 } }
        ]
      },
      "savings": {
        "options": [
          { "id": "savings", "nameKey": "sav", "amountKey": "a", "returnKey": "r", "infoKey": "i" }
        ]
      }
    }
    """;

    private const string SamplePartnersJson = """
    {
      "partners": [
        { "id": "partner1", "wage": 0, "savings": 0, "wageKey": "", "savingsKey": "" },
        { "id": "partner2", "wage": 2000, "savings": 40000, "wageKey": "", "savingsKey": "" }
      ]
    }
    """;

    private const string SampleEventsJson = """
    [
      {
        "id": "second_car",
        "type": "Fixed",
        "titleKey": "t",
        "descriptionKey": "d",
        "options": [
          { "conditionId": "default", "labelKey": "l", "valueKey": "v", "amount": -15000 }
        ]
      },
      {
        "id": "divorce",
        "type": "Fixed",
        "titleKey": "events.divorce.title",
        "descriptionKey": "events.divorce.description",
        "options": [
          { "conditionId": "has_partner", "labelKey": "l", "valueKey": "v", "amount": 0 }
        ]
      }
    ]
    """;

    private const string SampleInvestmentJson = """
    {
      "config": {
        "timeHorizonYears": 20,
        "inflationRate": 0.02,
        "savingsRate": 0.01
      },
      "profiles": [
        { "id": "conservative", "nameKey": "c", "rate": 0.05, "marketModifiers": { "bull": 0.15, "bear": -0.15 } },
        { "id": "neutral",      "nameKey": "n", "rate": 0.06, "marketModifiers": { "bull": 0.20, "bear": -0.20 } },
        { "id": "dynamic",      "nameKey": "d", "rate": 0.07, "marketModifiers": { "bull": 0.25, "bear": -0.25 } }
      ],
      "principalAmounts": [10000, 50000]
    }
    """;

    internal static InMemoryDataRepository CreateSeededRepository()
    {
        var repo = new InMemoryDataRepository();
        using var charsDoc = JsonDocument.Parse(SampleCharactersJson);
        using var dossierDoc = JsonDocument.Parse(SampleDossierJson);
        using var partnersDoc = JsonDocument.Parse(SamplePartnersJson);
        using var eventsDoc = JsonDocument.Parse(SampleEventsJson);
        using var investDoc = JsonDocument.Parse(SampleInvestmentJson);

        repo.FillInMemoryData(new Dictionary<string, JsonDocument>
        {
            ["characterData.json"] = charsDoc,
            ["dossierData.json"] = dossierDoc,
            ["partner.json"] = partnersDoc,
            ["eventData.json"] = eventsDoc,
            ["investmentdata.json"] = investDoc
        });

        return repo;
    }

    [Fact]
    public void CurrencyConfig_HasExpectedEuroDefaults_AndClonesIndependently()
    {
        var original = new CurrencyConfig();
        Assert.Equal("EUR", original.Code);
        Assert.Equal("€", original.Symbol);
        Assert.Equal(1.0m, original.ExchangeRate);

        var copy = original.Clone();
        copy.Code = "USD";
        copy.Symbol = "$";
        copy.ExchangeRate = 1.12m;

        Assert.Equal("EUR", original.Code);
        Assert.Equal("€", original.Symbol);
        Assert.Equal(1.0m, original.ExchangeRate);
    }

    [Fact]
    public async Task ModifyingRoomAConfig_DoesNotAffectRoomBOrGlobalInMemoryDataRepository()
    {
        var dataRepo = CreateSeededRepository();
        var memoryAccess = new InMemoryAccessService(dataRepo);
        var roomRepo = new GameRoomRepository();
        var supervisorRepo = new SupervisorRepository();
        var jsonSerializerMock = new Mock<IJsonSerializerService>();
        var investmentService = new InvestmentReturnsService(memoryAccess);

        var service = new GameSessionService(
            roomRepo,
            supervisorRepo,
            jsonSerializerMock.Object,
            memoryAccess,
            investmentService);

        var supervisorId = Guid.NewGuid();
        var roomAResp = await service.CreateRoomAsync(new CreateRoomRequest { SupervisorId = supervisorId });
        var roomBResp = await service.CreateRoomAsync(new CreateRoomRequest { SupervisorId = supervisorId });

        var roomA = await roomRepo.GetByRoomCodeAsync(roomAResp.RoomCode);
        var roomB = await roomRepo.GetByRoomCodeAsync(roomBResp.RoomCode);

        Assert.NotNull(roomA);
        Assert.NotNull(roomB);

        // Mutate Room A's config across wages, inflation, rates, dossier, partners, events, and currency
        roomA.Config.Characters[0].Career.AvailableJobs[0].StartNet = 9999;
        roomA.Config.Characters[0].Career.AvailableJobs[0].AvgNet = 12345;
        roomA.Config.Characters[0].StudentPhase.Options[0].FilledSlots = 3;
        roomA.Config.InvestmentData.Config.InflationRate = 0.08m;
        roomA.Config.InvestmentData.Config.SavingsRate = 0.05m;
        roomA.Config.InvestmentData.Config.TimeHorizonYears = 12;
        roomA.Config.InvestmentData.Profiles.First(p => p.Id == "neutral").Rate = 0.14m;
        roomA.Config.InvestmentData.PrincipalAmounts.Add(999999m);
        roomA.Config.DossierData.Housing.Rent.HousingOptions[0].Monthly = 2500m;
        roomA.Config.Partners[1].Wage = 7500m;
        roomA.Config.EventCards[0].Options[0].Amount = -99999m;
        roomA.Config.Currency.Code = "GBP";
        roomA.Config.Currency.Symbol = "£";
        roomA.Config.Currency.ExchangeRate = 0.85m;

        // Room B must remain completely isolated with original defaults
        Assert.Equal(1800, roomB.Config.Characters[0].Career.AvailableJobs[0].StartNet);
        Assert.Equal(2700, roomB.Config.Characters[0].Career.AvailableJobs[0].AvgNet);
        Assert.Equal(0, roomB.Config.Characters[0].StudentPhase.Options[0].FilledSlots);
        Assert.Equal(0.02m, roomB.Config.InvestmentData.Config.InflationRate);
        Assert.Equal(0.01m, roomB.Config.InvestmentData.Config.SavingsRate);
        Assert.Equal(20, roomB.Config.InvestmentData.Config.TimeHorizonYears);
        Assert.Equal(0.06m, roomB.Config.InvestmentData.Profiles.First(p => p.Id == "neutral").Rate);
        Assert.DoesNotContain(999999m, roomB.Config.InvestmentData.PrincipalAmounts);
        Assert.Equal(900m, roomB.Config.DossierData.Housing.Rent.HousingOptions[0].Monthly);
        Assert.Equal(2000m, roomB.Config.Partners[1].Wage);
        Assert.Equal(-15000m, roomB.Config.EventCards[0].Options[0].Amount);
        Assert.Equal("EUR", roomB.Config.Currency.Code);

        // Global InMemoryDataRepository must also remain completely untouched
        Assert.Equal(1800, dataRepo.Characters[0].Career.AvailableJobs[0].StartNet);
        Assert.Equal(2700, dataRepo.Characters[0].Career.AvailableJobs[0].AvgNet);
        Assert.Equal(0, dataRepo.Characters[0].StudentPhase.Options[0].FilledSlots);
        Assert.Equal(0.02m, dataRepo.InvestmentData.Config.InflationRate);
        Assert.Equal(0.01m, dataRepo.InvestmentData.Config.SavingsRate);
        Assert.Equal(20, dataRepo.InvestmentData.Config.TimeHorizonYears);
        Assert.Equal(0.06m, dataRepo.InvestmentData.Profiles.First(p => p.Id == "neutral").Rate);
        Assert.DoesNotContain(999999m, dataRepo.InvestmentData.PrincipalAmounts);
        Assert.Equal(900m, dataRepo.MemoryData.Housing.Rent.HousingOptions[0].Monthly);
        Assert.Equal(2000m, dataRepo.Partners[1].Wage);
        Assert.Equal(-15000m, dataRepo.EventCards[0].Options[0].Amount);
    }

    [Fact]
    public async Task SetRoomActiveAsync_AssignsIsolatedCharacterDeepCopiesPerTableAndPlayer()
    {
        var dataRepo = CreateSeededRepository();
        var memoryAccess = new InMemoryAccessService(dataRepo);
        var roomRepo = new GameRoomRepository();
        var supervisorRepo = new SupervisorRepository();
        var jsonSerializerMock = new Mock<IJsonSerializerService>();
        var investmentService = new InvestmentReturnsService(memoryAccess);

        var service = new GameSessionService(
            roomRepo,
            supervisorRepo,
            jsonSerializerMock.Object,
            memoryAccess,
            investmentService);

        var roomResp = await service.CreateRoomAsync(new CreateRoomRequest { SupervisorId = Guid.NewGuid() });
        var p1 = await service.JoinTableAsync(new JoinTableRequest { RoomCode = roomResp.RoomCode, TableNumber = 1, NickName = "Alice" });
        var p2 = await service.JoinTableAsync(new JoinTableRequest { RoomCode = roomResp.RoomCode, TableNumber = 2, NickName = "Bob" });

        await service.SetRoomActiveAsync(roomResp.RoomCode, true);

        var char1 = await service.GetPlayerCharacterAsync(roomResp.RoomCode, p1.PlayerId.ToString());
        var char2 = await service.GetPlayerCharacterAsync(roomResp.RoomCode, p2.PlayerId.ToString());

        Assert.NotNull(char1);
        Assert.NotNull(char2);
        Assert.NotSame(char1, char2);
        Assert.NotSame(char1.StudentPhase, char2.StudentPhase);
        Assert.NotSame(char1.StudentPhase.Options[0], char2.StudentPhase.Options[0]);
        Assert.NotSame(char1.Career, char2.Career);

        // Mutate Alice's student phase and job wages
        char1.StudentPhase.Options[0].FilledSlots = 3;
        char1.Career.AvailableJobs[0].StartNet = 5555;

        // Bob's character and global repository must not be affected
        Assert.Equal(0, char2.StudentPhase.Options[0].FilledSlots);
        Assert.Equal(1800, char2.Career.AvailableJobs[0].StartNet);
        Assert.Equal(0, dataRepo.Characters[0].StudentPhase.Options[0].FilledSlots);
        Assert.Equal(1800, dataRepo.Characters[0].Career.AvailableJobs[0].StartNet);
    }

    [Fact]
    public void CharacterAssignRandomJob_WorksWithNonThreeJobCount()
    {
        var singleJobCharacter = CreateSeededRepository().Characters[0].Clone();
        singleJobCharacter.Career.AvailableJobs = [singleJobCharacter.Career.AvailableJobs[0]];

        singleJobCharacter.AssignRandomJob();

        Assert.NotNull(singleJobCharacter.ChosenJob);
        Assert.Equal("job1", singleJobCharacter.ChosenJob.JobNameKey);
    }

    [Fact]
    public void SecondWorkphaseState_UsesCustomRoomGameConfigRatesAndInflation()
    {
        var dataRepo = CreateSeededRepository();
        var memoryAccess = new InMemoryAccessService(dataRepo);
        var calculator = new InvestmentReturnsService(memoryAccess);

        // Custom room config with non-default horizon, savings rate, inflation rate, and profile rates
        var customRoomConfig = dataRepo.CreateRoomConfigSnapshot();
        customRoomConfig.InvestmentData.Config.TimeHorizonYears = 10;
        customRoomConfig.InvestmentData.Config.SavingsRate = 0.04m;
        customRoomConfig.InvestmentData.Config.InflationRate = 0.05m;
        customRoomConfig.InvestmentData.Profiles.First(p => p.Id == "dynamic").Rate = 0.12m;

        var character = customRoomConfig.Characters[0].Clone();
        character.ChosenJob = character.Career.AvailableJobs[0]; // AvgNet = 2700

        var soloPartner = new Partner { Id = "partner1", Wage = 0m, Savings = 0m };
        var livingSituation = new LivingSituation([soloPartner]) { Children = 0, Partner = soloPartner };
        var dossier = new Dossier(character, livingSituation);
        dossier.firstWorkphaseDossier.Total1 = 50000m;
        dossier.ChoosenEventCards = new SavedEventCards
        {
            Choices = [new EventCardChoices { CardId = "second_car", ConditionId = "default" }]
        };

        var player = new Player
        {
            PlayerId = Guid.NewGuid(),
            Nickname = "Tester",
            Character = character,
            Dossier = dossier,
            InvestmentProfile = InvestmentProfile.Dynamic
        };

        var state = new SecondWorkphaseState(dossier, memoryAccess, customRoomConfig);
        player.DossierState = state;

        // Monthly budget: 2700 - 900 (rent_apt_city) - 900 (other_single, 0 children) - 25 (bike purchase) - 20 (bike cost) = 855
        const decimal remainingMonthly = 855m;
        const decimal total1Carry = 50000m;
        const decimal total2 = 50000m;
        const decimal total3 = 25000m; // total2 / 2
        const decimal savingsAccount = 10000m;
        const decimal investment = 15000m;
        const decimal event1Impact = -15000m;
        const decimal total4 = total3 + (remainingMonthly * 240m) + event1Impact;

        // Calculate expected values using the CUSTOM RoomGameConfig rates (10y, 4% savings, 12% dynamic, 5% inflation)
        var customReturnSavings = Math.Round(calculator.CalculateReturn(savingsAccount, 0.04m, 10), 2, MidpointRounding.AwayFromZero);
        var customReturnInvestment = Math.Round(calculator.CalculateReturn(investment, 0.12m, 10), 2, MidpointRounding.AwayFromZero);
        var customInflationImpact = Math.Round(Math.Abs(calculator.CalculateInflationImpact(total3, 0.05m, 10)), 2, MidpointRounding.AwayFromZero);
        var customTotal5 = total4 + customReturnSavings + customReturnInvestment - customInflationImpact;

        var validCustomData = new DossierData
        {
            NetSalary = 2700m,
            NetSalaryPartner = 0m,
            HousingCost = 900m,
            OtherLivingCost = 900m,
            TransportPurchaseCost = 25m,
            TransportMonthlyCost = 20m,
            RemainingBudget = remainingMonthly,
            Total1Carry = total1Carry,
            PartnerSavings = 0m,
            Total2 = total2,
            HousingPurchaseCost = 0m,
            Total3 = total3,
            SavingsAccount = savingsAccount,
            Investment = investment,
            Event1Impact = event1Impact,
            Total4 = total4,
            ReturnSavings = customReturnSavings,
            ReturnInvestment = customReturnInvestment,
            InflationImpact = customInflationImpact,
            Total5 = customTotal5
        };

        // Must succeed with custom RoomGameConfig rates
        Assert.True(state.CheckCalculationPhase(validCustomData, player, calculator));

        // Now calculate with the OLD hardcoded defaults (20y, 1% savings, 6% neutral, 2% inflation)
        var legacyReturnSavings = Math.Round(calculator.CalculateReturn(savingsAccount, 0.01m, 20), 2, MidpointRounding.AwayFromZero);
        var legacyReturnInvestment = Math.Round(calculator.CalculateReturn(investment, 0.06m, 20), 2, MidpointRounding.AwayFromZero);
        var legacyInflationImpact = Math.Round(Math.Abs(calculator.CalculateInflationImpact(total3, 0.02m, 20)), 2, MidpointRounding.AwayFromZero);

        var legacyHardcodedData = new DossierData
        {
            NetSalary = 2700m,
            NetSalaryPartner = 0m,
            HousingCost = 900m,
            OtherLivingCost = 900m,
            TransportPurchaseCost = 25m,
            TransportMonthlyCost = 20m,
            RemainingBudget = remainingMonthly,
            Total1Carry = total1Carry,
            PartnerSavings = 0m,
            Total2 = total2,
            HousingPurchaseCost = 0m,
            Total3 = total3,
            SavingsAccount = savingsAccount,
            Investment = investment,
            Event1Impact = event1Impact,
            Total4 = total4,
            ReturnSavings = legacyReturnSavings,
            ReturnInvestment = legacyReturnInvestment,
            InflationImpact = legacyInflationImpact,
            Total5 = total4 + legacyReturnSavings + legacyReturnInvestment - legacyInflationImpact
        };

        // Must fail when legacy hardcoded rates are submitted against custom room config
        Assert.False(state.CheckCalculationPhase(legacyHardcodedData, player, calculator));
    }

    [Fact]
    public async Task GameController_GetInvestmentTable_UsesPlayerProfileAndRoomInvestmentData()
    {
        var dataRepo = CreateSeededRepository();
        var memoryAccess = new InMemoryAccessService(dataRepo);
        var roomRepo = new GameRoomRepository();
        var supervisorRepo = new SupervisorRepository();
        var jsonSerializerMock = new Mock<IJsonSerializerService>();
        var investmentService = new InvestmentReturnsService(memoryAccess);
        var hubContextMock = new Mock<IHubContext<GameHub>>();

        var gameSessionService = new GameSessionService(
            roomRepo,
            supervisorRepo,
            jsonSerializerMock.Object,
            memoryAccess,
            investmentService);

        var controller = new GameController(gameSessionService, hubContextMock.Object, investmentService);

        var supervisorId = Guid.NewGuid();
        var roomAResp = await gameSessionService.CreateRoomAsync(new CreateRoomRequest { SupervisorId = supervisorId });
        var roomBResp = await gameSessionService.CreateRoomAsync(new CreateRoomRequest { SupervisorId = supervisorId });

        var joinA = await gameSessionService.JoinTableAsync(new JoinTableRequest
        {
            RoomCode = roomAResp.RoomCode,
            TableNumber = 1,
            NickName = "DynamicPlayer"
        });
        var joinB = await gameSessionService.JoinTableAsync(new JoinTableRequest
        {
            RoomCode = roomBResp.RoomCode,
            TableNumber = 1,
            NickName = "ConservativePlayer"
        });

        var roomA = await roomRepo.GetByRoomCodeAsync(roomAResp.RoomCode);
        var roomB = await roomRepo.GetByRoomCodeAsync(roomBResp.RoomCode);
        Assert.NotNull(roomA);
        Assert.NotNull(roomB);

        // Customize Room A's investment config & set player A to Dynamic
        roomA.Config.InvestmentData.Config.TimeHorizonYears = 15;
        roomA.Config.InvestmentData.Config.InflationRate = 0.035m;
        roomA.Config.InvestmentData.Config.SavingsRate = 0.025m;
        roomA.Config.InvestmentData.Profiles.First(p => p.Id == "dynamic").Rate = 0.11m;
        roomA.Config.InvestmentData.PrincipalAmounts = [10000m];
        roomA.Tables[0].Players.First(p => p.PlayerId == joinA.PlayerId).InvestmentProfile = InvestmentProfile.Dynamic;

        // Leave Room B at default config & set player B to Conservative
        roomB.Tables[0].Players.First(p => p.PlayerId == joinB.PlayerId).InvestmentProfile = InvestmentProfile.Conservative;

        // Act: Room A
        var actionResultA = await controller.GetInvestmentTable(roomAResp.RoomCode, joinA.PlayerId.ToString());
        var okResultA = Assert.IsType<OkObjectResult>(actionResultA.Result);
        var tableA = Assert.IsType<InvestmentTableResponse>(okResultA.Value);

        // Assert: Room A uses Dynamic profile & custom Room A rates
        Assert.Equal("dynamic", tableA.PlayerProfile);
        Assert.Equal(15, tableA.Config.TimeHorizonYears);
        Assert.Equal(0.035m, tableA.Config.InflationRate);
        Assert.Equal(0.025m, tableA.Config.SavingsRate);
        Assert.Single(tableA.Table);

        var expectedSavingsA = Math.Round(investmentService.CalculateReturn(10000m, 0.025m, 15), 2, MidpointRounding.AwayFromZero);
        var expectedInflationA = Math.Round(investmentService.CalculateInflationImpact(10000m, 0.035m, 15), 2, MidpointRounding.AwayFromZero);
        var expectedDynamicA = Math.Round(investmentService.CalculateReturn(10000m, 0.11m, 15), 2, MidpointRounding.AwayFromZero);

        Assert.Equal(expectedSavingsA, tableA.Table[0].SavingsReturn);
        Assert.Equal(expectedInflationA, tableA.Table[0].InflationImpact);
        Assert.Equal(expectedDynamicA, tableA.Table[0].Returns["dynamic"]);

        // Act: Room B
        var actionResultB = await controller.GetInvestmentTable(roomBResp.RoomCode, joinB.PlayerId.ToString());
        var okResultB = Assert.IsType<OkObjectResult>(actionResultB.Result);
        var tableB = Assert.IsType<InvestmentTableResponse>(okResultB.Value);

        // Assert: Room B uses Conservative profile & unmodified default rates
        Assert.Equal("conservative", tableB.PlayerProfile);
        Assert.Equal(20, tableB.Config.TimeHorizonYears);
        Assert.Equal(0.02m, tableB.Config.InflationRate);
        Assert.Equal(0.01m, tableB.Config.SavingsRate);

        var expectedDynamicB = Math.Round(investmentService.CalculateReturn(10000m, 0.07m, 20), 2, MidpointRounding.AwayFromZero);
        Assert.Equal(expectedDynamicB, tableB.Table.First(r => r.Principal == 10000m).Returns["dynamic"]);
    }
}
