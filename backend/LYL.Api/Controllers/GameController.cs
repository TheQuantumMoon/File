using LYL.Api.Contracts.Config;
using LYL.Api.Contracts.EventCards;
using LYL.Api.Contracts.FirstWorkPhase;
using LYL.Api.Contracts.Game;
using LYL.Api.Contracts.SecondWorkPhase;
using LYL.Api.Contracts.StudentPhase;
using LYL.Api.Hubs;
using LYL.Api.Mapping;
using LYL.Api.Validation;
using LYL.Domain.Model;
using LYL.Domain.Services;
using LYL.Domain.Services.Interfaces;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;

namespace LYL.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class GameController(IGameSessionService gameSessionService, IHubContext<GameHub> hubContext, IInvestmentReturnsService investmentReturnsService) : ControllerBase
{
    [HttpPost("create")]
    public async Task<ActionResult<CreateRoomResponse>> CreateRoom([FromBody] CreateRoomRequest request)
    {
        var response = await gameSessionService.CreateRoomAsync(request);
        return Ok(response);
    }

    [HttpPost("{roomCode}/start")]
    public async Task<IActionResult> StartGame(string roomCode)
    {
        await gameSessionService.SetRoomActiveAsync(roomCode, true);

        await hubContext.Clients.Group(roomCode).SendAsync("GameStarted", "character-discovery");

        return Ok(new { message = "Het spel is succesvol gestart!" });
    }

    [HttpPost("{roomCode}/tables")]
public async Task<ActionResult<AddTableResponse>> AddTable(string roomCode)
{
    try
    {
        var response = await gameSessionService.AddTableAsync(roomCode);

        await hubContext.Clients.Group(roomCode).SendAsync("TableAdded", response);

        return Ok(response);
    }
    catch (ArgumentException ex)
    {
        return NotFound(new { message = ex.Message });
    }
    catch (Exception ex)
    {
        return StatusCode(500, new { message = "Kon tafel niet toevoegen.", details = ex.Message });
    }
}

    [HttpGet("{roomCode}")]
    public async Task<ActionResult<RoomStateResponse>> GetRoomState(string roomCode)
    {
        var roomState = await gameSessionService.GetRoomStateAsync(roomCode);

        if (roomState == null)
        {
            return NotFound(new { message = "Room does not exist." });
        }

        return Ok(roomState);
    }

    [HttpGet("{roomCode}/supervisor-dashboard")]
    public async Task<IActionResult> GetSupervisorDashboard(string roomCode)
    {
        var dashboard = await gameSessionService.GetSupervisorDashboardAsync(roomCode);
        return Ok(dashboard);
    }

    [HttpGet("{roomCode}/player/{playerId}/character")]
    public async Task<IActionResult> GetPlayerCharacter(string roomCode, string playerId)
    {
        var character = await gameSessionService.GetPlayerCharacterAsync(roomCode, playerId);

        if (character == null)
        {
            return NotFound(new { message = "Room or player not found." });
        }

        return Ok(character);
    }

    [HttpPost("{roomId}/player/{playerId}/student-phase")]
    public async Task<IActionResult> CompleteStudentPhase(string roomId, string playerId,
        [FromBody] CompleteStudentPhaseRequest dto)
    {
        if (!Guid.TryParse(playerId, out var playerGuid))
        {
            return BadRequest(new { message = "Ongeldig speler ID." });
        }

        var updatedPhase = await gameSessionService.CompleteStudentPhaseAsync(roomId, playerGuid, dto);

        await hubContext.Clients.Group(roomId).SendAsync("PlayerPhaseUpdated", new
        {
            PlayerId = playerId,
            NewPhase = updatedPhase
        });

        return Ok();
    }

    [HttpPost("{roomId}/player/{playerId}/first-work-phase")]
    public async Task<IActionResult> CompleteFirstWorkPhase(string roomId, string playerId)
    {
        if (!Guid.TryParse(playerId, out var playerGuid))
            return BadRequest(new { message = "Ongeldig speler ID." });

        var updatedPhase = await gameSessionService.CompleteFirstWorkPhaseAsync(roomId, playerGuid);

        await hubContext.Clients.Group(roomId).SendAsync("PlayerPhaseUpdated", new
        {
            PlayerId = playerId,
            NewPhase = updatedPhase
        });

        return Ok();
    }

    [HttpPost("{roomId}/player/{playerId}/check-dossier-total")]
    public async Task<ActionResult<bool>> CheckPhaseInputs(string roomId, string playerId,
        [FromBody] DossierCheckRequest request)
    {
        
        if (!Guid.TryParse(playerId, out var playerGuid))
            return BadRequest(new { message = "Ongeldig speler ID." });

        try
        {
            bool isCorrect = await gameSessionService.CheckPhaseInputsCalcsAsync(roomId, playerGuid, request);
            return Ok(isCorrect);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }

    }

    [HttpGet("{roomCode}/player/{playerId}/investments")]
    public async Task<ActionResult<InvestmentTableResponse>> GetInvestmentTable(string roomCode, string playerId)
    {
        if (!Guid.TryParse(playerId, out var playerGuid))
            return BadRequest(new { message = "Ongeldig speler ID." });

        var investmentContext = await gameSessionService.GetPlayerInvestmentContextAsync(roomCode, playerGuid);
        if (investmentContext == null)
            return NotFound(new { message = "Room or player not found." });

        var (profile, investmentData) = investmentContext.Value;
        var table = investmentReturnsService.GetTableFor(profile, investmentData);
        return Ok(table);
    }

    [HttpDelete("{roomCode}")]
    public async Task<IActionResult> CloseRoom(string roomCode)
    {
        await gameSessionService.CloseRoomAsync(roomCode);
        await hubContext.Clients.Group(roomCode).SendAsync("RoomClosed");
        return NoContent();
    }

    [HttpPost("{roomId}/player/{playerId}/check-dossier-monthly")]
    public async Task<ActionResult<bool>> CheckBalanceMonthInputs(string roomId, string playerId,
        [FromBody] DossierCheckRequest request)
    {
        
         if (!Guid.TryParse(playerId, out var playerGuid))
             return BadRequest(new { message = "Ongeldig speler ID." });

         try
         {
             bool isCorrect = await gameSessionService.CheckPhaseInputsMonthlyAsync(roomId, playerGuid, request);
             return Ok(isCorrect);
         }
         catch (Exception ex)
         {
             return BadRequest(new { message = ex.Message });
         }
        
    }
    
    [HttpPost("{roomId}/player/{playerId}/saveEventCardsChoices")]
    public async Task<ActionResult> SaveEventCardsInput(string roomId, string playerId, [FromBody]EventCardSaveRequestContract request) 
    {
       if (!Guid.TryParse(playerId, out var playerGuid))
            return BadRequest(new { message = "Ongeldig speler ID." });
       
            try
            {
                await gameSessionService.SaveEventCardsInput(roomId, playerId, request); 
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        

    }

    private const string ConfigLockedUpdateMessage =
        "De spelconfiguratie kan niet meer worden gewijzigd nadat het spel is gestart.";

    private const string ConfigLockedResetMessage =
        "De spelconfiguratie kan niet meer worden teruggezet nadat het spel is gestart.";

    [HttpGet("{roomCode}/config")]
    public async Task<ActionResult<RoomConfigDto>> GetRoomConfig(string roomCode)
    {
        var result = await gameSessionService.GetRoomConfigAsync(roomCode);
        if (result == null) return NotFound(new { message = "Room does not exist." });

        var (config, isActive) = result.Value;
        return Ok(RoomConfigMapper.ToDto(config, isActive));
    }

    [HttpPut("{roomCode}/config")]
    public async Task<ActionResult<RoomConfigDto>> UpdateRoomConfig(string roomCode, [FromBody] RoomConfigDto? request)
    {
        var existing = await gameSessionService.GetRoomConfigAsync(roomCode);
        if (existing == null) return NotFound(new { message = "Room does not exist." });

        var (currentConfig, isActive) = existing.Value;
        if (isActive) return Conflict(new { message = ConfigLockedUpdateMessage });

        var validationErrors = RoomConfigValidator.Validate(request);
        if (validationErrors.Count > 0) return BadRequest(BuildValidationProblem(validationErrors));

        var updatedDomainConfig = RoomConfigMapper.ApplyUpdateToNewConfig(currentConfig, request!);
        var updateResult = await gameSessionService.UpdateRoomConfigAsync(roomCode, updatedDomainConfig);
        return ToConfigActionResult(updateResult, ConfigLockedUpdateMessage);
    }

    [HttpPost("{roomCode}/config/reset")]
    public async Task<ActionResult<RoomConfigDto>> ResetRoomConfig(string roomCode)
    {
        var resetResult = await gameSessionService.ResetRoomConfigAsync(roomCode);
        return ToConfigActionResult(resetResult, ConfigLockedResetMessage);
    }

    private ActionResult<RoomConfigDto> ToConfigActionResult(RoomConfigUpdateResult result, string conflictMessage) =>
        result.Status switch
        {
            RoomConfigUpdateStatus.NotFound => NotFound(new { message = "Room does not exist." }),
            RoomConfigUpdateStatus.GameAlreadyStarted => Conflict(new { message = conflictMessage }),
            _ => Ok(RoomConfigMapper.ToDto(result.Config!, isLocked: false))
        };

    private static ValidationProblemDetails BuildValidationProblem(Dictionary<string, string[]> errors) =>
        new(errors)
        {
            Title = "Ongeldige room-configuratie.",
            Status = StatusCodes.Status400BadRequest
        };

    [HttpGet("{roomId}/player/{playerId}/getEventCards")]
    public async Task<IActionResult> GetEventCards(string roomId, string playerId)
    {
       if (!Guid.TryParse(playerId, out var playerGuid))
           return BadRequest(new { message = "Ongeldig speler ID." });
       
        try
        {
            var cards = await gameSessionService.GetEventCardsAsync(roomId);
            return Ok(cards);
        }
        catch (Exception e)
        {
           Console.WriteLine(e.Message);
           return StatusCode(500, new { message = e.Message });
        }
     
        
    }

    
    
    
}